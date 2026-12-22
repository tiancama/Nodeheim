# UBIQUITOUS-LANGUAGE.md — Nodeheim

Binding terms of the project. One term, one meaning; no synonyms. Reasons → `adr/` (`ADR-NNNN`).

---

## Project roles

| Term | Note |
|---|---|
| `domain` / `persistence contract` / `adapter` / `application service` / `cross-cutting library` | roles of the engine's projects (`CLAUDE.md`, invariant 1) |

## Application side

| Term | Note |
|---|---|
| `frontend` | part of an application that the user works with; decides about `discrepancy`s, never persistence |
| `composition root` | the one place where an application assembles its building blocks; in the engine's API: `DocumentRepositoryBuilder` |

## Domain

| Term | Note |
|---|---|
| `Node` | point in the graph; holds its neighbors itself · `ADR-0003` |
| `Neighbor`, object reference | connection (domain); not an object, mutual · `ADR-0003` |
| `Graph` | space of `Node`s and connections, without identity; sole manager of the topology · `ADR-0004` |
| `Guid Id` | identity; `init` · `ADR-0002` |

## Document

| Term | Note |
|---|---|
| `document` | stored unit of `envelope` and `section`s |
| `NodeheimDocument` | a `document` as applications see it, loaded or new (`IDocumentRepository.Create`); holds the live model of every registered `section key`, keyed by `section key` · `ADR-0005` |
| `model` | the object an application works with for one `section`, in memory; its C# type is given by the `section key` (`TModel`); created by the `section mapper` on load or attached with `NodeheimDocument.Set`; live: changes to it are saved; for the `engine` the `Graph`. One `model` per `section`, not per `owner` |
| `envelope` | structure of a `document` up to and including the `section` level: `document header`, `sections`, and per `section` its `contentVersion` and `content`; read and written by the `application service`, never by an `owner` |
| `document header` | the part of the `envelope` that identifies the `document`: `nodeheimFormat`, `stateId` |
| `section` | self-contained area of one `owner` in the `document`, with its own `content version`; type `Section` |
| `section name` | `name` of a `section` in the `document`, for example `engine.graph`: the owner name, `.`, and the `local name`; unique within a `document` |
| `section key` | identifies a `section` in code and carries the type of its model; type `SectionKey<TModel>`; its `Name` is the `section name` |
| `local name` | the part of a `section name` after its last `.`, for example `graph` in `engine.graph` |
| `owner` | responsible for a `section`; defines the structure and meaning of its `content`, sets the prefix of the `section name`. An `owner` can have several `section`s. Identified by its name |
| `section mapper` | port of an `owner` that turns one `section` into a model and back; type `ISectionMapper<TModel>` |
| `engine` | `owner` of the engine itself (`engine.graph`); all other `owner`s belong to applications or mods |
| `format version` / `content version` | `nodeheimFormat`: `envelope` and `document tree` / only the `content` of a `section` |
| `state id` | identifies the content of a `document`: derived from the `document tree`, so it changes only when the `document tree` changes and is the same in every `document format` |

## Document formats and storage

| Term | Note |
|---|---|
| `document format` | JSON or XML: mapping between `document tree` and bytes; one `adapter` each; type `IDocumentFormat` |
| `storage` | where the bytes of a `document` are kept; moves only bytes; port `IDocumentStorage`; reports its failures as `StorageException` |

## Document tree

| Term | Note |
|---|---|
| `document tree` | format-neutral model of a `document`: tree of `tree element`s. The `value kind` of a `value` is decided by the `owner` when reading, not by the file |
| `tree element` | part of the `document tree`; has a `name` and either a `value` or `child`ren; type `TreeElement` |
| `root element` | topmost `tree element` |
| `name` | name of a `tree element`; may repeat among siblings |
| `valid name` | `name` that follows the naming rule; checked by `TreeElement.IsValidName` |
| `branch` / `leaf` | `tree element` with `child`ren / `tree element` with a `value` |
| `value` | content of a `leaf`, a string; `TreeElement.Value` |
| `child` | direct sub-`tree element` of a `branch` |
| `parent` | `tree element` of which a `tree element` is a `child`; a `tree element` holds no reference to its `parent` |
| `repetition` | the `child`ren of one `name` under one `parent`, written as one; a `name` the `owner` states as a `repetition` is one also with zero or one `child`; built with `TreeElement.Leaves` and `TreeElement.Branches` |
| `level` | depth in the `document tree`; upper limit `MaxLevels` |
| `value kind` | kind as which an `owner` reads a `value`, for example number or GUID, each with an agreed form; converted by `TreeConvert` (never `value type`) |
| `build step` | call on the `IDocumentEntryBuilder` while building a `document tree` (GoF Builder: parser = director, `DocumentEntryBuilder` = concrete builder) |
| `write call` | call on the `IDocumentWriter`, the write port |
| `lexical form` | spelling in the file |
| `lexical tolerance` | a feature of the `lexical form` is tolerated if correct writers, including general tools of the base format, vary in it and it carries no meaning in Nodeheim documents |
| `lossless round-trip` | a `tree element` survives writing and reading unchanged |
| JSON token / XML node | syntax unit of the `document format`; never for `build step`s or `write call`s |

## Characters and encoding

| Term | Note |
|---|---|
| `code point` / `code unit` | Unicode character / single `char` (UTF-16). Indices in messages: code units of the decoded `string` |
| `line ending` | CR, LF, CRLF |

## Issues and errors

| Term | Note |
|---|---|
| `issue` | anything a stage reports; type `Issue` |
| `issue code` | identifies an `issue`; form `<place>:<code>`, for example `engine.graph:invalidItem`. A place with a dot is the `section name` of a `section`; a place without a dot belongs to the engine (`format`, `document`). Compared ordinally; the form is not validated |
| `rejection` | data not accepted because of its content, including syntax errors; prevents loading of the unit it belongs to: `document rejection` or `section rejection`; `Issue` with `Kind = Rejection` |
| `document rejection` | `rejection` after which nothing is loaded; `Load` returns `null`; no type of its own |
| `section rejection` | `rejection` after which that `section` gets no `model`; the rest of the `document` is loaded; no type of its own |
| `discrepancy` | deviation while loading; the affected part is not turned into a model, the unit it belongs to is loaded, for example an invalid item or an unknown `section`. Counterpart of `rejection`; `Issue` with `Kind = Discrepancy` |
| `finding` | `rejection` or `discrepancy` |
| `environment error` | error outside the code and the data, for example I/O; surfaces as an exception, from a `storage` as `StorageException`; distinguishable from a `contract violation`; no type `…Error` |
| `contract violation` | error in code → exception (Design by Contract) |

---

## Language rules

- "reference", "node", "type", "format" and "element" never alone: object reference; `Node` / XML node / JSON node; C# type; `document format` / `format version`; `tree element` / XML element / array element.
- `Edge` is not a term in use. Avoid `Entity` (DDD collision).
