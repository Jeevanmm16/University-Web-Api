using System.ComponentModel.DataAnnotations;
using UniversityApi.CustomActionFilters;

namespace UniversityApi.Models.Dto
{
    public class UpdateStudentDto
    {
        [Required(ErrorMessage = "First name is required")]
        [MaxLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "Last name is required")]
        [MaxLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
        public string LastName { get; set; } = null!;

        [UniqueEmail(ErrorMessage = "This email is already taken.")]
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = null!;

        // Optional: assign student to a course
       
        public int? CourseId { get; set; }
    }
}
