# ADR-0005 — A document consists of sections, each with one owner

**Status:** accepted

**Commit:** `03fcd36`

A `document` is divided into `section`s. Each `section` belongs to exactly one `owner`, which alone defines the structure and meaning of its `content`; the `section type` begins with the name of its `owner`, so that `owner`s cannot collide. An `owner` takes part through a port (ADR-0001), the `section mapper`. The code that coordinates loading and saving knows no `owner` and treats every `owner` alike. The shape of the port is not part of this decision.

This makes the `document` a frame for data whose kinds are not known in advance, including data of mods: a new kind of data needs an `owner`, not a change to loading and saving. It applies the rule that data belongs to whoever defines its meaning.

*Rejected:* one fixed document schema, because every new kind of data would require changing loading, saving and the format.
