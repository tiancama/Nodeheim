# Nodeheim

Nodeheim is a .NET 10 library for nodes that can be connected to each other and are managed centrally by a graph. Nodeheim can save and load the graph and an application's own data as JSON or XML files. The library is in an early stage of development, so the API and the file format can still change.

## Packages

Nodeheim requires .NET 10. Which packages you need depends on what you want to do:

| Package | What you need it for |
|---|---|
| `Nodeheim.Domain` | Work with the graph. |
| `Nodeheim.Persistence` | Create, load, and save documents. A document is the unit that is saved. You attach what it should contain, for example the graph and your own data. |
| `Nodeheim.Persistence.Json` | Save and load documents in the JSON format. |
| `Nodeheim.Persistence.Xml` | Save and load documents in the XML format. |
| `Nodeheim.Persistence.Files` | Store documents as files. |
| `Nodeheim.Persistence.Abstractions` | Define owners, section mappers, or your own storage in a project that does not create, load, or save documents itself. |
| `Nodeheim.Issues` | Work with issues in a project that uses none of the `Nodeheim.Persistence` packages. |

For the graph without saving and loading, `Nodeheim.Domain` is enough. To save to files, you need `Nodeheim.Persistence`, `Nodeheim.Persistence.Files`, and at least one of the two formats.

The graph is in the namespace `Nodeheim.Domain`. Issues, the problems reported while loading, are in `Nodeheim.Issues`. Everything else that this README uses is in `Nodeheim.Persistence`.

The namespace `Nodeheim.Persistence` spans several packages, so it does not show which package contains a type:

- `IDocumentRepository`, `DocumentRepositoryBuilder`, `NodeheimDocument`, and `EngineOwner` are in the package `Nodeheim.Persistence`.
- `JsonFormat`, `XmlFormat`, and `FileStorage` are in `Nodeheim.Persistence.Json`, `Nodeheim.Persistence.Xml`, and `Nodeheim.Persistence.Files`.
- All other types of this namespace that this README uses are in `Nodeheim.Persistence.Abstractions`.

The package `Nodeheim.Persistence` brings `Nodeheim.Domain`, `Nodeheim.Persistence.Abstractions`, and `Nodeheim.Issues` along as dependencies.

The file `DOCUMENT-SPECIFICATION.md` in the package `Nodeheim.Persistence` describes the JSON and XML files, so that you can create, check, or edit them without Nodeheim.

The file `CHANGELOG.md` in each package lists the changes in each version of Nodeheim. All packages share the same version.

## Work with the graph

A `Graph` manages `Node`s and the connections between them. `AddNode` adds a `Node` to the `Graph`, and `Connect` connects two `Node`s of the same `Graph`. Conversely, `Disconnect` disconnects two `Node`s, and `RemoveNode` removes a `Node` together with its connections.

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

Connections are undirected: after `graph.Connect(start, middle)`, `start.Neighbors` contains the node `middle`, and `middle.Neighbors` contains `start`. Only the `Graph` changes connections. Each `Node` has an `Id` of C# type `Guid`.

## Save and load

### How a document is structured

A document consists of sections. This example contains the graph and your application's own data, here labels for the `Node`s:

```text
Document
├── Section "engine.graph"    Owner: engine    Model: Graph
└── Section "myApp.labels"    Owner: myApp     Model: NodeLabels
```

- **Section:** a named part of the document. Each section stores exactly one model.
- **Model:** the C# object that your application works with, for example a `Graph`.
- **Owner:** who a section belongs to. The owner defines which data its sections contain and how that data is structured. For the graph, this is Nodeheim itself, with the `EngineOwner`. For your own data, you write an owner.
- **Section mapper:** converts a model into the content of its section on save, and back on load. An owner provides one for each of its sections.

To save only the graph, you need neither an owner nor a section mapper of your own. *Save your own data* shows how to write both.

### Compose the repository

A repository loads and saves documents. You compose it once with the `DocumentRepositoryBuilder`, before the first `Load` or `Save`. The builder needs three things:

- **In which format?** `AddFormat` adds a document format, an object of type `IDocumentFormat`. Nodeheim provides `JsonFormat` and `XmlFormat`; one is enough.
- **Where to?** `UseStorage` sets the storage, the place where documents are kept. `FileStorage` stores each document as a file. For another place, for example a database, you implement `IDocumentStorage`.
- **Which data?** `AddOwner` adds an owner, so that the repository can save and load its sections. With `EngineOwner`, this is the graph.

`Build` creates the repository from them, an `IDocumentRepository`. If one of the three is missing, `Build` throws an `InvalidOperationException`.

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

