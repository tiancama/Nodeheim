# Nodeheim

Nodeheim is a .NET 10 library for a graph of connected nodes. It saves and loads the graph together with your application's own data, as JSON or XML files. The library is in early development, and its API will change.

## Packages

Nodeheim requires .NET 10. An application adds these packages:

- `Nodeheim.Persistence` creates, loads, and saves documents. A document is the stored unit that contains the graph and the application's data.
- `Nodeheim.Persistence.Json` or `Nodeheim.Persistence.Xml` provides the document format, which maps a document to JSON or XML bytes. Both packages can be added.
- `Nodeheim.Persistence.Files` provides the storage, which reads and writes the bytes of each document as a file.

`Nodeheim.Domain`, `Nodeheim.Issues`, and `Nodeheim.Persistence.Abstractions` follow as dependencies.

## Work with the graph

A `Graph` contains `Node`s and manages the connections between them. `AddNode` adds a `Node` to the `Graph`, and `Connect` connects two `Node`s of the same `Graph`.

```csharp
using Nodeheim.Domain;

Graph graph = new();
Node start = new();
Node middle = new();
Node goal = new();
graph.AddNode(start);
graph.AddNode(middle);
graph.AddNode(goal);
graph.Connect(start, middle);
graph.Connect(middle, goal);
```

Connections are undirected: after `graph.Connect(start, middle)`, `start.Neighbors` contains `middle`, and `middle.Neighbors` contains `start`. Only the `Graph` changes connections. Each `Node` has an `Id` of C# type `Guid`. A `Graph` is an object in memory; to keep it, it is saved in a document.

## Save and load

### Compose the repository

Loading and saving need a repository: the object that loads and saves documents with the document formats, the storage and the owners it is composed of. Its interface is `IDocumentRepository`. `DocumentRepositoryBuilder` composes it once, before the first `Load` or `Save`. A builder collects the parts step by step and creates the result with `Build`. `AddFormat` registers a document format, here both `JsonFormat` and `XmlFormat`; `Save` writes in the document format it is given, and `Load` recognizes the document format from the file content. `UseStorage` sets the storage, here `FileStorage`, which stores each document as a file. `AddOwner` registers an owner: the part that defines the structure and meaning of the content of its sections. `EngineOwner` is the owner of the section `engine.graph`.

```csharp
using Nodeheim.Persistence;

JsonFormat json = new();
IDocumentRepository repository = new DocumentRepositoryBuilder()
    .AddFormat(json)
    .AddFormat(new XmlFormat())
    .UseStorage(new FileStorage())
    .AddOwner(new EngineOwner())
    .Build();
```

### Save a document

A document consists of sections, and each section contains the content of exactly one model. The model is the object in memory that the application works with, here the `Graph`. `repository` and `json` are the objects from *Compose the repository*. `Create` returns a new document, `Set(EngineOwner.Graph, graph)` attaches the `Graph` as the model of the section `engine.graph`, and `Save` writes the document in the document format `json`. The document keeps a reference to the `Graph`, not a copy, so changes made to the `Graph` after `Set` are written by the next `Save`.

```csharp
using Nodeheim.Domain;
using Nodeheim.Persistence;

static void SaveGraph(IDocumentRepository repository, JsonFormat json, Graph graph, string path)
{
    NodeheimDocument document = repository.Create();
    document.Set(EngineOwner.Graph, graph);
    repository.Save(path, document, json);
}
```

`Save` accepts only a document format object that the repository was composed with, such as `json`. `Formats` contains these objects, so where `json` is not at hand, the third argument of `Save` can be looked up by its `Name`, `"JSON"`:

```csharp
repository.Save(path, document, repository.Formats.Single(format => format.Name == "JSON"));
```

or by its C# type:

```csharp
repository.Save(path, document, repository.Formats.OfType<JsonFormat>().Single());
```

### Load a document

`Load` reads a document and adds problems in the file content to the `IssueCollection` as issues. An issue is either a rejection, which means the content is not accepted, or a discrepancy, such as an unknown section, which does not prevent loading. If the document is rejected, `Load` returns `null`, and the reason is found only in the issues. If one of its sections is rejected, `Load` returns the document without the model of that section. A failure of the storage, such as a missing file, is not an issue: `Load` and `Save` throw a `StorageException`. The issue code `document:stateIdMismatch` means that the content does not match the state id in the file.

