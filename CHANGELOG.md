# Changelog

## [Unreleased]

### Added

- First delivery as NuGet packages.
- Issue code `document:invalidContentVersion` for a content version that occurs more than once, is a branch, or is malformed.

### Changed

- `Load` returns the document despite a section rejection, without the model of that section.
- `Section.Content` is never `null`.
- New issue code `document:invalidSectionStructure` for a section without exactly one usable `content`.
- `ISectionMapper<TModel>.ContentVersion` is optional (`ContentVersion?`); with `null`, no content version is written. Breaking: implementations must change the property type.