`Create` returns a new document. `Set(EngineOwner.Graph, graph)` attaches the `Graph` as the model of the section `engine.graph`, and `Save` writes the document in the document format that you pass.

```csharp
using Nodeheim.Domain;
using Nodeheim.Persistence;

static void SaveGraph(IDocumentRepository repository, IDocumentFormat format, Graph graph, string path)
{
    NodeheimDocument document = repository.Create();
    document.Set(EngineOwner.Graph, graph);
    repository.Save(path, document, format);
}
```

With the objects from *Compose the repository*, `SaveGraph(repository, json, graph, "graph.json")` saves the graph as JSON.

The document holds a reference to the `Graph`, not a copy. Changes made to the `Graph` after `Set` are therefore written by the next `Save`.

`Save` overwrites an existing file without asking.

A repository knows only the format objects that you passed to it with `AddFormat`. You pass exactly one of them to each `Save`; any other object, even another `new JsonFormat()`, makes `Save` throw an `ArgumentException`. The property `Formats` of the repository contains all its format objects. You can search it in three ways:

- **By C# type:** Recommended if the format is fixed in the code, because the compiler catches typing errors.

  ```csharp
  IDocumentFormat format = repository.Formats.OfType<JsonFormat>().Single();
  ```

- **By name:** The property `Name` of a format is a `string`, here `"JSON"` or `"XML"`. This fits, for example, if the user selects the format from a list.

  ```csharp
  IDocumentFormat format = repository.Formats.Single(f => f.Name == "JSON");
  ```

- **By file extension:** The property `DefaultFileExtensions` contains the usual file extensions of a format, for example `.json`. The result is `null` if no format uses the extension.

  ```csharp
  string extension = Path.GetExtension(path);
  IDocumentFormat? format = repository.Formats.FirstOrDefault(f =>
      f.DefaultFileExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase));
  ```

### Load a document

`Load` reads a document and recognizes the document format from the file content, not from the file extension. It adds problems in the content to the `IssueCollection` as issues. There are two kinds:

- **Rejection:** A section or the whole document is not loaded. If a section is rejected, `Load` returns the document without the model of that section. If the whole document is rejected, `Load` returns `null`.
- **Discrepancy:** A deviation is reported, and loading continues. The affected part can be missing from the loaded document.

Therefore, check the issues after every `Load`, even if it returns a document.

Currently, Nodeheim loads only documents with the format version `0.2`; any other version leads to a rejection of the whole document. If the content does not match the state id in the file, for example after an edit by hand, this is only a discrepancy, `document:stateIdMismatch`: the document is still loaded in full.

The file `ISSUE-CODES.md` in the package `Nodeheim.Persistence` lists all issue codes that Nodeheim reports while loading.

```csharp
using Nodeheim.Issues;
using Nodeheim.Persistence;

static NodeheimDocument? LoadDocument(IDocumentRepository repository, string path)
{
    IssueCollection issues = new();
    NodeheimDocument? document = repository.Load(path, issues);
    PrintIssues(issues);
    return document;
}

static void PrintIssues(IssueCollection issues)
{
    foreach (Issue issue in issues)
    {
        if (issue.Code == "document:stateIdMismatch")
        {
            Console.WriteLine("The content does not match the state id in the file.");
        }
        else
        {
            Console.WriteLine($"{issue.Kind} {issue.Code} at {issue.Path}: {issue.Message}");
        }
    }
}
```

### Detect unsaved changes

The state id is a checksum derived from the content of a document. If the content changes, the state id changes too; the order in which the content appears in the file does not matter. `ComputeStateId` computes it for the current state. To detect changes, you keep the result after `Load`, `Create`, or `Save` and compare it with a new one later.

```csharp
string savedStateId = repository.ComputeStateId(document);
// ... the application changes models of the document ...
bool hasUnsavedChanges = repository.ComputeStateId(document) != savedStateId;
```

What counts for the state id is the written text of a value: `1.0` and `1` give different state ids.

## Save your own data

You can save your own data in the same document as the graph. To do so, you write three classes: a model with your data, an owner that the section belongs to, and a section mapper that converts the model into the content of the section and back.

The example saves one label per `Node`. Because the labels belong to the `Node`s, they are in the same document as the graph: the section `myApp.labels` next to `engine.graph`. The graph is not required: a document can also contain only your own data.

A project that only defines owners and section mappers needs only the package `Nodeheim.Persistence.Abstractions`.

### Write the model

