Perform a security audit on the codebase.

Scan all files under `src/` for:

1. **Injection flaws** — raw SQL, string interpolation in queries, unsanitized input
2. **Mass assignment** — binding request bodies directly to entities without DTOs
3. **Sensitive data exposure** — secrets in code, connection strings in appsettings.json
   committed without user-secrets, PII in logs
4. **Missing authorization** — endpoints without auth attributes (if auth is configured)
5. **Dependency vulnerabilities** — run `dotnet list package --vulnerable`
6. **CORS misconfiguration** — overly permissive origins
7. **Missing rate limiting** — endpoints without rate limit policies
8. **Insecure deserialization** — unsafe JSON options

Output a security report:

## Security Audit Report
**Risk Level**: LOW / MEDIUM / HIGH / CRITICAL
**Date**: (today)

### Findings
#### [CRITICAL/HIGH/MEDIUM/LOW] Title
- **Location**: file:line
- **CWE**: CWE-XXX
- **Description**: ...
- **Remediation**: ...
- **OWASP Category**: ...
