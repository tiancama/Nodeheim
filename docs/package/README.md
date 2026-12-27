# Nodeheim

Nodeheim is a .NET 10 library for a graph of connected nodes. It saves and loads the graph together with your application's own data, as JSON or XML files. The library is in early development, and its API will change.

## Packages

Nodeheim requires .NET 10. An application adds these packages:

| Package | Purpose |
|---|---|
| `Nodeheim.Persistence` | Creates, loads, and saves documents. A document is the stored unit that contains the graph and the application's data. |
| `Nodeheim.Persistence.Json` or `Nodeheim.Persistence.Xml` | Provides the document format, which maps a document to JSON or XML bytes. Both packages can be added. |
| `Nodeheim.Persistence.Files` | Provides the storage, which reads and writes the bytes of each document as a file. |

All packages in the table use the namespace `Nodeheim.Persistence`; the graph is in `Nodeheim.Domain`, issues are in `Nodeheim.Issues`.

`Nodeheim.Domain`, `Nodeheim.Issues`, and `Nodeheim.Persistence.Abstractions` follow as dependencies. For the graph without saving and loading, `Nodeheim.Domain` alone is enough. A project that only defines owners and section mappers needs only `Nodeheim.Persistence.Abstractions`.

The file `DOCUMENT-SPECIFICATION.md` in the package `Nodeheim.Persistence` describes the JSON and XML files, for creating, checking, or editing them without Nodeheim.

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

`Load` reads a document and adds problems in the file content to the `IssueCollection` as issues. An issue is either a rejection, which means the content is not accepted, or a discrepancy, such as an unknown section, which does not prevent loading. If the document is rejected, `Load` returns `null`, and the reason is found only in the issues. If one of its sections is rejected, `Load` returns the document without the model of that section. Check the issues after every `Load`, even if it returns a document. The file format is experimental: only documents with the format version `0.2` can be loaded, and a later version of Nodeheim may not load them anymore. The issue code `document:stateIdMismatch` means that the content does not match the state id in the file. The file `ISSUE-CODES.md` in the package `Nodeheim.Persistence` lists every issue code that Nodeheim reports while loading, with its effect and meaning.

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

`ComputeStateId` returns the state id that `Save` would write for the current state of a document. Within one run of the application, the result changes only when the content of the document changes. Comparing it with a result kept from after `Load`, `Create` or `Save` therefore shows whether the document has unsaved changes; the application keeps that result and decides what to do about them. A result of `ComputeStateId` is comparable only with other results of `ComputeStateId`. The state id in the file can differ from it without a change, for example for a value `1.0` written by hand and `1` written back by the section mapper.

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
- **Tree element:** a part of the document tree. It has a name and either a value or children: a leaf has a value, a branch has children. Children with the same name under one parent form a repetition, which is how a list is written. `TreeElement` creates the tree elements.

The following sections build these parts for a label per `Node`; *Build and read section content* explains the tree elements with examples of its own.

### Save own data

Own data is saved like the `Graph` (see *Save a document*). New here are the model `labels`, created and filled in *Define the model*, and its section key `MyAppOwner.Labels` (explained in *Define the owner*).

```csharp
using Nodeheim.Domain;
using Nodeheim.Persistence;

static void SaveLabels(IDocumentRepository repository, JsonFormat json, Graph graph, NodeLabels labels,
    string path)
{
    NodeheimDocument document = repository.Create();
    document.Set(EngineOwner.Graph, graph);
    document.Set(MyAppOwner.Labels, labels);
    repository.Save(path, document, json);
}
```

### Define the model

`NodeLabels` contains one label per `Node`: the read-only dictionary `ByNodeId` maps the `Id` of a `Node` to its label, and `Set` adds or replaces the label of a `Node`. A model needs no base class and no interface.

```csharp
internal sealed class NodeLabels
{
    private readonly Dictionary<Guid, string> _byNodeId = new();

    public IReadOnlyDictionary<Guid, string> ByNodeId => _byNodeId;

    public void Set(Guid nodeId, string text) => _byNodeId[nodeId] = text;
}
```

The application creates the model and fills it; `start` and `goal` are the `Node`s from *Work with the graph*.

```csharp
NodeLabels labels = new();
labels.Set(start.Id, "Start");
labels.Set(goal.Id, "Goal");
```

