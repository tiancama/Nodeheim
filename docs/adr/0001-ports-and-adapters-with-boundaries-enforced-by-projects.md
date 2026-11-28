# ADR-0001 — Ports and adapters, with boundaries enforced by projects

**Status:** accepted

**Commit:** `dcfabec`

Dependencies point inward (Ports & Adapters, Clean Architecture). Boundaries run along projects, so the compiler enforces them. Where a side is to be decoupled, a port crosses the boundary: it lies on the inner side, and an adapter in another project implements it (dependency inversion). Types of a specific technology (for example `System.Text.Json` or `System.Xml`) do not cross a boundary inward; general .NET types (`string`, `Stream`, collections) may.

*Rejected:* one project with folders, because the boundaries would be convention only.