```csharp
using Nodeheim.Issues;
using Nodeheim.Persistence;

static NodeheimDocument? LoadDocument(IDocumentRepository repository, string path)
{
    IssueCollection issues = new();
    NodeheimDocument? document = repository.Load(path, issues);
    foreach (Issue issue in issues)
    {
        if (issue.Code == "document:stateIdMismatch")
            Console.WriteLine("The content does not match the state id in the file.");

        Console.WriteLine($"{issue.Kind} {issue.Code} at {issue.Path}: {issue.Message}");
    }

    return document;
}
```

### Detect unsaved changes

`ComputeStateId` returns the state id that `Save` would write for the current state of a document. Within one run of the application, the result changes only when the content of the document changes. Comparing it with a result kept from after `Load`, `Create` or `Save` therefore shows whether the document has unsaved changes; the application keeps that result and decides what to do about them.

```csharp
string savedStateId = repository.ComputeStateId(document);
// ... the application changes models of the document ...
bool hasUnsavedChanges = repository.ComputeStateId(document) != savedStateId;
```

## Store your own data

An application saves its own data in the same document as the `Graph`. These parts work together:

- **Model:** a C# class of the application; one instance of it is saved in one section (explained in *Define the model*). It can contain any data. Data that belongs to a `Node` refers to the `Node` by its `Id`; the `Id`s are saved with the `Graph`, so they still match after loading.
- **Section:** as in *Save a document*. Its section name, such as `myApp.labels`, consists of the owner name, a dot, and a local name.
- **Owner:** as in *Compose the repository*, here with the owner name `myApp` (see *Define the owner*). An owner can split its data into several small sections, such as `myApp.labels` and `myApp.notes`, or keep it in one section with one large model.
- **Section key:** an object of C# type `SectionKey<TModel>` that identifies a section in code and specifies the C# type of its model, for example `MyAppOwner.Labels` for `myApp.labels` (explained in *Define the owner*).
- **Section mapper:** implements `Write`, which converts the model into the content of its section on save and when `ComputeStateId` is called, and `Read`, which creates the model from the content on load (explained in *Define the section mapper*).
- **Document tree:** the format-neutral structure of a document, which JSON and XML both map to. The content of every section is a branch of this tree.
- **Tree element:** a part of the document tree. It has a name and either a value or children: a leaf has a value, a branch has children. Children with the same name under one parent form a repetition, which is how a list is written. The order of the children is not kept: Nodeheim writes them in an order of its own, so an owner that needs an order writes it as data, for example a counter per item. `TreeElement` creates the tree elements:
  - **`Leaf`:** a leaf with a value of C# type `string`. `Leaf` accepts only a `string`, so `Write` converts a value of another C# type, such as `Guid` or `double`, into a string first. `TreeConvert` provides this conversion for `Guid`, `double`, and `long`; for other C# types, the application writes the conversion itself.
  - **`Leaves`:** several leaves with the same name, one per value of an `IEnumerable<string>`.
  - **`Branch`:** a branch with children, for example the properties of one object.
  - **`Branches`:** several branches with the same name, one per item of an `IEnumerable<T>`.

The following sections build these parts for a label per `Node`, in the order in which they appear in the code.

### Save own data

Own data is saved like the `Graph` (see *Save a document*). New here are the model `labels` (explained in *Define the model*) and its section key `MyAppOwner.Labels` (explained in *Define the owner*).

```csharp
using Nodeheim.Domain;
using Nodeheim.Persistence;

static void SaveLabels(IDocumentRepository repository, JsonFormat json, Graph graph, Node start, Node goal,
    string path)
{
    NodeLabels labels = new();
    labels.ByNodeId[start.Id] = "Start";
    labels.ByNodeId[goal.Id] = "Goal";

    NodeheimDocument document = repository.Create();
    document.Set(EngineOwner.Graph, graph);
    document.Set(MyAppOwner.Labels, labels);
    repository.Save(path, document, json);
}
```

### Define the model

`NodeLabels` contains one label per `Node`: the dictionary `ByNodeId` maps the `Id` of a `Node` to its label. A model needs no base class and no interface.

