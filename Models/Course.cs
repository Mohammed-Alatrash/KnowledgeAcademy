using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace KnowledgeAcademy.Models;

public class Course
{
    public int Id { get; set; }
    [MaxLength(150)] public string Title { get; set; } = "";
    [Precision(10, 2)] public decimal Price { get; set; }
    public int Hours { get; set; }

    public int InstructorId { get; set; }
    public Instructor Instructor { get; set; } = null!;
    public List<Enrollment> Enrollments { get; set; } = [];
}