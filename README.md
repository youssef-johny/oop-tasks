# Library Management System

A C# console example for the first OOP task. It models books, members, and a library that coordinates lending and returns.

## Run

Install the .NET 10 SDK, then run from the project directory.

```sh
dotnet run --project LibraryManagement.csproj
```

## Verify

```sh
dotnet build LibraryManagement.csproj
dotnet run --project Tests/LibraryManagement.Tests.csproj
```

The test project is a standalone check runner with no external test packages. It exits with an error if a check fails.

Use `Library.LendBook` and `Library.ReceiveBook` for coordinated changes to book availability and member borrowing lists.