### Define the owner

`MyAppOwner` is an owner that the application defines; it implements `ISectionOwner`. `Name` returns the owner name `myApp`. The section key `Labels` adds the local name `labels` and the C# type `NodeLabels` of the model, so it identifies the section `myApp.labels`. `RegisterMappers` registers one section mapper per section (explained in *Define the section mapper*). *Add another section* shows how to add a section.

```csharp
using Nodeheim.Persistence;

internal sealed class MyAppOwner : ISectionOwner
{
    private const string OwnerName = "myApp";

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

### Build and read section content

`Write` builds the content of a section from tree elements, and `Read` reads each of them back with the matching method:

| Write | Read | For |
|---|---|---|
| `Leaf` | `GetValue` | one value |
| `Leaves` | `GetValues` | a list of values, as leaves with the same name |
| `Branch` | `GetElement` | one object, as a branch whose children are its properties |
| `Branches` | `GetElements` | a list of objects, as branches with the same name |

A read method returns `null` if the content does not match the expectation, for example a branch where a leaf is expected, none or several where exactly one is expected, or a value where children are expected. An empty repetition equals a missing name: in both cases, `GetValues` and `GetElements` return an empty list, not `null`. A branch whose repetitions are all empty is still written; on load, `GetElement` finds it, and its lists are empty.

`Leaf` accepts only a `string`, so `Write` converts a value of another C# type into a string first. `TreeConvert` provides this conversion for `Guid`, `double`, and `long`; a conversion that the application writes itself uses `CultureInfo.InvariantCulture`.

A list of values, here the `Id`s of marked `Node`s, is written with `Leaves` and read with `GetValues`. The comments mark where the application decides how to handle content that does not match.

```csharp
// Write:
TreeElement.Leaves("node", markedNodeIds, id => TreeConvert.ToValue(id))

// Read:
IReadOnlyList<string>? values = parent.GetValues("node");
if (values is null)
{
    // A node is a branch instead of a leaf: the application decides.
}

foreach (string value in values ?? [])
{
    if (TreeConvert.TryToGuid(value, out Guid id))
    {
        markedNodeIds.Add(id);
    }
    else
    {
        // Not a GUID: the application decides whether to skip, report, or reject.
    }
}
```

A nested branch groups values that belong together under one name, here the width and height of a size. `GetElement` reads the branch, and `GetValue` reads each of its leaves.

```csharp
// Write:
TreeElement.Branch("size",
    TreeElement.Leaf("width", TreeConvert.ToValue(width)),
    TreeElement.Leaf("height", TreeConvert.ToValue(height)))

// Read:
TreeElement? size = parent.GetElement("size");
if (size is not null
    && TreeConvert.TryToNumber(size.GetValue("width"), out double width)
    && TreeConvert.TryToNumber(size.GetValue("height"), out double height))
{
    // Use width and height.
}
else
{
    // Missing or unreadable: the application decides whether to skip, report, or reject.
}
```

To reject the section in either snippet, `Read` adds a rejection to its `SectionIssues` and returns `null` at once, because `Add` throws an `InvalidOperationException` after a rejection.

### Define the section mapper

`NodeLabelsMapper` is the section mapper of `myApp.labels` and implements `ISectionMapper<TModel>`. `SectionKey` identifies its section. The constants hold the names of the tree elements that `Write` writes and `Read` expects. `ContentVersion` is the version of the content that `Write` writes; it is saved with the section, and `Read` receives it as `section.ContentVersion`. The engine does not check whether the version is supported; `Read` decides which versions it reads and which it rejects. This example has only the version `1.0`, so `Read` rejects every other version: content of a newer minor version can contain data that `Read` does not know, and the next `Save` would lose it. If `ContentVersion` is null, no version is saved; `Read` then receives `null` as `section.ContentVersion`. The section mapper decides what it reports, and a rejection that it adds is a section rejection (see *Load a document*). The owner defines its own issue codes as `IssueDefinition`s. An `IssueDefinition` takes the place, the code and the kind; the place is usually the section name, taken from the section key, which gives issue codes such as `myApp.labels:invalidItem`. This keeps the issue codes of different owners apart.

The content of a section is yours. As its owner, you decide its structure and meaning. The engine does not report unknown names in it; if you want that, check for them in your section mapper.

`NodeLabelsMapper.cs` **(a)**: names, issue codes and content version

```csharp
using Nodeheim.Issues;
using Nodeheim.Persistence;

