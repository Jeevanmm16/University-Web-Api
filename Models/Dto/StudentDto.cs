namespace UniversityApi.Models.Dto
{
    public class StudentDto
    {
        public int StudentId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public int? CourseId { get; set; }
        public string? CourseName { get; set; }
    }
}
