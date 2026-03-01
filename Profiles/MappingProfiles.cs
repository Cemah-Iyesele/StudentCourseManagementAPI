using AutoMapper;
using StudentCourseManagementAPI.DTO;
using StudentCourseManagementAPI.Model;

namespace StudentCourseManagementAPI.Profiles

{
    public class MappingProfiles : Profile
    {

        public MappingProfiles()
        {
            CreateMap<CreateStudentDto, Students>();
            CreateMap<UpdateStudentDto, Students>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<Students, StudentDto>();

            CreateMap<CreateCourseDto, Courses>();

         
            CreateMap<UpdateCourseDto, Courses>()
                .ForMember(dest => dest.CourseId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedByUserId, opt => opt.Ignore())
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<Courses, CourseDto>();

            CreateMap<StudentCourses, StudentCourseDto>()
                .ForMember(dest => dest.CourseId, opt => opt.MapFrom(src => src.CourseId))
                .ForMember(dest => dest.CourseCode, opt => opt.MapFrom(src => src.Course.CourseCode))
                .ForMember(dest => dest.CourseTitle, opt => opt.MapFrom(src => src.Course.CourseTitle))
                .ForMember(dest => dest.CreditUnit, opt => opt.MapFrom(src => src.Course.CreditUnit))
                .ForMember(dest => dest.Level, opt => opt.MapFrom(src => src.Course.Level.ToString()))
                .ForMember(dest => dest.Semester, opt => opt.MapFrom(src => src.Course.Semester));
        }
    }
}
