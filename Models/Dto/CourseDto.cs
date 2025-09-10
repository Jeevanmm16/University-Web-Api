namespace UniversityApi.Models.Dto
{
    public class CourseDto
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public List<StudentDto> Students { get; set; }
    }
}
