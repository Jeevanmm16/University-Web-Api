namespace UniversityApi.Models.Domain
{
    public class Student
    {
        public int StudentId { get; set; }
        public string FirstName { get; set; } 
        public string LastName { get; set; }
        public string Email { get; set; }
        public bool IsDeleted { get; set; } 
        public int? CourseId { get; set; }
        public Course? Course { get; set; }
    }
}
