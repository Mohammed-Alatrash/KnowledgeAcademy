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

// 5. Increase a course price by 20%
sql.Price *= 1.20m;

// 6. Set a grade (key order: StudentId, CourseId)
db.Enrollments.Find(omar.Id, csharp.Id)!.Grade = 90;

// 7. Unenroll a student (student and course stay)
db.Enrollments.Remove(db.Enrollments.Find(omar.Id, react.Id)!);

// 8. Delete a student (enrollments are deleted by cascade)
db.Students.Remove(khaled);

db.SaveChanges();
Console.WriteLine("Update and delete done.");

Console.WriteLine("\n--- 9. Instructors and their courses ---");
foreach (var i in db.Instructors.Include(i => i.Courses))
{
    Console.WriteLine(i.Name);
    foreach (var c in i.Courses)
        Console.WriteLine($"  - {c.Title}");
}

Console.WriteLine("\n--- 10. Students and their enrollments ---");
foreach (var s in db.Students.Include(s => s.Enrollments).ThenInclude(e => e.Course))
{
    Console.WriteLine(s.Name);
    foreach (var e in s.Enrollments)
        Console.WriteLine($"  - {e.Course.Title} ({e.EnrollmentDate:yyyy-MM-dd})");
}

Console.WriteLine("\n--- 11. Courses over 200 ---");
foreach (var c in db.Courses.Where(c => c.Price > 200))
    Console.WriteLine($"{c.Title}: {c.Price}");

Console.WriteLine("\n--- 12. Courses ordered by hours ---");
foreach (var c in db.Courses.OrderBy(c => c.Hours))
    Console.WriteLine($"{c.Title}: {c.Hours} hours");

Console.WriteLine("\n--- 13. Students under 25 ---");
foreach (var name in db.Students.Where(s => s.Age < 25).OrderBy(s => s.Name).Select(s => s.Name))
    Console.WriteLine(name);

Console.WriteLine("\n--- 14. Sara's courses ---");
foreach (var title in db.Courses.Where(c => c.Instructor.Name == "Sara").Select(c => c.Title))
    Console.WriteLine(title);