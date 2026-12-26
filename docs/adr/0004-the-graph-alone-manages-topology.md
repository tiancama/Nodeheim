# ADR-0004: The graph alone manages topology

**Status:** accepted

**Date:** 2026-08-31

Only the graph adds and removes nodes and connects or disconnects them. This guarantees that a connection is always entered on both sides.

*Rejected:* nodes that connect themselves, because a node cannot check whether both nodes belong to the same graph.
