Run tests with code coverage using coverlet:

```
dotnet test TodoApi.sln --collect:"XPlat Code Coverage" --results-directory ./coverage
```

Report the line/branch coverage percentages. Flag any files below 80% coverage.
