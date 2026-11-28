# ADR-0004 — The graph alone manages topology

**Status:** accepted

**Commit:** `9c01139`

Only the `Graph` registers and removes `Node`s and connects or disconnects them. This guarantees that a connection is always entered on both sides.

*Rejected:* `Node`s that connect themselves (for example `Node.Connect(other)`), because a `Node` cannot check whether both `Node`s are registered in the same `Graph`.