A model is an ordinary C# class; Nodeheim requires no particular base class or interface. `NodeLabels` maps the `Id` of a `Node` to its label. The `Id`s are saved with the graph, so the labels still match their `Node`s after loading.

```csharp
internal sealed class NodeLabels
{
    private readonly Dictionary<Guid, string> _byNodeId = new();

    public IReadOnlyDictionary<Guid, string> ByNodeId => _byNodeId;

    public void Set(Guid nodeId, string text) => _byNodeId[nodeId] = text;
}
```

You create the model and fill it; `start` and `goal` are the `Node`s from *Work with the graph*.

```csharp
NodeLabels labels = new();
labels.Set(start.Id, "Start");
labels.Set(goal.Id, "Goal");
```

### Write the owner

An owner implements `ISectionOwner`. `Name` is the owner name, here `myApp`. For each section, the owner has a section key: it identifies the section in code and specifies the C# type of its model. Here, `MyAppOwner.Labels` stands for the section `myApp.labels` with the model `NodeLabels`. `RegisterMappers` registers the section mapper, which *Write the section mapper* shows.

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

An owner can have several sections, for example `myApp.notes` in addition. Each section gets its own model, its own section key, and its own section mapper, which you also register in `RegisterMappers`. You can also save all your data in one model and therefore in a single section. How you divide it is up to you. As a guide: a rejection always costs the model of the whole section, while the other sections are still loaded.

### Write the section mapper

The content of a section is a tree of tree elements, which Nodeheim writes as JSON or XML. Each tree element has a name, and there are two kinds: a leaf has a value, always as a `string`. A branch has children, and each of them is again a tree element, so either a leaf or another branch. Several children with the same name form a list. As a tree, the labels from the example look like this:

```text
labels
├── label
│   ├── node: Id of start
│   └── text: Start
└── label
    ├── node: Id of goal
    └── text: Goal
```

`Write` builds this tree, and `Read` reads it back. What `Write` returns becomes the children of `section.Content`; if the section is missing from the file, `Read` is not called. Each write method has a matching read method:

| Write | Read | For |
|---|---|---|
| `Leaf` | `GetValue` | one value |
| `Leaves` | `GetValues` | a list of values |
| `Branch` | `GetElement` | an object whose properties are the children |
| `Branches` | `GetElements` | a list of objects |

For the `string` of a leaf, `TreeConvert` converts the C# types `Guid`, `double`, and `long`, and converts them back when reading. If you write a conversion yourself, use `CultureInfo.InvariantCulture`.

What you build in `Write` is the blueprint for `Read`. Nodeheim does not know this blueprint: to Nodeheim, everything is a tree element, and you can call every read method on every tree element. Only you know what is in which place. By choosing the read method, you say what you expect there: if you wrote `text` with `Leaf`, you read it with `GetValue`.

A file can deviate from your blueprint, for example after an edit by hand. `GetValue("text")` then returns `null` if `text` is missing, occurs more than once, or is a branch. If there is a leaf that is not empty where you expect a branch, you get `null` when you read its children. An empty or missing list is not an error: `GetValues` and `GetElements` then return an empty list.

#### Names, issue codes, and content version

The constants contain the names of the tree elements, so that `Write` and `Read` use the same ones.

With `IssueDefinition`, you define which problems your section mapper reports. The section name at the beginning keeps the issue codes of different owners apart, for example `myApp.labels:invalidItem`.

`ContentVersion` is the version of your content and is saved with the section. With `null`, none is saved.

*`NodeLabelsMapper.cs` (a): names, issue codes, and content version*

```csharp
using Nodeheim.Issues;
using Nodeheim.Persistence;

internal sealed class NodeLabelsMapper : ISectionMapper<NodeLabels>
{
    private const string LabelListName = "labels";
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

#### Write

The branch `labels` encloses the list of labels. It is written even without labels. `Read` can therefore tell an empty list from a missing or misnamed one.

*`NodeLabelsMapper.cs` (b): write the section*

```csharp
    public IEnumerable<TreeElement> Write(NodeLabels model) =>
    [
        TreeElement.Branch(LabelListName,
            TreeElement.Branches(LabelName, model.ByNodeId, entry =>
            [
                TreeElement.Leaf(NodeName, TreeConvert.ToValue(entry.Key)),
                TreeElement.Leaf(TextName, entry.Value),
            ])),
    ];
