# Architecture Decision Records

One file per decision: `NNNN-title-in-lowercase-with-hyphens.md`. Numbers follow the order of recording and are never reused.

A record states the core of a decision, not where it is implemented: no file paths, folders or line references. Rejected alternatives only where they explain the decision. It is added once the decision holds in the code and refers to no file that changes.

- **Commit:** the first commit from which the record's text holds in the code. Set once.
- **Status:** `accepted`, or `superseded by ADR-NNNN`. The only part that changes after a record is added.
