using System.ComponentModel.DataAnnotations;

namespace UniversityApi.Models.Dto
{
    public class CreateCourseDto
    {
        [Required(ErrorMessage = "Course name is required")]
        [MaxLength(100, ErrorMessage = "Course name cannot exceed 100 characters")]
        public string CourseName { get; set; } = null!;

        public string? Description { get; set; }
    }

}
