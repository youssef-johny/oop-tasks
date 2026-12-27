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

The [Library Management System](Task%201%20-%20Library%20Management%20System/README.md) manages books and members, lends and returns books by ISBN, and displays available books.

## Task 2 — Student Grade Management System

The [Student Grade Management System](Task%202%20-%20Student%20Grade%20Management%20System/README.md) stores subject grades, calculates averages and letter grades, ranks students, and filters by letter grade.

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
