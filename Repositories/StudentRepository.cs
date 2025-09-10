using Microsoft.EntityFrameworkCore;
using UniversityApi.Data;
using UniversityApi.Models.Domain;
using UniversityApi.Services;

namespace UniversityApi.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly UniversityDbContext _context;
        private readonly ILoggerService _logger;

        public StudentRepository(UniversityDbContext context, ILoggerService logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<(List<Student> Students, int Total)> GetPagedStudentsAsync(
      int page, int pageSize, string? search = null)
        {
            _logger.Log("GetPagedStudentsAsync called");

            // ✅ Normalize inputs
            if (page < 1) page = 1;
            if (pageSize <= 0) pageSize = 10; // fallback default

            var q = _context.Students
                .IgnoreQueryFilters()
                .Include(s => s.Course)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                q = q.Where(x =>
                    x.FirstName.Contains(s) ||
                    x.LastName.Contains(s) ||
                    x.Email.Contains(s));
                _logger.Log($"Filtering students by '{search}'");
            }

            var total = await q.CountAsync();

            var list = await q
                .OrderBy(s => s.LastName)
                .ThenBy(s => s.FirstName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (list, total);
        }

        public async Task<Student?> GetStudentWithCourseAsync(int id)
        {
            _logger.Log($"GetStudentWithCourseAsync {id}");
            return await _context.Students.IgnoreQueryFilters().Include(s => s.Course).FirstOrDefaultAsync(s => s.StudentId == id);
        }
        public async Task<Student> CreateAsync(Student student)
        {
            _logger.Log($"CreateAsync student {student.Email}");
            if (student.CourseId == 0)
                student.CourseId = null;

            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return student;
        }
        public async Task<Student?> UpdateAsync(int id, Student student)
        {
            _logger.Log($"UpdateAsync student {id}");

            var existing = await _context.Students.FirstOrDefaultAsync(s => s.StudentId == id);
            if (existing == null || existing.IsDeleted) return null;

            existing.FirstName = student.FirstName;
            existing.LastName = student.LastName;
            existing.Email = student.Email;

            // Only update CourseId if a new value is provided
            if (student.CourseId.HasValue)
            {
                existing.CourseId = student.CourseId > 0 ? student.CourseId : null;
            }

            await _context.SaveChangesAsync();
            return existing;
        }
        public async Task<Student?> DeleteAsync(int id, bool hardDelete = false)
        {
            _logger.Log($"Deleting student with Id {id}, HardDelete = {hardDelete}");

            var student = await _context.Students
             .IgnoreQueryFilters() // ignore global IsDeleted filter
             .FirstOrDefaultAsync(s => s.StudentId == id);

            if (student == null)
                return null;

            if (hardDelete)
            {
                _context.Students.Remove(student);
                Console.WriteLine($"Student {id} hard-deleted from DB");
            }
            else
            {
                if (student.IsDeleted)
                {
                    Console.WriteLine($"Student {id} is already soft-deleted");
                    return student; // return existing soft-deleted student
                }

                student.IsDeleted = true;
                Console.WriteLine($"Student {id} soft-deleted");
            }

            await _context.SaveChangesAsync();
            return student;
        }


        public async Task<List<Student>> EnrollStudentsAsync(int courseId,List<int>? existingStudentIds = null,List<Student>? newStudents = null)
        {
            Console.WriteLine($"EnrollStudentsAsync called for CourseId={courseId}");

            await using var tx = await _context.Database.BeginTransactionAsync();

            try
            {
                var course = await _context.Courses.FindAsync(courseId);
                if (course == null)
                    throw new KeyNotFoundException($"Course with id {courseId} not found.");

                var enrolled = new List<Student>();

                // Enroll existing students
                if (existingStudentIds != null && existingStudentIds.Any())
                {
                    var existing = await _context.Students
                        .Where(s => existingStudentIds.Contains(s.StudentId) && !s.IsDeleted)
                        .ToListAsync();

                    var foundIds = existing.Select(s => s.StudentId).ToHashSet();
                    var missing = existingStudentIds.Except(foundIds).ToList();
                    if (missing.Any())
                        throw new KeyNotFoundException($"Some student IDs were not found or are deleted: {string.Join(',', missing)}");

                    foreach (var s in existing)
                    {
                        if (s.CourseId == courseId)
                            throw new InvalidOperationException($"Student {s.StudentId} is already enrolled in this course.");

                        s.CourseId = courseId;
                    }

                    enrolled.AddRange(existing);
                }

                // Enroll new students
                if (newStudents != null && newStudents.Any())
                {
                    var newEmails = newStudents
                        .Select(ns => ns.Email?.Trim().ToLowerInvariant())
                        .ToList();

                    var dupInPayload = newEmails
                        .GroupBy(e => e)
                        .Where(g => g.Count() > 1)
                        .Select(g => g.Key)
                        .ToList();
                    if (dupInPayload.Any())
                        throw new InvalidOperationException($"Duplicate emails in payload: {string.Join(',', dupInPayload)}");

                    var dbConflicts = await _context.Students
                        .Where(s => !s.IsDeleted && newEmails.Contains(s.Email.ToLower()))
                        .Select(s => s.Email)
                        .ToListAsync();

                    if (dbConflicts.Any())
                        throw new InvalidOperationException($"Email(s) already exist: {string.Join(',', dbConflicts)}");

                    foreach (var ns in newStudents)
                    {
                        ns.CourseId = courseId;
                        ns.IsDeleted = false;
                        _context.Students.Add(ns);
                    }

                    enrolled.AddRange(newStudents);
                }

                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                Console.WriteLine($"EnrollStudentsAsync succeeded: {enrolled.Count} students enrolled into Course {courseId}");
                return enrolled;
            }
            catch (Exception ex)
            {
                try { await tx.RollbackAsync(); }
                catch (Exception rollbackEx) { Console.WriteLine($"Rollback failed: {rollbackEx.Message}"); }

                Console.WriteLine($"EnrollStudentsAsync failed: {ex.Message}");
                throw;
            }
        }


    }
}
