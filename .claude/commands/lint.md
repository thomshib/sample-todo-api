Run code formatting and analysis:

```bash
dotnet format TodoApi.sln --verify-no-changes --verbosity diagnostic
```

If formatting issues are found, ask the user if they want to auto-fix with:
```bash
dotnet format TodoApi.sln
```

Then check for any analyzer warnings:
```bash
dotnet build TodoApi.sln -warnaserror
```
