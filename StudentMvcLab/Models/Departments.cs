using System.ComponentModel.DataAnnotations;

namespace StudentMvcLab.Models;

public class Department
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Department name is required.")]
    [StringLength(80)]
    public string Name { get; set; } = string.Empty;

    // One department can have many courses.
    public List<Course> Courses { get; set; } = new();
}