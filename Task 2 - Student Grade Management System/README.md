# Student Grade Management System

This C# console exercise stores students and subject grades in a gradebook. It supports adding, removing, and finding students, displaying averages, ranking students, and filtering by letter grade.

Letter grades use the unrounded average with cutoffs of 90 for A, 80 for B, 70 for C, and 60 for D. Lower averages receive F. Students without grades have an average of zero and contribute zero to the class average. The class average gives each student equal weight.

The supplied implementation stores grades directly in a dictionary. Subject names and student IDs are case-sensitive. Letter-grade filtering is case-insensitive. Grade values are not restricted by the implementation.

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

The standalone check runner covers grade calculations, letter-grade boundaries, student management, ranking, filtering, and display. It exits with an error if a check fails.
