using UniversityApi.Models.Domain;

namespace UniversityApi.Repositories
{
    public interface IStudentRepository 
    {
        Task<(List<Student> Students, int Total)> GetPagedStudentsAsync(int page, int pageSize, string? search = null);
        Task<Student?> GetStudentWithCourseAsync(int id);
        Task<Student> CreateAsync(Student student);
        Task<Student?> UpdateAsync(int id, Student student);
        Task<Student?> DeleteAsync(int id, bool hardDelete = false);
        Task<List<Student>> EnrollStudentsAsync(int courseId, List<int>? existingStudentIds = null, List<Student>? newStudents = null);

    }
}
