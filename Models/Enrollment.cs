using Microsoft.EntityFrameworkCore;

namespace KnowledgeAcademy.Models;

public class Enrollment
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public DateTime EnrollmentDate { get; set; }
    [Precision(5, 2)] public decimal? Grade { get; set; }
}