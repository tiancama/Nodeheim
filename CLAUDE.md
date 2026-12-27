# CLAUDE.md — Nodeheim

Nodeheim is a general-purpose engine library. Keep it free of code specific to any one application.

Terms: `docs/UBIQUITOUS-LANGUAGE.md`. Decisions: `docs/adr/`. Document format: `docs/DOCUMENT-SPECIFICATION.md`. Where no rule applies: established practice (DDD, Microsoft C# conventions). Code, comments and documents in English.

## Architecture invariants

1. **Dependencies point inward.** A project's role determines which roles it may reference, directly or transitively:
   - `domain`, `persistence contract`: none.
   - `adapter`: `persistence contract`.
   - `application service`: `domain`, `persistence contract`.
   - `cross-cutting library` (domain-free types only): none; any role may reference it, in addition to the roles listed.

   | Project | Role | Content |
   |---|---|---|
   | `Domain` | `domain` | graph |
   | `Persistence.Abstractions` | `persistence contract` | `document tree`, `section`, `section mapper`, value conversions, ports of `document format`s and `storage` (main namespace) · parser and `write call`s for `document format` authors (`.Adapters`) |
   | `Persistence` | `application service` | create, load, save; `envelope`; registration · `engine` owner |
   | `Persistence.Json`, `Persistence.Xml` | `adapter` | `document format` |
   | `Persistence.Files` | `adapter` | `storage` |
   | `Issues` | `cross-cutting library` | issues |

   The `domain`, the `persistence contract` and the `cross-cutting library` are shared: they are meant to be used across boundaries, as far as the roles above allow. Every other type stays on its side, apart from the public API offered to applications; data that leaves it is converted into the receiving side's own types. Ports only where a side is meant to be decoupled. Types of a specific technology (for example `System.Text.Json`, `System.Xml`) do not cross a boundary inward; general .NET types may. Test projects may reference the projects they test.
2. **Composition over inheritance.** Inheritance only for a true "is-a" with shared implementation, and for sum types (base type with a `private protected` constructor, `sealed` derived types). New classes are `sealed` unless designed for inheritance.
3. **References in the graph, IDs at the boundaries.** Inside the graph, `Node`s reach each other through direct references, never by looking up an ID; IDs are used only at boundaries, such as persistence or data outside the graph that refers to a `Node`.
4. **Topology ≠ position.** A `Node` carries only its identity and neighbors, a `Graph` only its `Node`s. A position is separate data that belongs to whoever defines it, never a member of `Graph` or `Node`.
5. **Data belongs to whoever defines its meaning.** Others access it only through that party's model or port.

## Conventions

- **Errors.** Problems in file content: `issue`s (`rejection` or `discrepancy`, per the specification). `environment error`s, such as I/O, and errors in code (wiring, violated contracts): exceptions.
- **Checks.** Check what the engine needs to stay stable; everything else belongs to whoever builds with it.
- **Public API.** Change public signatures and behaviour only as the task specifies. Nothing becomes `public` unless the task says so.
- **Specification.** `docs/DOCUMENT-SPECIFICATION.md` states what Nodeheim promises, not everything the code accepts. Update it in the same commit when a task changes a promise. Report a broken promise; do not change code or specification to hide it.
- **Questions.** Clarify before starting what affects the public API, the document format or the goal of the task. Decide the rest.
- **Code style.** Follow `.editorconfig`. Loops always with braces; guard clauses (`if` + `return`/`throw`) without. `=>` at the end of the line.
- **Member order** (as StyleCop SA1201–SA1204; StyleCop is not used): fields, constructors, events, properties, methods; within each: `public`, `internal`, `protected`, `private`; `const` before fields, `static` before instance.
- **XML doc.** When a task changes or adds a public member, including its behaviour, update its XML doc in the same commit, following `docs/XML-DOC-RULES.md`.
- **XML doc.** Types and members that package users cannot see get plain `//` comments, no XML doc, and only where the name is not enough. This includes `public` members of `internal` types and `internal` members shared through `InternalsVisibleTo`. Keep existing comments true in the same commit.
- **Package README.** When a task changes or adds a public member, including its behaviour, update `docs/package/README.md` in the same commit, following `docs/PACKAGE-README-RULES.md`.
- **Issue codes.** When a change adds, removes or changes an issue code or its effect, update `docs/package/ISSUE-CODES.md` in the same commit.
- **Changelog.** When a change is noticeable to a package user, add one line per change to section `[Unreleased]` of `CHANGELOG.md` (Keep a Changelog) in the same commit. No lines for internal refactoring, documentation fixes or tests.
- **Existing code.** These rules apply to new code. Do not change existing code to match them unless the task says so.

## Git

- Do not commit or push unless asked.
- Commit messages: Conventional Commits (`feat`, `fix`, `docs`, `refactor`, `test`, `build`, `chore`, `style`), 50/72 rule, body only if needed. One commit = one buildable unit. Breaking changes to the public API are marked with `!` (`refactor!:`).
