using Microsoft.Identity.Client.NativeInterop;
using System.ComponentModel.DataAnnotations;

namespace KnowledgeAcademy.Models;

public class Instructor
{
    public int Id { get; set; }
    [MaxLength(100)] public string Name { get; set; } = "";
    [MaxLength(150)] public string Email { get; set; } = "";
    public List<Course> Courses { get; set; } = [];
}