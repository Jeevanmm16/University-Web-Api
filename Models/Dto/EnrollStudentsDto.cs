using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace UniversityApi.Models.Dto
{
   
    public class EnrollStudentsDto
    {
        public List<int>? ExistingStudentIds { get; set; }
        [ValidateNever]
        public List<CreateStudentDto>? NewStudents { get; set; }

        // optional, but menu will set this
        public string? Mode { get; set; }
    }

}
