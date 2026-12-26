# ADR-0003: Connections have no identity

**Status:** accepted

**Date:** 2026-08-30

A connection has no identity; it is only the way from one node to the next. It exists only in that each of the two nodes holds the other as its neighbor, and it is undirected: it can be traversed in either direction.

*Rejected:* an edge as an object of its own, because no property belongs to the connection alone.
