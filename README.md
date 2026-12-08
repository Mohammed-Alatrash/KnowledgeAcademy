# Knowledge Academy

A console app that manages instructors, courses, students and enrollments using EF Core.

## Tech Stack
- C# / .NET 10
- Entity Framework Core 10
- SQL Server 2022

## Data Model
- One Instructor has many Courses
- Students and Courses are many-to-many through Enrollment (date and grade)

## Features
- Add instructors, courses, students and enrollments
- Update course price and student grade
- Unenroll a student and delete a student
- Reports using LINQ

## How to Run
1. Set your server name in `Data/AcademyDbContext.cs`.
2. Run `dotnet run`.

> Note: the app deletes and recreates `KnowledgeAcademyDb` on every run.