```csharp
internal sealed class NodeLabels
{
    public Dictionary<Guid, string> ByNodeId { get; } = new();
}
```

### Define the owner

`MyAppOwner` is an owner that the application defines; it implements `ISectionOwner`. `Name` returns the owner name `myApp`. The section key `Labels` adds the local name `labels` and the C# type `NodeLabels` of the model, so it identifies the section `myApp.labels`. `RegisterMappers` registers one section mapper per section (explained in *Define the section mapper*). *Add another section* shows how to add a section.

```csharp
using Nodeheim.Persistence;

internal sealed class MyAppOwner : ISectionOwner
{
    public const string OwnerName = "myApp";

    public static SectionKey<NodeLabels> Labels { get; } = new(OwnerName, "labels");

    public string Name => OwnerName;

    public void RegisterMappers(IMapperRegistration registration) => registration.Add(new NodeLabelsMapper());
}
```

### Register the owner

`AddOwner` registers `MyAppOwner` in addition to `EngineOwner`. `json` is the object from *Compose the repository*.

```csharp
using Nodeheim.Persistence;

IDocumentRepository appRepository = new DocumentRepositoryBuilder()
    .AddFormat(json)
    .UseStorage(new FileStorage())
    .AddOwner(new EngineOwner())
    .AddOwner(new MyAppOwner())
    .Build();
```

### Define the section mapper

`NodeLabelsMapper` is the section mapper of `myApp.labels` and implements `ISectionMapper<TModel>`. `SectionKey` identifies its section. `ContentVersion` is the version of the content that `Write` writes; it is saved with the section, so `Read` can recognize content of an older version. A section mapper that returns `null` saves no version; `Read` then receives `null` as `section.ContentVersion`. The owner defines its own issue codes as `IssueDefinition`s; by convention, an issue code starts with the section name, such as `myApp.labels:invalid`.

```csharp
using Nodeheim.Issues;
using Nodeheim.Persistence;

internal sealed class NodeLabelsMapper : ISectionMapper<NodeLabels>
{
    private static readonly IssueDefinition Invalid = new("myApp.labels:invalid", IssueKind.Rejection);

    public SectionKey<NodeLabels> SectionKey => MyAppOwner.Labels;

    public ContentVersion? ContentVersion => new(1, 0);

    // Write: see "Write the section" below.

    // Read: see "Read the section" below.
}
```

### Write the section

`Write` returns the children of the branch that forms the content, built from the tree elements described in *Store your own data*. The labels are a list of objects, so `Branches` writes them as a repetition of branches `label`, one per entry of `ByNodeId`. Each `label` gets two leaves: `node` with the `Id`, which `TreeConvert` converts to a string, and `text` with the label. The same document tree gives the same state id; a changed name or value gives a different one (see *Detect unsaved changes*).

```csharp
    public IEnumerable<TreeElement> Write(NodeLabels model)
    {
        return
        [
            TreeElement.Branches("label", model.ByNodeId, label =>
                [TreeElement.Leaf("node", TreeConvert.ToValue(label.Key)), TreeElement.Leaf("text", label.Value)]),
        ];
    }
```

### Read the section: check the content

`Read` knows what `Write` wrote and expects exactly that. At each place, it uses the method that matches the tree elements that `Write` put there: `GetValue` for one leaf, `GetValues` for several leaves with the same name, `GetElement` for one branch, and `GetElements` for several branches with the same name. A result of `null` means that the content does not match the expectation, for example a branch where a leaf is expected, none or several where exactly one is expected, or a value where children are expected. If there is no tree element of that name, `GetValues` and `GetElements` return an empty list, not `null`. Here, `Read` first checks the content version, then expects the branches `label` and reads them with `GetElements`. `section.Content` is never `null`: a section without exactly one usable content is rejected before `Read` is called. If the section cannot be read, `Read` adds a rejection to `issues` and returns `null`, so the document that `Load` returns has no model for this section (see *Load a document*). After a rejection, `issues.Add` throws an `InvalidOperationException`.

```csharp
    public NodeLabels? Read(Section section, SectionIssues issues)
    {
        if (section.ContentVersion != ContentVersion)
        {
            issues.Add(Invalid, "Unsupported content version.");
            return null;
        }

        IReadOnlyList<TreeElement>? items = section.Content.GetElements("label");
        if (items is null)
        {
            issues.Add(Invalid, "The content has text instead of children.");
            return null;
        }
```

