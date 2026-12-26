# Library Management System

This C# console exercise models books, members, and a library. The library registers members, adds books, lends and receives books by ISBN, and displays available books. Lending and returning keep the book and member records synchronized.

## Run

Install the .NET 10 SDK. From this folder, run

```sh
dotnet run --project LibraryManagement.csproj
```

## Build and test

```sh
dotnet build LibraryManagement.csproj
dotnet build Tests/LibraryManagement.Tests.csproj
dotnet run --project Tests/LibraryManagement.Tests.csproj
```

The standalone check runner exits with an error if a check fails. Use `Library.LendBook` and `Library.ReceiveBook` for library loans and returns.
