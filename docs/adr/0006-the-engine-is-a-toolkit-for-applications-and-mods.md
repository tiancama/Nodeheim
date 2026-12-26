# ADR-0006: The engine is a toolkit for applications and mods

**Status:** accepted

**Date:** 2026-11-28

The engine is a general-purpose library and contains no code specific to any one application. Applications build on it through its public API; applications and mods extend it through its ports, for example as owners of sections. What a single application needs is built in that application, not in the engine.

*Rejected:* engine and application in one program, because the engine would take on the needs of one application and could not serve others, such as games, simulations or a server.
