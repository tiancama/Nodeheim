# Nodeheim Document Specification

A Nodeheim document holds a graph together with the data of your application.

This specification states what Nodeheim promises for format version `0.2`. More may work, but can change. Version `0.2` is experimental: a later version of Nodeheim may not load these files.

The content of a `section` is yours. As its `owner`, you decide its structure and meaning, using the `name`s, `value`s and levels described below.

```json
{
  "nodeheimFormat": "0.2",
  "stateId": "b5afbf4edf22c9ec79cecbe21c08bc30",
  "sections": {
    "engine.graph": {
      "contentVersion": "0.2",
      "content": {
        "connections": {
          "connection": [
            {
              "id": [
                "02842e5d-b9cc-4eb3-bdeb-da503b15a268",
                "c7217d6b-e5c5-46b1-90cd-74064460bf48"
              ]
            }
          ]
        },
        "nodes": {
          "id": [
            "02842e5d-b9cc-4eb3-bdeb-da503b15a268",
            "c7217d6b-e5c5-46b1-90cd-74064460bf48"
          ]
        }
      }
    },
    "myApp.labels": {
      "contentVersion": "1.0",
      "content": {
        "labels": {
          "label": [
            {
              "node": "02842e5d-b9cc-4eb3-bdeb-da503b15a268",
              "text": "Start"
            },
            {
              "node": "c7217d6b-e5c5-46b1-90cd-74064460bf48",
              "text": "Goal"
            }
          ]
        }
      }
    }
  }
}
```

If no `owner` `myApp` is registered, Nodeheim keeps the section and reports a `discrepancy`.

**Terms**

- `Nodeheim`: the .NET library that reads and writes Nodeheim documents.
- `document`: one Nodeheim file.
- `section`: a self-contained part of a `document` that belongs to one `owner`.
- `owner`: the part of Nodeheim or of an application that defines the structure and meaning of the `content` of its `section`s; `engine.graph` belongs to Nodeheim itself.
- `envelope`: the structure of a `document` up to and including the `section` level: `nodeheimFormat`, `stateId`, `sections`, and per `section` its `contentVersion` and `content`. Nodeheim reads it; the inside of `content` is read by the `owner`.
- `model`: the object in memory that an `owner` creates from the `content` of a `section` on load and writes back on save.
- `repetition`: the `child`s with the same `name` under one `branch`, written as one list. An `owner` can state a `name` as a repetition; it is then written as a list also with zero or one `child`.
- `format version`: the `value` of `nodeheimFormat`; it versions the `envelope` and the `document tree`. `content version`: the `value` of `contentVersion`; it versions the `content` of one `section`.

Rules marked → `document rejection`, → `section rejection` or → `discrepancy` name how Nodeheim responds today; → Issues at the end of this file.

**Document tree**

- A file forms a `document tree` of `tree element`s. Each `tree element` has a `name` and is either a `leaf` with a `value` (possibly empty) or a `branch` with at least one `child`. The topmost `tree element` is the `root element`.
- `name`s may repeat among siblings. The order of the `child`s carries no meaning; Nodeheim writes them in canonical order (→ Canonical form). Comparison is ordinal: character by character; upper and lower case differ.
- `valid name`s: first character `A–Z a–z _`, further characters `A–Z a–z 0–9 . - _`; must not begin with `xml` in any combination of upper and lower case.
- `value`: character set of XML 1.0, no lone surrogates.
- At most 32 levels; the `root element` is level 1.
- A violation of this section or a syntax error → `document rejection`.

**Value kinds**

- Number: written in the shortest form that reads back as the same number, with `.` as decimal point; negative zero as `0`. When read: decimal notation with optional sign, `.` and exponent, for example `-1.5e3`, `.5`, `5.`, `007`.
- Integer: written with the invariant culture as digits, with a leading `-` if negative. When read: optional sign `+` or `-`, then digits; leading zeros are allowed. The range is that of a signed 64-bit integer; a value outside it is not valid.
- GUID: written in format D in lowercase. When read: format D, N, B, P or X, in upper or lower case. Compared as a GUID.
- Space, tab, LF and CR at the edges are ignored for number, integer and GUID.

**Document**

