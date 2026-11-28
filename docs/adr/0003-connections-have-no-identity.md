# ADR-0003 — Connections have no identity

**Status:** accepted

**Commit:** `397632b`

A connection has no identity; it is only the way from one `Node` to the next. It consists of the mutual entry as `Neighbor` and is undirected: it can be traversed in either direction.

*Rejected:* an edge as an object of its own, because no property belongs to the connection alone.
