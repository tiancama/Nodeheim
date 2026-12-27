# Package README rules

Rules for `docs/package/README.md`, the README shipped in every package. Readers: developers who use the packages, and their coding agents. Not the `README.md` of the repo.

## Scope

- The README covers which parts exist and how they work together, with one path that works.
- It does not repeat the XML doc unless necessary for context.
- Documented: `Nodeheim.Domain`, `Nodeheim.Issues`, `Nodeheim.Persistence`, `JsonFormat`, `XmlFormat`, `FileStorage`.
- Not documented: `Nodeheim.Persistence.Adapters`, `IDocumentFormat.Parser`, `IDocumentFormat.CreateWriter`; behaviour planned but not built.
- Strategies and variants (handling issues, reading several content versions, complex section content) stay out.
- Do not move content out of the README or split it into further files unless the task says so.

## Content

- Each concept in one or two sentences, including who decides what.
- A snippet shows the smallest realistic pattern. Where the developer decides, one sentence says so.
- A tool the README names gets a snippet.

## Rules for every change

- Every statement matches the code and the XML doc.
- Rules say what holds and what works; technical limits keep their exact content.
- A snippet shows one way that works. Where another way is recommended, the text says so and why.
- Names of types, members, packages and issue codes exactly as in the code, in code formatting.
- Terms as in `docs/UBIQUITOUS-LANGUAGE.md`; one word for one concept.
- Language: Google developer documentation style guide. Short factual sentences, present tense, no advertising, no judging adjectives.
- No statement on an order of children, values, names or `repetition`s. Exception: the order in which `Write` returns the children does not affect the `state id`.
- No statement on threads. Exactly two exceptions: `SaveAsync` builds the file content, including `Write` of each `section mapper`, on the calling thread before its first `await`, so saving a large document from the user interface thread blocks it for that time. `LoadAsync` does not return to the caller's context after reading, so `Read` of each `section mapper` can run on another thread; the user interface is updated after the `await`.
- A snippet that starts a file shows its `using`s.
- Each snippet that is one part of a file has a line directly above it with file name, letter and content, for example "`NodeLabelsMapper.cs` **(b)**: write the section". Letters start anew per file; no running numbers.
- Every snippet compiles and runs.
- No links of any kind (GitHub, relative, internal documents), no badges. `docs/DOCUMENT-SPECIFICATION.md` may be mentioned, as a file in the package; `docs/UBIQUITOUS-LANGUAGE.md` is not mentioned.
