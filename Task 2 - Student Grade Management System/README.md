# Student Grade Management System

This C# console exercise stores students and subject grades in a gradebook. It supports adding, removing, and finding students, displaying averages, ranking students, and filtering by letter grade.

Grades range from 0 to 100. Letter grades use the unrounded average with cutoffs of 90 for A, 80 for B, 70 for C, and 60 for D. Lower averages receive F. Students without grades have an average of zero and contribute zero to the class average. The class average gives each student equal weight. Tied rankings are ordered by student ID.

## Run

Install the .NET 10 SDK. From this folder, run

```sh
dotnet run --project GradeManagement.csproj
```

## Build and test

```sh
dotnet build GradeManagement.csproj
dotnet build Tests/GradeManagement.Tests.csproj
dotnet run --project Tests/GradeManagement.Tests.csproj
```

The standalone check runner covers grade calculations, validation, student management, ranking, filtering, and display. It exits with an error if a check fails.
