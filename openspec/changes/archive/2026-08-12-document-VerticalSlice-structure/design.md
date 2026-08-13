## Context

The `HackerRank1` project was converted to Vertical Slice Architecture (see proposal.md - Why). The structure exists in code but has no written reference. The design below decides where the documentation lives, what it covers, and how it stays accurate.

## Goals / Non-Goals

**Goals:**
- Provide a single, authoritative reference for the project's VSA structure and conventions.
- Document the slice pattern so new features can be added consistently.
- Document shared infrastructure so its purpose is clear.

**Non-Goals:**
- No refactoring of existing code.
- No change to runtime behavior or API surface.
- No contribution guidelines beyond the VSA structure itself.

## Decisions

1. **Single markdown file in the project root** — Add `HackerRank1/ARCHITECTURE.md` as the reference. Rationale: it sits next to the code it describes, is versioned with it, and is easy to find. Alternatives considered: a doc in a top-level `docs/` folder (more overhead for a single-project repo) and README-only (README covers usage, keeping concerns separate).

2. **Content derived from the current code, not an idealized pattern** — The doc describes what exists today (e.g., shared capability-level response records, thin controllers, direct `LibraryContext` use) so it is accurate now. Rationale: a reference that describes a target state would mislead readers. Alternatives considered: documenting a "target" VSA layout — rejected because the change is documentation, not refactoring.

3. **Document conventions explicitly with concrete examples** — Include the per-slice file pattern (request record, validator, handler, response), the MediatR/FluentValidation wiring, `AsNoTracking()` on reads, and the error-mapping middleware. Rationale: these are the rules a contributor must follow to keep the architecture intact.

4. **Keep the doc aligned with the code at review time** — During implementation, verify each described file/path still exists before finalizing (the code may have drifted since this plan was written). Rationale: stale documentation is the main risk of a docs change.

## Risks / Trade-offs

- Doc becomes stale as the code evolves → Mitigation: keep the doc concrete and code-derived; reviewers update it when slices change.
- Over-prescription may conflict with future refactors → Mitigation: present conventions as current structure, not immutable mandates.