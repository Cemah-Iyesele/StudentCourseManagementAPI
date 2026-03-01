using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using StudentCourseManagementAPI.Data;
using StudentCourseManagementAPI.DTO;
using StudentCourseManagementAPI.Model;
using StudentCourseManagementAPI.Services.Interface;
using System.Net;

namespace StudentCourseManagementAPI.Services
{
    public class CourseService : ICourseService
    {
        private readonly AppDbContext _appDbContext;
        private readonly IMapper _mapper;
        private readonly ILogger<CourseService> _logger;
        private readonly IMemoryCache _cache;

        public CourseService(AppDbContext appDbContext, IMapper mapper, ILogger<CourseService> logger, IMemoryCache cache)

        {
            _appDbContext = appDbContext;
            _mapper = mapper;
            _logger = logger;
            _cache = cache;
        }

        public async Task<ServiceResponse<CourseDto>> CreateCourseAsync(CreateCourseDto payload)
        {
            var serviceResponse = new ServiceResponse<CourseDto>();

            try
            {
                if (string.IsNullOrWhiteSpace(payload.CourseCode) ||
                    string.IsNullOrWhiteSpace(payload.CourseTitle))
                {
                    serviceResponse.Message = "CourseCode and CourseTitle are required.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }
                var isCourseExists = await _appDbContext.Course.FirstOrDefaultAsync(c => c.CourseCode == payload.CourseCode);

                if (isCourseExists != null)
                {
                    serviceResponse.Message = "Course with this code already exists.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var course = _mapper.Map<Courses>(payload);
                course.CourseId = Guid.NewGuid();
                course.CreatedAt = DateTime.UtcNow;
                course.UpdatedAt = DateTime.UtcNow;

                await _appDbContext.Course.AddAsync(course);
                await _appDbContext.SaveChangesAsync();

                var courseDto = _mapper.Map<CourseDto>(course);

                serviceResponse.Data = courseDto;
                serviceResponse.Message = "Course created successfully";
                serviceResponse.StatusCode = (int)HttpStatusCode.OK;
                serviceResponse.IsSuccess = true;
                return serviceResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating Course");
                serviceResponse.Message = "Internal Server Error.";
                serviceResponse.StatusCode = (int)HttpStatusCode.InternalServerError;
                serviceResponse.IsSuccess = false;
            }
            return serviceResponse;
        }

        public async Task<ServiceResponse<PaginatedResult<CourseDto>>> GetAllCoursesAsync(int pageNumber = 1, int pageSize = 10)
        {
            string cacheKey = $"Courses_Page{pageNumber}_Size{pageSize}";

            if (_cache.TryGetValue(cacheKey, out ServiceResponse<PaginatedResult<CourseDto>> cached))
            {
                return cached;
            }
            var serviceResponse = new ServiceResponse<PaginatedResult<CourseDto>>();


            try
            {
                var totalCount = await _appDbContext.Course.CountAsync();

                var courses = await _appDbContext.Course
                    .AsNoTracking()
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                if (courses.Count == 0)
                {
                    serviceResponse.Data = null;
                    serviceResponse.Message = "No courses found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }


                var courseDtos = _mapper.Map<List<CourseDto>>(courses);

                var result = new PaginatedResult<CourseDto>
                {
                    Items = courseDtos,
                    PageSize = pageSize,
                    PageNumber = pageNumber,
                    TotalCount = totalCount
                };

                serviceResponse.Data = result;
                serviceResponse.Message = "Courses retrieved successfully";
                serviceResponse.StatusCode = (int)HttpStatusCode.OK;
                serviceResponse.IsSuccess = true;

                _cache.Set(cacheKey, serviceResponse, TimeSpan.FromMinutes(5));
                return serviceResponse;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving courses.");
                serviceResponse.Message = "Internal Server Error.";
                serviceResponse.StatusCode = (int)HttpStatusCode.InternalServerError;
                serviceResponse.IsSuccess = false;
            }
            return serviceResponse;
        }

        public async Task<ServiceResponse<CourseDto>> GetCourseByIdAsync(Guid courseId)
        {
            var serviceResponse = new ServiceResponse<CourseDto>();
            try
            {
                var course = await _appDbContext.Course.AsNoTracking().FirstOrDefaultAsync(c => c.CourseId == courseId);
                if (course == null)
                {
                    serviceResponse.Data = null;
                    serviceResponse.Message = "Course not found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }
                var courseDto = _mapper.Map<CourseDto>(course);
                serviceResponse.Data = courseDto;
                serviceResponse.Message = "Course retrieved successfully";
                serviceResponse.StatusCode = (int)HttpStatusCode.OK;
                serviceResponse.IsSuccess = true;
                return serviceResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving course by ID.");
                serviceResponse.Message = "Internal Server Error.";
                serviceResponse.StatusCode = (int)HttpStatusCode.InternalServerError;
                serviceResponse.IsSuccess = false;
            }
            return serviceResponse;
        }

        public async Task<ServiceResponse<CourseDto>> UpdateCourseAsync(Guid courseId, UpdateCourseDto payload)
        {
            var serviceResponse = new ServiceResponse<CourseDto>();

            try
            {
                var course = await _appDbContext.Course.FirstOrDefaultAsync(c => c.CourseId == courseId);

                if (course == null)
                {
                    serviceResponse.Data = null;
                    serviceResponse.Message = "Course record not found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                _mapper.Map(payload, course);
                course.UpdatedAt = DateTime.UtcNow;

                await _appDbContext.SaveChangesAsync();

                var courseDto = _mapper.Map<CourseDto>(course);

                serviceResponse.Data = courseDto;
                serviceResponse.Message = "Course record updated successfully.";
                serviceResponse.StatusCode = (int)HttpStatusCode.OK;
                serviceResponse.IsSuccess = true;

                return serviceResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating course record");
                serviceResponse.Data = null;
                serviceResponse.Message = "Internal Server Error.";
                serviceResponse.StatusCode = (int)HttpStatusCode.InternalServerError;
                serviceResponse.IsSuccess = false;
            }
            return serviceResponse;
        }

        public async Task<ServiceResponse<CourseDto>> DeleteCourseAsync(Guid courseId)
        {
            var serviceResponse = new ServiceResponse<CourseDto>();
            try
            {
               
                var course = await _appDbContext.Course.FirstOrDefaultAsync(c => c.CourseId == courseId);
                if (course == null)
                {
                    serviceResponse.Data = null;
                    serviceResponse.Message = "Course not found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var courseDto = _mapper.Map<CourseDto>(course);

                _appDbContext.Course.Remove(course);
                await _appDbContext.SaveChangesAsync();

                serviceResponse.Data = courseDto;
                serviceResponse.Message = "Course deleted successfully";
                serviceResponse.StatusCode = (int)HttpStatusCode.OK;
                serviceResponse.IsSuccess = true;
                return serviceResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting course.");
                serviceResponse.Data = null;
                serviceResponse.Message = "Internal Server Error.";
                serviceResponse.StatusCode = (int)HttpStatusCode.InternalServerError;
                serviceResponse.IsSuccess = false;
            }
            return serviceResponse;
        }

        public async Task<ServiceResponse<StudentCourseDto>> AssignCourseAsync(AssignCourseDto payload)
        {
            var serviceResponse = new ServiceResponse<StudentCourseDto>();

            try
            {
                if (payload.StudentId == Guid.Empty || 
                    payload.CourseId == Guid.Empty)
                {
                    serviceResponse.Message = "StudentId and CourseId are required.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var isStudentExist = _appDbContext.Student.FirstOrDefaultAsync(s => s.StudentId == payload.StudentId);

                if (isStudentExist == null)
                {
                    serviceResponse.Message = "Student not found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var isCourseExist = _appDbContext.Course.FirstOrDefaultAsync(c => c.CourseId == payload.CourseId);

                if (isCourseExist == null)
                {
                    serviceResponse.Message = "Course not found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var alreadyEnrolled = await _appDbContext.StudentCourse.AnyAsync(sc => sc.StudentId == payload.StudentId && sc.CourseId == payload.CourseId);

                if (alreadyEnrolled)
                {
                    serviceResponse.Message = "Course is already assigned to this student.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var enrollment = new StudentCourses
                {
                    StudentId = payload.StudentId,
                    CourseId = payload.CourseId,
                    EnrolledAt = DateTime.UtcNow
                };

                await _appDbContext.StudentCourse.AddAsync(enrollment);
                await _appDbContext.SaveChangesAsync();

                var enrollmentDto = _mapper.Map<StudentCourseDto>(enrollment);

                serviceResponse.Data = enrollmentDto;
                serviceResponse.Message = "Course assigned to student successfully";
                serviceResponse.StatusCode = (int)HttpStatusCode.OK;
                serviceResponse.IsSuccess = true;
                return serviceResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning course to student.");
                serviceResponse.Message = "Internal Server Error.";
                serviceResponse.StatusCode = (int)HttpStatusCode.InternalServerError;
                serviceResponse.IsSuccess = false;
            }
            return serviceResponse;
        }

        public async Task<ServiceResponse<List<StudentCourseDto>>> ViewStudentCoursesAsync(Guid studentId)
        {
            var serviceResponse = new ServiceResponse<List<StudentCourseDto>>();
            try
            {

                var isStudentExist = _appDbContext.Student.FirstOrDefault(s => s.StudentId == studentId);

                if (isStudentExist == null)
                {
                    serviceResponse.Message = "Student not found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }
                var enrollments = await _appDbContext.StudentCourse
                    .Where(sc => sc.StudentId == studentId)
                    .Include(sc => sc.Course)           
                    .AsNoTracking()                     
                    .ToListAsync();

                if (!enrollments.Any())
                {
                    serviceResponse.Data = null;
                    serviceResponse.Message = "No courses found for this student.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var courseDtos = _mapper.Map<List<StudentCourseDto>>(enrollments);

                serviceResponse.Data = courseDtos;
                serviceResponse.Message = "Courses retrieved successfully";
                serviceResponse.StatusCode = (int)HttpStatusCode.OK;
                serviceResponse.IsSuccess = true;
                return serviceResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving courses for student.");
                serviceResponse.Message = "Internal Server Error.";
                serviceResponse.StatusCode = (int)HttpStatusCode.InternalServerError;
                serviceResponse.IsSuccess = false;
            }
            return serviceResponse;
        }

        public async Task <ServiceResponse<StudentCourseDto>> RemoveCourseFromStudentAsync(Guid studentId, Guid courseId)
        {
            var serviceResponse = new ServiceResponse<StudentCourseDto>();

            try
            {
                if (studentId == Guid.Empty || 
                    courseId == Guid.Empty)
                {
                    serviceResponse.Message = "StudentId and CourseId are required.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var isStudentExist = _appDbContext.Student.FirstOrDefaultAsync(s => s.StudentId == studentId);

                if (isStudentExist == null)
                {
                    serviceResponse.Message = "Student not found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var isCourseExist = _appDbContext.Course.FirstOrDefaultAsync(c => c.CourseId == courseId);

                if (isCourseExist == null)
                {
                    serviceResponse.Message = "Course not found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var enrollment = await _appDbContext.StudentCourse
                    .FirstOrDefaultAsync(sc =>
                        sc.StudentId == studentId &&
                        sc.CourseId == courseId);

                if (enrollment == null)
                {
                    serviceResponse.Message = "Course enrollment not found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                _appDbContext.StudentCourse.Remove(enrollment);
                await _appDbContext.SaveChangesAsync();

                serviceResponse.Message = "Course removed from student successfully";
                serviceResponse.StatusCode = (int)HttpStatusCode.OK;
                serviceResponse.IsSuccess = true;
                return serviceResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing coursd from student.");
                serviceResponse.Message = "Internal Server Error.";
                serviceResponse.StatusCode = (int)HttpStatusCode.InternalServerError;
                serviceResponse.IsSuccess = false;
            }
            return serviceResponse;
        }
    }
}
