using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UniversityApi.CustomActionFilters;
using UniversityApi.Models.Domain;
using UniversityApi.Models.Dto;
using UniversityApi.UnitofWork;

namespace UniversityApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CourseController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        
        [HttpGet]

        [EndpointSummary("Getting all values")]
      
        public async Task<IActionResult> GetAll(int page = 1, int pageSize = 10, [FromQuery] string? search = null)
        {
            var (courses, total) = await _unitOfWork.Courses.GetPagedCoursesAsync(page, pageSize, search);
            var result = _mapper.Map<List<CourseDto>>(courses);
            return Ok(new { Total = total, Data = result });
        }
        //GetByid

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id) {
            var course = await _unitOfWork.Courses.GetCourseWithStudentsAsync(id);

            if (course == null)
                return NotFound(new { Message = $"Course with Id {id} not found" });

            var result = _mapper.Map<CourseDto>(course);
            return Ok(result);
        }
        [HttpPost]
        [ValidateModel]
        public async Task<IActionResult> Create([FromBody] CreateCourseDto dto)
        {

            var course = _mapper.Map<Course>(dto);
            var created = await _unitOfWork.Courses.CreateCourseAsync(course);
            var result = _mapper.Map<CourseDto>(created);

            return CreatedAtAction(nameof(GetById), new { id = result.CourseId }, result);
        }
        [HttpPut]
        [Route("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateCourseDto dto)
        {
            var updatedCourse = _mapper.Map<Course>(dto);
            var result = await _unitOfWork.Courses.UpdateCourseAsync(id, updatedCourse);

            if (result == null)
                return NotFound($"Course with Id {id} not found");

            var mapped = _mapper.Map<CourseDto>(result);
            return Ok(mapped);
        }
        [HttpDelete]
        [Route("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var course = await _unitOfWork.Courses.DeleteCourseAsync(id);

            if (course == null)
                return NotFound($"Course with Id {id} not found");

            var result = _mapper.Map<CourseDto>(course);
            return Ok(result); 
        }
    }
}
