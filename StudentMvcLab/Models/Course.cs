using System.ComponentModel.DataAnnotations;

namespace StudentMvcLab.Models;

public class Course
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Course title is required.")]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    // This identifies the department that owns the course.
    [Display(Name = "Department")]
    public int DepartmentId { get; set; }

    public Department? Department { get; set; }

    // One course can have many student enrollments.
    public List<Enrollment> Enrollments { get; set; } = new();
}