internal sealed class NodeLabelsMapper : ISectionMapper<NodeLabels>
{
    private const string ItemsName = "items";
    private const string LabelName = "label";
    private const string NodeName = "node";
    private const string TextName = "text";

    private static readonly IssueDefinition InvalidStructure =
        new(MyAppOwner.Labels.Name, "invalidStructure", IssueKind.Rejection);

    private static readonly IssueDefinition UnsupportedContentVersion =
        new(MyAppOwner.Labels.Name, "unsupportedContentVersion", IssueKind.Rejection);

    private static readonly IssueDefinition InvalidItem =
        new(MyAppOwner.Labels.Name, "invalidItem", IssueKind.Discrepancy);

    public SectionKey<NodeLabels> SectionKey => MyAppOwner.Labels;

    public ContentVersion? ContentVersion => new(1, 0);

    // (b): write the section

    // (c), (d): read the section
}
```

### Write the section

`Write` returns the children of the branch that forms the content, built from the tree elements described in *Build and read section content*. Here that is one branch `items` that holds the labels. The labels are a list of objects, so `Branches` writes them as a repetition of branches `label`, one per entry of `ByNodeId`. Each `label` gets two leaves: `node` with the `Id`, which `TreeConvert` converts to a string, and `text` with the label. The branch `items` is written also without labels (see *Build and read section content*), so `Read` can tell an empty list from a missing one: a missing or misnamed `items` is rejected instead of loading as an empty model that the next `Save` writes. The same document tree gives the same state id; a changed name or value gives a different one (see *Detect unsaved changes*). The order in which `Write` returns the children does not affect the state id.

`NodeLabelsMapper.cs` **(b)**: write the section

```csharp
    public IEnumerable<TreeElement> Write(NodeLabels model) =>
    [
        TreeElement.Branch(ItemsName,
            TreeElement.Branches(LabelName, model.ByNodeId, entry =>
            [
                TreeElement.Leaf(NodeName, TreeConvert.ToValue(entry.Key)),
                TreeElement.Leaf(TextName, entry.Value),
            ])),
    ];
```

### Read the section: check the content

`Read` knows what `Write` wrote and expects exactly that, using the read method that matches each tree element (see *Build and read section content*). Here, `Read` first checks the content version and rejects content of any other version with `UnsupportedContentVersion`. `section.Content` is never `null`: a section without exactly one usable content is rejected before `Read` is called. `Read` then takes the branches `label` from the branch `items`. `GetElement` returns `null` if `items` is missing or occurs more than once, and `GetElements` returns `null` if `items` has a value instead of children; in both cases, `Read` rejects the section with `InvalidStructure`. Otherwise, `items` contains the branches `label`, possibly none. If the section cannot be read, `Read` adds a rejection to `issues` and returns `null`, so the document that `Load` returns has no model for this section (see *Load a document*). After a rejection, `issues.Add` throws an `InvalidOperationException`.

`NodeLabelsMapper.cs` **(c)**: check the content

```csharp
    public NodeLabels? Read(Section section, SectionIssues issues)
    {
        if (section.ContentVersion != ContentVersion)
        {
            issues.Add(UnsupportedContentVersion, "Unsupported content version.");
            return null;
        }

        if (section.Content.GetElement(ItemsName)?.GetElements(LabelName) is not { } items)
        {
            issues.Add(InvalidStructure, "The list of labels is missing or unreadable.");
            return null;
        }
```

### Read the section: read the items

`Read` then reads each branch `label` in `items`. `Write` gave each `label` exactly one leaf `node` and one leaf `text`, so `Read` reads them with `GetValue` (see *Build and read section content*). `TreeConvert.TryToGuid` converts the `node` value back to a `Guid`. A label without a readable `node` or `text`, and a second label for a `Node` that already has one, are each reported as the discrepancy `InvalidItem`; `Read` skips that label and reads the other labels. `Set` adds every other label to the model. Passing `item` to `issues.Add` records where in the document the problem lies. Reporting and skipping a faulty or duplicate label is the choice of this example; the application decides.

`NodeLabelsMapper.cs` **(d)**: read the items

```csharp
        NodeLabels labels = new();
        foreach (TreeElement item in items)
        {
            string? text = item.GetValue(TextName);
            if (!TreeConvert.TryToGuid(item.GetValue(NodeName), out Guid nodeId) || text is null)
            {
                issues.Add(InvalidItem, "A label needs one node and one text.", item);
                continue;
            }

            if (labels.ByNodeId.ContainsKey(nodeId))
            {
                issues.Add(InvalidItem, "The node already has a label.", item);
                continue;
            }

            labels.Set(nodeId, text);
        }

        return labels;
    }
