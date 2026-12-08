using System.ComponentModel.DataAnnotations;

namespace KnowledgeAcademy.Models;

public class Student
{
    public int Id { get; set; }
    [MaxLength(100)] public string Name { get; set; } = "";
    public int Age { get; set; }
    public List<Enrollment> Enrollments { get; set; } = [];
}