using UniversityApi.Data;
using UniversityApi.Models.Domain;
using UniversityApi.Repositories;
using UniversityApi.Services;

namespace UniversityApi.UnitofWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly UniversityDbContext _context;
        private readonly ILoggerService _logger; // include logger

        public ICourseRepository Courses { get; }

        public IStudentRepository Students {  get; }

        public UnitOfWork(UniversityDbContext context, ILoggerService logger)
        {
            _context = context;
            _logger = logger;

            // pass logger to repositories
            Courses = new CourseRepository(_context, _logger);
            Students= new StudentRepository(_context, _logger);
         
        }

        public async Task<int> SaveAsync()
        {
            _logger.Log("Saving changes to the database via UnitOfWork");
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
