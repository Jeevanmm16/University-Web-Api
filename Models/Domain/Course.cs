namespace UniversityApi.Models.Domain
{
    public class Course
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; } 
        public string? Description { get; set; }
        public DateTime CreatedDate { get; set; }

        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