- `root element`: `name` `nodeheim`, otherwise `document rejection` "not a Nodeheim document".
- `child`s: exactly one each of `nodeheimFormat`, `stateId`, `sections`; no others.
- `nodeheimFormat`: `leaf` with `value` `0.2`. Checked before the rest of the structure. Missing or more than once → `document rejection` "not a Nodeheim document"; another version → `document rejection`.
- `stateId`: `leaf`, any `value`. If it differs from the computed one (→ Canonical form) → `discrepancy`; the document is loaded in full.
- `sections`: `branch` with at least one `child`; each `child` is a `section`, its `name` is the `section name`, each at most once. Checked before any `section` is read.
- `section`: its `contentVersion` and `content` are passed to the `owner` of the `section`.
- `content`: exactly once, `leaf` or `branch`. An empty `content` counts as present: a `leaf` whose `value` is empty or only whitespace (space, tab, LF, CR). Missing, more than once, or a `leaf` with any other `value` → `section rejection`.
- `contentVersion`: optional; at most once, as a `leaf`; two parts, each of one or more digits `0–9`, separated by `.`. Each part is a whole number; leading zeros are allowed and change nothing: `015.2` equals `15.2`, `0.015` equals `0.15`. Not a decimal number: `0.15` and `0.150` differ. The range of a part is not promised. Missing → no issue. More than once, a `branch` or another form → one `discrepancy`; it is not passed to the `owner`. The `owner` decides which versions it accepts.
- Any other `child` of a `section` → one `discrepancy` per occurrence; it is not passed to the `owner`.
- A violation of the rules for the `root element`, `nodeheimFormat`, `stateId` or `sections`, another `child` of the `root element`, or a repeated `section name` → `document rejection`.
- Known `section name`: `engine.graph`. An unknown `section` is not passed to an `owner` → `discrepancy`.
- An unknown `section` reports only its `discrepancy`.
- A `section` that gives no model (unknown, or with a `section rejection` from the envelope or its `owner`) is kept and written back on save with unchanged content, in canonical form; a model of the same `section name` replaces it.

**`engine.graph`**

- `contentVersion`: Must equal `0.2`. Otherwise or missing → `section rejection`.
- `content`: exactly one each of `nodes` and `connections`. Otherwise → `section rejection`.
- `child`s of `content` not named `nodes` or `connections`, of `nodes` not named `id`, of `connections` not named `connection`, and of a `connection` not named `id` → `discrepancy`; they are left out.
- `nodes`, `connections`, `connection`: a `leaf` with an empty `value` or only whitespace (space, tab, LF, CR) counts as having no `child`s. `nodes` or `connections` as a `leaf` with any other `value` → `section rejection`.
- Node ID: GUID (→ Value kinds).
- `id` in `nodes`: `leaf` with a node ID.
- `connection`: exactly two `child`s `id`, each a `leaf`, with different node IDs from `nodes`; undirected.
- An `id` in `nodes` or a `connection` that does not meet these rules or repeats an earlier one → `discrepancy`; it is left out, the rest is loaded. Connections to nodes that were left out are dropped.
- The `child`s of a `tree element` that is left out are not checked.

**Format recognition**

- The mapping is chosen by content, not by file extension: after an optional BOM and whitespace (space, tab, LF, CR), the first character `{` or `[` → JSON, `<` → XML. Any other character or none → `document rejection` "unknown format".

**Mapping to JSON**

- UTF-8; a BOM at the start is skipped. Syntax per RFC 8259, exactly one value. Invalid UTF-8 or a syntax error → `document rejection`.
- The value of the file is the `root element`; its `name` is `nodeheim`.
- object → `branch`; each property yields `child`s with its name. If an object yields no `child`s → `leaf` with an empty `value`. Duplicate name → `document rejection`.
- Property with an array: one `child` per array element, in order; empty array: no `child`. Without an array: exactly one `child`. Array as the value of the file or inside an array → `document rejection`.
- string → `leaf` whose `value` is the string; number, `true`, `false` → `leaf` whose `value` is the token as written in the file; `null` → `leaf` with an empty `value`.
- Escapes in strings and names are resolved; lone surrogates from `\uXXXX` → `document rejection`.

