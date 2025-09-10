using UniversityApi.Models.Domain;

namespace UniversityApi.Repositories
{
    public interface ICourseRepository 
    {
       
        Task<(List<Course> Courses, int Total)> GetPagedCoursesAsync(int page, int pageSize, string? search = null);
        Task<Course?> GetCourseWithStudentsAsync(int id);
        Task<Course> CreateCourseAsync(Course course);
        Task<Course?> UpdateCourseAsync(int id, Course updatedCourse);
        Task<Course?> DeleteCourseAsync(int id);
    }
}
