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
- A snippet shows the smallest correct pattern and no policy of its own. Where the developer decides, a sentence says so.
- A tool the README names gets a snippet.

## Rules for every change

- Every statement matches the code and the XML doc.
- Names of types, members, packages and issue codes exactly as in the code, in code formatting.
- Terms as in `docs/UBIQUITOUS-LANGUAGE.md`; one word for one concept.
- Language: Google developer documentation style guide. Short factual sentences, present tense, no advertising, no judging adjectives.
- No statement on an order of children, values, names or `repetition`s.
- No statement on threads.
- A snippet that starts a file shows its `using`s.
- Every snippet compiles and runs.
- No links of any kind (GitHub, relative, internal documents), no badges. `docs/UBIQUITOUS-LANGUAGE.md` and `docs/DOCUMENT-SPECIFICATION.md` are not mentioned.
