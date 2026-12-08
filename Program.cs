using KnowledgeAcademy.Data;
using KnowledgeAcademy.Models;
using Microsoft.EntityFrameworkCore;

using var db = new AcademyDbContext();

db.Database.EnsureDeleted();
db.Database.Migrate();

// 1. Instructors
var ahmad = new Instructor { Name = "Ahmad", Email = "ahmad@academy.com" };
var sara = new Instructor { Name = "Sara", Email = "sara@academy.com" };

// 2. Courses
var csharp = new Course { Title = "C#", Price = 250, Hours = 40, Instructor = ahmad };
var sql = new Course { Title = "SQL Server", Price = 180, Hours = 30, Instructor = ahmad };
var react = new Course { Title = "React", Price = 300, Hours = 50, Instructor = sara };
var html = new Course { Title = "HTML & CSS", Price = 150, Hours = 20, Instructor = sara };

// 3. Students
var omar = new Student { Name = "Omar", Age = 20 };
var lina = new Student { Name = "Lina", Age = 23 };
var khaled = new Student { Name = "Khaled", Age = 28 };

// 4. Enrollments: Omar 3, Lina 2, Khaled 1
Enrollment Enroll(Student student, Course course) =>
    new() { Student = student, Course = course, EnrollmentDate = DateTime.Now };

db.AddRange(
    Enroll(omar, csharp), Enroll(omar, sql), Enroll(omar, react),
    Enroll(lina, csharp), Enroll(lina, html),
    Enroll(khaled, react));

db.SaveChanges();
Console.WriteLine("Data added successfully.");