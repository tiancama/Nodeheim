# Changelog

## [Unreleased]

### Added

- First delivery as NuGet packages.
- Unknown and rejected sections are kept and written back on save.
- Issue code `document:invalidContentVersion` for a content version that occurs more than once, is a branch, or is malformed.
- Issue code `document:stateIdMismatch` for content that does not match the state id in the file; the document is still loaded in full.
- `IDocumentRepository.ComputeStateId` returns the state id that `Save` would write, to detect unsaved changes. Breaking: implementations must add the method.
- `DocumentEntryBuilder.HasRejection`.
- `TreeConvert.ToValue(long)` and `TreeConvert.TryToInt64`.
- `DOCUMENT-SPECIFICATION.md` in the package `Nodeheim.Persistence`.

### Changed

- `Load` returns the document despite a section rejection, without the model of that section.
- `Section.Content` is never `null`.
- New issue code `document:invalidSectionStructure` for a section without exactly one usable `content`.
- Documents are written in a canonical order of their own, so equal content gives equal bytes.
- State ids of existing files change once, on their next save.
- The order of same-named children is not kept; an owner that needs an order writes it as data.
- `ISectionMapper<TModel>.ContentVersion` is optional (`ContentVersion?`); with `null`, no content version is written. Breaking: implementations must change the property type.
- After a document rejection, nothing further is reported.
- `TreeConvert.ToValue` converts a `long` directly, no longer through `double`; the state id of a document with large values can change once.
- `SectionIssues.Add` throws after a rejection. Breaking: a section mapper reports at most one rejection, as its last issue.
- `IssueDefinition` takes place, code and kind and checks the form; `Code` and `Kind` are read-only. Breaking: definitions must pass place and code separately.
