using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using UniversityApi.CustomActionFilters;
using UniversityApi.Models.Domain;
using UniversityApi.Models.Dto;
using UniversityApi.UnitofWork;
using UniversityApi.Services;


namespace UniversityApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public StudentController(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
        {
            var (students, total) = await _uow.Students.GetPagedStudentsAsync(page, pageSize, search);
            var dto = _mapper.Map<List<StudentDto>>(students);
            return Ok(new { Total = total, Data = dto });
        }
        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _uow.Students.GetStudentWithCourseAsync(id);
            if (student == null) return NotFound();
            return Ok(_mapper.Map<StudentDto>(student));
        }
       [HttpPost]
       [ValidateModel]
        public async Task<IActionResult> Create([FromBody] CreateStudentDto dto)
        {
      
            var student = _mapper.Map<Student>(dto);
            var created = await _uow.Students.CreateAsync(student);
            var result = _mapper.Map<StudentDto>(created);
            return CreatedAtAction(nameof(GetById), new { id = result.StudentId }, result);
        }
        // PUT /api/students/{id}
        [HttpPut]
        [ValidateModel]
        [Route("{id:int}")]
        public async Task<IActionResult> Update([FromRoute]int id, [FromBody] UpdateStudentDto dto)
        {
            var student = _mapper.Map<Student>(dto);
            var updated = await _uow.Students.UpdateAsync(id, student);
            if (updated == null) return NotFound();
            return Ok(_mapper.Map<StudentDto>(updated));
        }
        [HttpDelete]
        [Route("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id, [FromQuery] bool hardDelete = false)
        {
            var deleted = await _uow.Students.DeleteAsync(id, hardDelete);
            await _uow.SaveAsync();

            if (deleted == null) return NotFound();

            var msg = hardDelete ? "Student permanently deleted" : "Student soft-deleted";
            return Ok(new
            {
                Message = msg,
                Student = _mapper.Map<StudentDto>(deleted)
            });
        }

        [HttpPost]
        [Route("{courseId:int}/enroll")]
        public async Task<IActionResult> Enroll(
         [FromRoute] int courseId,
         [FromBody] EnrollStudentsDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // 1) Validate Mode
            if (string.IsNullOrWhiteSpace(dto.Mode))
            {
                return BadRequest(new { Message = "Choose enrollment type: 'Existing', 'New', or 'Both'" });
            }

            if (!Enum.TryParse<EnrollmentMode>(dto.Mode, true, out var mode))
            {
                return BadRequest(new { Message = "Invalid Mode. Choose 'Existing', 'New', or 'Both'." });
            }

            List<Student>? newStudents = null;
            List<int>? existingIds = null;

            // 2) Prepare lists based on mode
            switch (mode)
            {
                case EnrollmentMode.Existing:
                    if (dto.ExistingStudentIds == null || !dto.ExistingStudentIds.Any())
                        return BadRequest(new { Message = "No existing student IDs provided." });
                    existingIds = dto.ExistingStudentIds;
                    break;

                case EnrollmentMode.New:
                    if (dto.NewStudents == null || !dto.NewStudents.Any())
                        return BadRequest(new { Message = "No new students provided." });
                    newStudents = _mapper.Map<List<Student>>(dto.NewStudents);
                    break;

                case EnrollmentMode.Both:
                    if ((dto.ExistingStudentIds == null || !dto.ExistingStudentIds.Any()) &&
                        (dto.NewStudents == null || !dto.NewStudents.Any()))
                        return BadRequest(new { Message = "No students provided for enrollment." });

                    existingIds = dto.ExistingStudentIds;
                    newStudents = dto.NewStudents != null ? _mapper.Map<List<Student>>(dto.NewStudents) : null;
                    break;
            }

            try
            {
                // 3) Call repository/service to enroll students
                var enrolled = await _uow.Students.EnrollStudentsAsync(courseId, existingIds, newStudents);
                await _uow.SaveAsync();

                var result = _mapper.Map<List<StudentDto>>(enrolled);
                return Ok(result);
            }
            catch (KeyNotFoundException knf)
            {
                return NotFound(new { Message = knf.Message });
            }
            catch (InvalidOperationException inv)
            {
                return BadRequest(new { Message = inv.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
                return StatusCode(500, new { Message = "An error occurred while enrolling students." });
            }
        }
    }

    // Enum for enrollment mode
    public enum EnrollmentMode
    {
        Existing,
        New,
        Both
    }

}

