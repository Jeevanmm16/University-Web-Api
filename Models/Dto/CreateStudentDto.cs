using System.ComponentModel.DataAnnotations;
using UniversityApi.CustomActionFilters;
using UniversityApi.Data;

namespace UniversityApi.Models.Dto
{
    public class CreateStudentDto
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
    public class UniqueEmailAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                return ValidationResult.Success;

            var context = (UniversityDbContext)validationContext.GetService(typeof(UniversityDbContext));
            var dto = validationContext.ObjectInstance;

            // Get student Id if updating (optional)
            var studentIdProperty = dto.GetType().GetProperty("StudentId");
            int currentId = studentIdProperty != null ? (int)studentIdProperty.GetValue(dto)! : 0;

            bool exists = context!.Students
                .Any(s => s.Email == value.ToString() && s.StudentId != currentId && !s.IsDeleted);

            if (exists)
                return new ValidationResult(ErrorMessage ?? $"Email '{value}' is already in use.");

            return ValidationResult.Success;
        }
    }
}
