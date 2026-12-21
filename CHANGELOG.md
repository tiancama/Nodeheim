# Changelog

## [Unreleased]

### Added

- First delivery as NuGet packages.

### Changed

- `Load` returns the document despite a section rejection, without the model of that section.
- `Section.Content` is never `null`.
- New issue code `document:invalidSectionStructure` for a section without exactly one usable `content`.
