using AutoMapper;
using UniversityApi.Models.Domain;
using UniversityApi.Models.Dto;

namespace UniversityApi.AutoMapperProfile
{
    public class UniversityProfile : Profile
    {
        public UniversityProfile()
        {
            CreateMap<Course, CourseDto>()
     .ForMember(dest => dest.Students, opt => opt.MapFrom(src => src.Students)).ReverseMap();
            CreateMap<Course, CourseDto>().ReverseMap();
            CreateMap<CreateCourseDto, Course>().ReverseMap();
            CreateMap<UpdateCourseDto, Course>().ReverseMap();
            CreateMap<Student, StudentDto>()
           .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.Course != null ? src.Course.CourseName : null)).ReverseMap();
            CreateMap<CreateStudentDto, Student>().ReverseMap();
            CreateMap<UpdateStudentDto, Student>().ReverseMap();
        }
    }
}
