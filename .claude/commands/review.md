Review the current uncommitted changes for code quality issues.

Run `git diff` to see what changed, then analyze for:

1. **Logic errors** — null refs, off-by-one, race conditions
2. **Convention violations** — check against the root CLAUDE.md
3. **Missing tests** — flag any new public methods without test coverage
4. **API contract changes** — breaking changes to request/response DTOs

Format output as:

## Review Summary
- **Files changed**: N
- **Issues found**: N (X critical, Y warnings, Z suggestions)

## Issues
### [CRITICAL/WARNING/SUGGESTION] Title
**File**: path:line
**Description**: ...
**Suggested fix**: ...