### Read the section: read the items

`Write` gave each `label` exactly one leaf `node` and one leaf `text`, so `Read` expects these two leaves and reads them with `GetValue`, which returns `null` if there is not exactly one such leaf. `TreeConvert.TryToGuid` converts the `node` value back to a `Guid`. Passing `item` to `issues.Add` records where in the document the problem lies.

```csharp
        NodeLabels labels = new();
        foreach (TreeElement item in items)
        {
            string? text = item.GetValue("text");
            if (!TreeConvert.TryToGuid(item.GetValue("node"), out Guid nodeId) || text is null)
            {
                issues.Add(Invalid, "A label needs one node and one text.", item);
                return null;
            }

            labels.ByNodeId[nodeId] = text;
        }

        return labels;
    }
```

### Get own data after loading

After `Load` returns a document, `Get` returns the model of a section key, which is the model that `Read` returned. `Read` stored each label under the `Id` of its `Node`, so `ByNodeId` finds the label of each `Node` of the loaded `Graph`.

```csharp
using Nodeheim.Domain;
using Nodeheim.Persistence;

static void PrintLabels(NodeheimDocument document)
{
    NodeLabels labels = document.Get(MyAppOwner.Labels);
    Graph graph = document.Get(EngineOwner.Graph);
    foreach (Node node in graph.Nodes)
    {
        string label = labels.ByNodeId.GetValueOrDefault(node.Id, "(no label)");
        Console.WriteLine($"{label}: {node.Neighbors.Count} neighbors");
    }
}
```

### Add another section

To add the section `myApp.notes` to the same owner:

1. Define its model, for example `Notes` (as in *Define the model*).
2. Define its section mapper, `NotesMapper` (as in *Define the section mapper*).
3. In `MyAppOwner`, add the section key `Notes` with the local name `notes`, and register `NotesMapper` in `RegisterMappers` (as in *Define the owner*).

`AddOwner(new MyAppOwner())` stays unchanged: the repository asks the owner for all its section mappers.

## Load and save asynchronously

`LoadAsync` and `SaveAsync` work like `Load` and `Save`, with these differences: both take a `CancellationToken`, and a cancellation throws an `OperationCanceledException`. `SaveAsync` can be cancelled only before writing begins; a write once begun is not cancelled. Exceptions for invalid arguments are thrown at the call, not through the returned task.

```csharp
using Nodeheim.Issues;
using Nodeheim.Persistence;

static async Task CopyDocumentAsync(IDocumentRepository repository, JsonFormat json, string source,
    string target, CancellationToken cancellationToken)
{
    IssueCollection issues = new();
    NodeheimDocument? document = await repository.LoadAsync(source, issues, cancellationToken);
    if (document is not null)
        await repository.SaveAsync(target, document, json, cancellationToken);
}
```

## Traps

- **A `Graph` that is not attached is not saved.** `Save` writes only the models that are attached to the document. Attach the `Graph` with `Set(EngineOwner.Graph, graph)` before calling `Save`.
- **`Load` returns `null` without an exception.** Check the result for `null` and evaluate the issues (see *Load a document*).
- **A second `new JsonFormat()` is rejected.** `Save` throws an `ArgumentException` for a document format object that the repository was not composed with, even if it is of the same C# type. Use the same object, or look it up in `Formats` (see *Save a document*).
- **`Get` throws for a missing section.** If the file contains no section of a section key, the document contains no model of it, and `Get` throws an `InvalidOperationException`. For files that may lack the section, use `TryGet`, which returns `false` instead.
- **A kept section may not fit the rest after edits.** `Load` keeps a section that it cannot turn into a model, because it is unknown or rejected, and `Save` writes it back unchanged. If the application changes other models in the meantime, for example deletes `Node`s, the kept section may still refer to them. Its owner decides on the next load how to proceed.
- **A failed write can corrupt the previous file.** `FileStorage` does not guarantee that a failed write leaves the previous document intact. Save to a new file and replace the previous file only after `Save` succeeds, for example with `File.Move(newPath, path, overwrite: true)`.