**Mapping to XML**

- UTF-8; a BOM at the start is skipped. Syntax per XML 1.0 with namespaces; DTD not allowed. Invalid UTF-8, `encoding` in the declaration other than UTF-8, a syntax error or a DTD → `document rejection`.
- Comments, processing instructions and attributes are skipped.
- Each XML element is a `tree element`; `name` = local name. Each XML element in the namespace `https://schemas.nodeheim.net/2026/anthology`, any prefix. The namespace never changes; the year in it denotes when it was defined, not a version. It is compared ordinally. Root XML element in another or no namespace → `document rejection` "not a Nodeheim document"; any other XML element → `document rejection`.
- XML element without child XML elements → `leaf`; its `value` is its character data, including CDATA sections. Empty XML element → `leaf` with an empty `value`.
- XML element with child XML elements → `branch`; whitespace (space, tab, LF, CR) between them is skipped, any other character data between them (mixed content) → `document rejection`.

**Canonical form**

The intended form of a Nodeheim document; this is how Nodeheim writes. Every canonical file loads; a kept `section` may still give a `section rejection`.

- Fixed order: in the `root element` `nodeheimFormat`, `stateId`, `sections`; within a `section`, `contentVersion` if the `owner` states one, then `content`, then any other `child`s.
- All other `child`s on every level, including the `section`s and all of `content`, are ordered by one rule, the same for every `owner`:
  - by `name`;
  - same `name`: `leaf` before `branch`;
  - `leaf`s by their `value`;
  - `branch`es by comparing their ordered `child`s in turn by this rule; a `branch` whose `child`s are a prefix of the other's comes first.
- `name`s and `value`s are compared as UTF-8 bytes. A `tree element` without `child`s counts as a `leaf`, also when it has a stated repetition; a stated repetition takes no part in the comparison. An empty repetition stands at the place of its `name`.
- The order of `child`s with the same `name` is not kept; an `owner` that needs an order writes it as data. The `stateId` does not depend on the order in the file.
- `stateId`: the first 16 bytes of the SHA-256 hash over the `document tree` without the `child` `stateId` of the `root element`, as lowercase hex. Depth-first traversal, each `tree element` before its `child`s, `child`s in canonical order. Per `tree element`: `name`, type byte (`0x00` `leaf`, `0x01` `branch`), then `value`, or the number of `child`s followed by the `child`s. `name` and `value` in UTF-8, preceded by their length in bytes; lengths and counts as 4 bytes, unsigned, big-endian. A stated repetition does not count: a `tree element` without `child`s is hashed as a `leaf`.
- `engine.graph`: Node ID as written per Value kinds. One `id` per node; each connection once. By the rule: `connections` before `nodes`; `id`s ascending; in a `connection` the smaller ID first; `connection`s by first, then second ID.
- JSON: root as an object. A `branch` as an object. A `name` that occurs more than once among the `child`s of a `tree element`, or that the `owner` of the `section` states as a repetition, as one property with an array, also with zero or one array element; in `engine.graph` these are `id` in `nodes`, `connection`, and `id` in `connection`. A `tree element` with a stated repetition is an object also without `child`s, the repetition as an empty array (`"nodes": { "id": [] }`). Every other `leaf` as a string. UTF-8 without BOM, indentation of two spaces, LF, LF at the end.
- XML: XML declaration; the Nodeheim namespace as the default namespace without a prefix. `value`s escaped, without CDATA sections, CR as `&#xD;`. A repetition as one XML element per `child`, each with the `name` of the repetition. A `leaf` with an empty `value` as an empty XML element, also with a stated repetition. UTF-8 without BOM, indentation of two spaces, LF, LF at the end.

**Issues**

The issues named in this specification describe how Nodeheim responds today. They are not part of the promise of this specification.

An `issue` is what loading reports about the file content: one of the following.

- `document rejection`: the `document` is not accepted. Loading ends; nothing further is reported.
- `section rejection`: the `section` is not accepted. Nothing further is reported from it; the other `section`s are read as usual.
- `discrepancy`: something deviates. It is reported, and reading continues as far as possible.
- An `issue` once reported stays reported.
