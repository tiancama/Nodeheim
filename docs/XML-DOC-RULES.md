# XML doc rules

Rules for the XML doc comments of every public type and member in delivered projects. Basis: practice of the .NET API docs (github.com/dotnet/dotnet-api-docs/wiki). Words for engine concepts: `docs/UBIQUITOUS-LANGUAGE.md`.

## Principle

XML doc states what a member does on purpose; on an interface, what implementations must do. This includes every exception the member or engine code it calls throws deliberately. Check every statement against the code.

- Outdated names, members, parameters: correct.
- Stated behaviour the code does not show: report, change neither.
- Undocumented behaviour that merely happens (an order, a `NullReferenceException`): report only.
- Guide or specification content: move verbatim to the report; keep what the caller needs here.
- Not covered by these rules: follow the .NET API docs, prefer the shorter text.

## Promise

- Front part: `Nodeheim.Domain`, `Nodeheim.Issues`, `Nodeheim.Persistence`, and the shipped `JsonFormat`, `XmlFormat`, `FileStorage`. What its XML doc states is promised to consumers.
- Back part: `Nodeheim.Persistence.Adapters` and the members `IDocumentFormat.Parser`, `IDocumentFormat.CreateWriter`. Not promised.
- Observable behaviour without a promise: only as "<subject> is not guaranteed.", and only where the task gives the sentence. Otherwise list it as a candidate in the report; do not write it.

## Tags

Only these tags; any other tag is forbidden (among others `<value>`, `<para>`, `<list>`, `<example>`, `<code>`, `<seealso>`, `<include>`, HTML).

| Tag | Use | Rule |
|---|---|---|
| `<summary>` | required | one sentence; pattern below; glossary words |
| `<param>` | required per parameter | noun phrase; states only what name and type do not (`null` allowed, empty allowed, range); otherwise the shortest form |
| `<typeparam>` | required per type parameter | as `<param>` |
| `<returns>` | required unless `void` | states when `null` is returned |
| `<exception>` | required per exception the principle covers | half a sentence on its cause |
| `<remarks>` | rare | only a promise or a trap the reader would otherwise get wrong; few sentences; nothing a guide or `docs/DOCUMENT-SPECIFICATION.md` holds |
| `<see cref>`, `<paramref>`, `<typeparamref>` | | every reference to a type, member or parameter |
| `<see langword>` | | C# keywords (`null`, `true`, `false`) |
| `<c>` | | other code words without a target (an issue code) |
| `<inheritdoc/>` | | implementations and overrides; own tags beside it only add what the inherited XML doc does not have; otherwise write the XML doc in full |

## Patterns

| Member | Pattern |
|---|---|
| type | one sentence |
| constructor | "Initializes a new instance of the `<see cref>` class." ("struct" for a struct); abstract class: "Called from constructors in derived classes to initialize the `<see cref>` class." |
| property | "Gets ...", "Gets or sets ...", "Gets or initializes ..." (`init`); type `bool`: followed by "a value that indicates whether ..." |
| method | verb in present tense, third person ("Creates ...", "Loads ...") |
| `bool` return | "`true` if ...; otherwise, `false`."; "`false` if ..." only where the second case must be named |
| `bool` parameter | "`true` to ...; otherwise, `false`."; "`false` to ..." only where the second case must be named |
| `out` parameter | "When this method returns, contains ..." |
| constant, field | "Represents ..." |
| enum value | one sentence on its meaning |
| parameter of a positional record | noun phrase; the compiler uses it as the `<summary>` of the property |

## Forbidden content

- restating name or type ("The name.", "This method ...");
- describing the implementation;
- judging adjectives ("efficient", "robust", "simple");
- "Note that", hedging, guesses about behaviour;
- history; examples beyond one line; links to guides or other documents;
- rules of the file format; they belong in `docs/DOCUMENT-SPECIFICATION.md`. Exception: a rule that the member itself checks, such as the name rule in `TreeElement.IsValidName`.

## Existing XML doc

- Shortened to these rules as well as completed.
