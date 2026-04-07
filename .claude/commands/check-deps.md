Check NuGet dependencies for issues:

1. **Outdated packages**:
   ```bash
   dotnet list package --outdated
   ```

2. **Vulnerable packages**:
   ```bash
   dotnet list package --vulnerable
   ```

3. **Deprecated packages**:
   ```bash
   dotnet list package --deprecated
   ```

Summarize findings in a table: Package | Current | Latest | Issue.
Recommend specific upgrade commands for any critical issues.