```

### Get own data after loading

After `Load` returns a document, `TryGet` gives the model of a section key, which is the model that `Read` returned. It returns `false` if the file lacks the section or the section is rejected (see *Traps*). `Read` stored each label under the `Id` of its `Node`, so `ByNodeId` finds the label of each `Node` of the loaded `Graph`. Here, `PrintLabels` prints nothing without a `Graph`, and "(no label)" for a `Node` without a label, also if the labels are missing; the application decides what to do in these cases.

```csharp
using Nodeheim.Domain;
using Nodeheim.Persistence;

static void PrintLabels(NodeheimDocument document)
{
    if (!document.TryGet(EngineOwner.Graph, out Graph? graph))
        return;

    document.TryGet(MyAppOwner.Labels, out NodeLabels? labels);
    foreach (Node node in graph.Nodes)
    {
        string label = labels?.ByNodeId.GetValueOrDefault(node.Id) ?? "(no label)";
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

`LoadAsync` and `SaveAsync` work like `Load` and `Save`, with these differences: both take a `CancellationToken`, and a cancellation throws an `OperationCanceledException`. `SaveAsync` can be cancelled only before writing begins; a write once begun is not cancelled. Exceptions for invalid arguments are thrown at the call, not through the returned task. `SaveAsync` can take time before it returns, so saving a large document can block a user interface. `LoadAsync` usually continues on another thread after reading, so `Read` of a section mapper can run there; update the user interface after the `await` of `LoadAsync`.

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

## Ground rules

Nodeheim has few rules. A violation gives an exception or an issue; within the rules, everything is allowed.

- An error in code or a problem of the environment gives an exception; a problem in the content of a file gives an issue.
- Names of owners, sections and tree elements: the first character is a letter `A-Z a-z` or `_`; further characters are letters, digits, `.`, `-` or `_`. Names can't start with `xml`, in any casing.
- In the section name `myApp.labels`, `myApp` is the owner name and `labels` is the local name. The dot separates them, so a local name has no dot itself.
- Each owner name and each section name is registered once.
- A document has up to 32 levels.
- Values can contain any character allowed in XML 1.0.
- The same section mapper object reads and writes every document. Keep your data in the model; anything stored in the section mapper would carry over to the next document.

## Traps

- **A `Graph` that is not attached is not saved.** `Save` writes only the models that are attached to the document. Attach the `Graph` with `Set(EngineOwner.Graph, graph)` before calling `Save`.
- **`Load` returns `null` without an exception.** Check the result for `null` and evaluate the issues (see *Load a document*).
- **A second `new JsonFormat()` is rejected.** `Save` throws an `ArgumentException` for a document format object that the repository was not composed with, even if it is of the same C# type. Use the same object, or look it up in `Formats` (see *Save a document*).
- **`Get` throws for a missing or rejected section.** If the file contains no section of a section key, or the section is rejected, the document contains no model of it, and `Get` throws an `InvalidOperationException`. For files that may lack the section, use `TryGet`, which returns `false` instead.
- **A missing or locked file throws.** `Load` and `Save` throw a `StorageException` if the file cannot be read or written; it is not reported as an issue.
- **A kept section may not fit the rest after edits.** `Load` keeps a section that it cannot turn into a model, because it is unknown or rejected, and `Save` writes it back unchanged. If the application changes other models in the meantime, for example deletes `Node`s, the kept section may still refer to them. Its owner decides on the next load how to proceed.
- **A skipped item is lost on the next `Save`.** An item that `Read` skips is not part of the model, so it is missing from the file after the next `Save`.
- **A failed write can corrupt the previous file.** `FileStorage` does not guarantee that a failed write leaves the previous document intact. Save to a new file and replace the previous file only after `Save` succeeds, for example with `File.Move(newPath, path, overwrite: true)`.
