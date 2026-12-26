# ADR-0002: Nodes have identity

**Status:** accepted

**Date:** 2026-08-29

Every `Node` has its own identity (`Guid`), so that it stays the same `Node` across saving and loading and data outside the `Graph` can refer to it. The identity is assigned on creation unless one is given, for example when a saved `Graph` is restored.

*Rejected:* a sequential counter, because it is shared state that would have to be kept in step on restore.