```

#### Read: check the content

`Read` first checks the content version. Nodeheim only passes it on to you; what you do with it is up to you. For example, you can use a `switch` to read each version differently and so support several versions. The example knows only version `1.0` and rejects every other one, because a newer one can contain data that `Read` does not know and that would be lost on the next `Save`.

`Read` then gets the list of labels. If `labels` is missing or unreadable, the section is rejected. After a rejection, you return `null` immediately; another `issues.Add` throws an `InvalidOperationException`.

*`NodeLabelsMapper.cs` (c): check the content*

```csharp
    public NodeLabels? Read(Section section, SectionIssues issues)
    {
        if (section.ContentVersion != ContentVersion)
        {
            issues.Add(UnsupportedContentVersion, "Unsupported content version.");
            return null;
        }

        if (section.Content.GetElement(LabelListName)?.GetElements(LabelName) is not { } labelElements)
        {
            issues.Add(InvalidStructure, "The list of labels is missing or unreadable.");
            return null;
        }
```

#### Read: read the labels

A label without a readable `node` or `text` and a second label for the same `Node` are reported as a discrepancy and skipped; the other labels are read. If you pass `labelElement` to `issues.Add`, the issue contains the place in the document. Whether you skip the label or reject the section is up to you.

*`NodeLabelsMapper.cs` (d): read the labels*

```csharp
        NodeLabels labels = new();
        foreach (TreeElement labelElement in labelElements)
        {
            string? text = labelElement.GetValue(TextName);
            if (!TreeConvert.TryToGuid(labelElement.GetValue(NodeName), out Guid nodeId) || text is null)
            {
                issues.Add(InvalidItem, "A label needs one node and one text.", labelElement);
                continue;
            }

            if (labels.ByNodeId.ContainsKey(nodeId))
            {
                issues.Add(InvalidItem, "The node already has a label.", labelElement);
                continue;
            }

            labels.Set(nodeId, text);
        }

        return labels;
    }
```

Nodeheim does not report unknown names in the content of your section, because only you know which names can occur there. If you want to report them, check for them in `Read`.

### Register, save, and load

Compared with saving the graph, two lines are added: `AddOwner(new MyAppOwner())` and `Set(MyAppOwner.Labels, labels)`.

```csharp
using Nodeheim.Persistence;

JsonFormat json = new();
IDocumentRepository repository = new DocumentRepositoryBuilder()
    .AddFormat(json)
    .UseStorage(new FileStorage())
    .AddOwner(new EngineOwner())
    .AddOwner(new MyAppOwner())
    .Build();

NodeheimDocument document = repository.Create();
document.Set(EngineOwner.Graph, graph);
document.Set(MyAppOwner.Labels, labels);
repository.Save("graph.json", document, json);
```

After loading, you get each model with `TryGet` and its section key. `TryGet` returns `false` if the section is missing from the file or was rejected. `PrintLabels` prints the label of each `Node`:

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

### Other forms of content

The following snippets are parts of a section mapper. In `Write`, `children` is the list that `Write` returns; in `Read`, `parent` is the tree element that is read. In both, `model` is the model of the section.

#### List of values

Here, the `Id`s of marked `Node`s:

```csharp
// Write:
children.Add(TreeElement.Leaves("markedNode", model.MarkedNodeIds, id => TreeConvert.ToValue(id)));

// Read:
IReadOnlyList<string>? values = parent.GetValues("markedNode");
if (values is null)
{
    issues.Add(InvalidStructure, "The list of marked nodes is unreadable.", parent);
    return null;
}

foreach (string value in values)
{
    if (TreeConvert.TryToGuid(value, out Guid id))
    {
        model.MarkedNodeIds.Add(id);
    }
    else
    {
        issues.Add(InvalidItem, $"The marked node '{value}' is not a GUID.", parent);
    }
}
```

#### List with an order

Nodeheim writes the content in a canonical order, so that the same content always gives the same file. The order of a list is therefore not kept. If you need it, save the position of each entry with it.

Here, it is a ranking of athletes. `model.Ranking` is a `SortedDictionary<long, string>` with the rank as the key and the name as the value. You assign the ranks yourself, each one once, for example with `model.Ranking.Add(1, "Anna")`. The `SortedDictionary` only ensures that the entries are sorted by rank when you iterate over them, also after loading.

```csharp
// Write:
children.Add(TreeElement.Branches("athlete", model.Ranking, entry =>
[
    TreeElement.Leaf("rank", TreeConvert.ToValue(entry.Key)),
    TreeElement.Leaf("name", entry.Value),
]));

// Read:
IReadOnlyList<TreeElement>? athletes = parent.GetElements("athlete");
if (athletes is null)
{
    issues.Add(InvalidStructure, "The list of athletes is unreadable.", parent);
    return null;
}

