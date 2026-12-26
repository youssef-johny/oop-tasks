# OOP Tasks

Two independent C# console exercises covering basic object-oriented programming and collections.

## Folder structure

```text
oop-tasks/
├── Task 1 - Library Management System/
│   ├── Book.cs
│   ├── Member.cs
│   ├── Library.cs
│   ├── Program.cs
│   ├── LibraryManagement.csproj
│   ├── README.md
│   └── Tests/
│       ├── LibraryManagement.Tests.csproj
│       └── Program.cs
├── Task 2 - Student Grade Management System/
│   ├── Student.cs
│   ├── GradeBook.cs
│   ├── Program.cs
│   ├── GradeManagement.csproj
│   ├── README.md
│   └── Tests/
│       ├── GradeManagement.Tests.csproj
│       └── Program.cs
└── README.md
```

## Task 1 — Library Management System

Manage books and members, lend and return books by ISBN, and display available books. The library keeps availability and member borrowing records synchronized.

## Task 2 — Student Grade Management System

Manage students and subject grades, calculate averages and letter grades, rank students, and filter by letter grade.

## Run and verify

Install the .NET 10 SDK. From the repository root, run the applications with

```sh
dotnet run --project "Task 1 - Library Management System/LibraryManagement.csproj"
dotnet run --project "Task 2 - Student Grade Management System/GradeManagement.csproj"
```

Build both projects and their check runners with

```sh
dotnet build "Task 1 - Library Management System/LibraryManagement.csproj"
dotnet build "Task 1 - Library Management System/Tests/LibraryManagement.Tests.csproj"
dotnet build "Task 2 - Student Grade Management System/GradeManagement.csproj"
dotnet build "Task 2 - Student Grade Management System/Tests/GradeManagement.Tests.csproj"
```

Run the standalone automated checks with

```sh
dotnet run --project "Task 1 - Library Management System/Tests/LibraryManagement.Tests.csproj"
dotnet run --project "Task 2 - Student Grade Management System/Tests/GradeManagement.Tests.csproj"
```

Each check runner exits with an error if a check fails. See the README in each task folder for details.
