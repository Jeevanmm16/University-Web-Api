using UniversityApi.Repositories;

namespace UniversityApi.UnitofWork
{
    public interface IUnitOfWork : IDisposable
    {
        ICourseRepository Courses { get; }
        IStudentRepository Students { get; }
        Task<int> SaveAsync();
    }
}