foreach (TreeElement athlete in athletes)
{
    string? name = athlete.GetValue("name");
    if (!TreeConvert.TryToInt64(athlete.GetValue("rank"), out long rank) || name is null)
    {
        issues.Add(InvalidItem, "An athlete needs one rank and one name.", athlete);
        continue;
    }

    if (model.Ranking.ContainsKey(rank))
    {
        issues.Add(InvalidItem, $"The rank {rank} is already taken.", athlete);
        continue;
    }

    model.Ranking.Add(rank, name);
}
```

#### Values that belong together

A branch groups values under one name, here the width and height of a size:

```csharp
// Write:
children.Add(TreeElement.Branch("size",
    TreeElement.Leaf("width", TreeConvert.ToValue(model.Width)),
    TreeElement.Leaf("height", TreeConvert.ToValue(model.Height))));

// Read:
TreeElement? size = parent.GetElement("size");
if (size is not null
    && TreeConvert.TryToNumber(size.GetValue("width"), out double width)
    && TreeConvert.TryToNumber(size.GetValue("height"), out double height))
{
    model.Width = width;
    model.Height = height;
}
else
{
    issues.Add(InvalidStructure, "The size is missing or unreadable.", parent);
    return null;
}
```

#### Optional value

An optional value, here a title, is written only if it is set. `GetValues` is suitable for reading it, because `GetValue` returns `null` both for a missing value and for a value that occurs more than once.

```csharp
// Write:
if (model.Title is not null)
{
    children.Add(TreeElement.Leaf("title", model.Title));
}

// Read:
IReadOnlyList<string>? titles = parent.GetValues("title");
if (titles is [string title])
{
    model.Title = title;
}
else if (titles is not [])
{
    issues.Add(InvalidStructure, "The title is repeated or not a leaf.", parent);
    return null;
}
```

## Load and save asynchronously

`LoadAsync` and `SaveAsync` work like `Load` and `Save`, with these differences:

- **Cancellation:** Both take a `CancellationToken`; a cancellation throws an `OperationCanceledException`. `SaveAsync` can be cancelled only before writing begins.
- **Invalid arguments:** The exception is thrown at the call, not at the `await`.
- **User interface when saving:** The call to `SaveAsync` itself can take time, even before the `await`. A large document can therefore block the user interface.
- **User interface when loading:** `Read` of a section mapper can run on another thread. Update the user interface only after the `await` of `LoadAsync`.

`PrintIssues` is the method from *Load a document*.

```csharp
using Nodeheim.Issues;
using Nodeheim.Persistence;

static async Task<NodeheimDocument?> LoadDocumentAsync(IDocumentRepository repository, string path,
    CancellationToken cancellationToken)
{
    IssueCollection issues = new();
    NodeheimDocument? document = await repository.LoadAsync(path, issues, cancellationToken);
    PrintIssues(issues);
    return document;
}
```

You call `SaveAsync` in the same way:

```csharp
await repository.SaveAsync(path, document, format, cancellationToken);
```

## Ground rules

Nodeheim has few rules; within them, everything is allowed.

- An error in code or a problem of the environment gives an exception; a problem in the content of a file gives an issue.
- Names of owners, sections, and tree elements: the first character is a letter `A-Z a-z` or `_`; further characters are letters, digits, `.`, `-`, or `_`. Names can't start with `xml`, in any casing.
- A section name consists of the owner name and the local name; the last dot separates them. In `myApp.info.labels`, `myApp.info` is the owner name and `labels` is the local name. So an owner name can contain dots, a local name can't.
- In an issue code such as `myApp.labels:invalidItem`, the part before the colon can contain dots, the part after it can't.
- Each owner name and each section name is registered once.
- A document has up to 32 levels. A tree element that `Write` returns can have up to 28 of them.
- Values can contain any character allowed in XML 1.0, including `"`, `<`, `>`, and `&`; Nodeheim escapes them on writing where necessary. Control characters such as `\0` are not allowed, except tab and line break.
- The same section mapper object reads and writes every document. Keep your data in the model; anything stored in the section mapper would carry over into the next document.

## Traps

- **Not attached, not saved.** `Save` saves a model only once you have attached it to the document with `Set`, and this includes the `Graph`.
- **`Get` throws, `TryGet` does not.** If a section is missing or was rejected, `Get` throws an `InvalidOperationException`; `TryGet` returns `false`. If the owner is not registered with `AddOwner`, both throw.
- **File errors are not issues.** If a file cannot be read or written, `Load` and `Save` throw a `StorageException`.
- **Rejected and unknown sections are kept.** `Save` writes them back unchanged, as long as you do not attach a model of your own for them. They can refer to `Node`s that you have removed in the meantime.
