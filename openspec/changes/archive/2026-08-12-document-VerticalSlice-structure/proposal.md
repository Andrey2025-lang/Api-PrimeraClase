## Why

The solution was recently converted from Clean Architecture to Vertical Slice Architecture (VSA), but its structure and conventions are only visible in the code itself. New contributors and future changes have no single reference describing how slices are organized, what belongs in each slice, and what the shared infrastructure provides.

## What Changes

- Add a documentation file describing the VSA structure of the `HackerRank1` project.
- Document the folder layout (`Features/`, `Domain/`, `Infrastructure/`, `Controllers/`), the per-slice pattern (request record, handler, validator, response), and the role of each shared component.
- Document the established conventions: MediatR for dispatch, FluentValidation via the `ValidationBehavior` pipeline, thin controllers that only send requests, direct `LibraryContext` usage in handlers, `AsNoTracking()` on reads, and error mapping via `ExceptionHandlingMiddleware`.
- No project code, behavior, or API surface changes.

## Capabilities

### New Capabilities

None. This is a documentation-only change; no spec-level behavior changes.

### Modified Capabilities

None. No existing requirement changes.

> This change opts out of spec deltas (`skip_specs: true`) because it adds documentation and does not alter system behavior.

## Impact

- **Code**: None (no source changes).
- **Docs**: One new file added to the repository (VSA architecture reference).
- **Dependencies**: None.
- **APIs**: None (no endpoint or contract changes).