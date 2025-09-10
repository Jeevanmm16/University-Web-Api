using System.ComponentModel.DataAnnotations;
using UniversityApi.Data;

namespace UniversityApi.CustomActionFilters
{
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
