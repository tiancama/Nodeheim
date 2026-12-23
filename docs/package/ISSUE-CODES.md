# Issue codes

Every issue code that Nodeheim reports while loading. Each has one of three effects:

- **document rejection:** the document is not accepted. `Load` returns `null`, and nothing further is reported.
- **section rejection:** the section is not accepted. The document is loaded without the model of the section, and the section is kept for the next `Save`.
- **discrepancy:** something deviates. It is reported, and loading continues; the affected part can be missing from the loaded document.

`Issue.Kind` is `Rejection` for both kinds of rejection; the result of `Load` tells them apart.

| Code | Effect | Meaning |
|---|---|---|
| `format:invalidSyntax` | document rejection | The bytes do not follow the syntax of the document format, such as JSON or XML. |
| `format:invalidCharacter` | document rejection | A name or value contains a character that is not permitted, such as a character that XML 1.0 does not permit. |
| `format:maxLevelsExceeded` | document rejection | The document tree has more than `TreeElement.MaxLevels` levels. |
| `format:duplicateKey` | document rejection | A JSON object contains the same name more than once. |
| `format:valueAndChildren` | document rejection | An XML element contains both child XML elements and text that is not only whitespace. |
| `format:unmappableArray` | document rejection | A JSON array cannot be mapped to the document tree, because it is not the value of a property. |
| `format:notNodeheimDocument` | document rejection | The bytes are not a Nodeheim document. |
| `format:foreignNamespace` | document rejection | An XML element below `nodeheim` lies outside the Nodeheim namespace. |
| `format:invalidEncoding` | document rejection | The bytes of a document are not valid UTF-8, or the XML declaration names an encoding other than UTF-8. |
| `format:invalidName` | document rejection | The name of a tree element is not a valid name. |
| `format:unknownFormat` | document rejection | No registered document format recognizes the content of the file. |
| `document:unsupportedFormatVersion` | document rejection | The document has a format version that is not supported. |
| `document:invalidStructure` | document rejection | The structure of the document does not match the format, such as a missing, repeated, or unexpected tree element, or a branch where a leaf is expected. |
| `document:invalidSectionStructure` | section rejection | A section does not have exactly one `content`, or its `content` is a leaf whose value contains more than whitespace. |
| `engine.graph:unsupportedContentVersion` | section rejection | The section `engine.graph` has an unsupported content version. |
| `engine.graph:invalidStructure` | section rejection | The content of `engine.graph` does not have the expected structure. |
| `document:unknownSection` | discrepancy | A document contains a section of an unknown section name. |
| `document:stateIdMismatch` | discrepancy | The content of a document does not match its state id. |
| `document:unexpectedChild` | discrepancy | A section contains a tree element that the format does not expect. |
| `document:invalidContentVersion` | discrepancy | The content version of a section occurs more than once, is a branch, or is not in the form `major.minor`. |
| `engine.graph:invalidItem` | discrepancy | An item in `engine.graph` is invalid or duplicate and is skipped. |
| `engine.graph:unexpectedChild` | discrepancy | The content of `engine.graph` contains a tree element that the format does not expect. |
