using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using StudentCourseManagementAPI.Data;
using StudentCourseManagementAPI.DTO;
using StudentCourseManagementAPI.Model;
using StudentCourseManagementAPI.Services.Interface;
using StudentCourseManagementAPI.Profiles;
using System.Net;

namespace StudentCourseManagementAPI.Services
{
    public class CourseService : ICourseService
    {
        private readonly AppDbContext _appDbContext;

        private readonly ILogger<CourseService> _logger;
        private readonly IMemoryCache _cache;

        public CourseService(AppDbContext appDbContext, ILogger<CourseService> logger, IMemoryCache cache)

        {
            _appDbContext = appDbContext;
            _logger = logger;
            _cache = cache;
        }

        public async Task<ServiceResponse<CourseDto>> CreateCourseAsync(CreateCourseDto payload, Guid createdByUserId)
        {
            var serviceResponse = new ServiceResponse<CourseDto>();

            try
            {
                 var isCourseExists = await _appDbContext.Course
                                .FirstOrDefaultAsync(c => c.CourseCode == payload.CourseCode);

                if (isCourseExists != null)
                {
                    serviceResponse.Message = "Course with this code already exists.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var course = CourseMapper.ToEntity(payload, createdByUserId);

                await _appDbContext.Course.AddAsync(course);
                await _appDbContext.SaveChangesAsync();

                serviceResponse.Data = CourseMapper.ToDto(course);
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
                    .Include(c => c.CreatedBy)
                    .AsNoTracking()
                    .OrderBy(c => c.CourseTitle)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                if (courses.Count == 0)
                {
                    serviceResponse.Message = "No courses found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var result = new PaginatedResult<CourseDto>
                {
                    Items = courses.Select(c => CourseMapper.ToDto(c)).ToList(),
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
                var course = await _appDbContext.Course
                    .Include(c => c.CreatedBy)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.CourseId == courseId);

                if (course == null)
                {
                    serviceResponse.Data = null;
                    serviceResponse.Message = "Course not found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var courseDto = CourseMapper.ToDto(course);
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
                var course = await _appDbContext.Course
                                .FirstOrDefaultAsync(c => c.CourseId == courseId);

                if (course == null)
                {
                    serviceResponse.Data = null;
                    serviceResponse.Message = "Course record not found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                CourseMapper.UpdateEntity(course, payload);
                await _appDbContext.SaveChangesAsync();

                serviceResponse.Data = CourseMapper.ToDto(course);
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
               
                var course = await _appDbContext.Course
                                .FirstOrDefaultAsync(c => c.CourseId == courseId);

                if (course == null)
                {
                    serviceResponse.Message = "Course not found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                course.IsDeleted = true;
                course.UpdatedAt = DateTime.UtcNow;
                await _appDbContext.SaveChangesAsync();

                serviceResponse.Message = "Course deleted successfully";
                serviceResponse.StatusCode = (int)HttpStatusCode.OK;
                serviceResponse.IsSuccess = true;
                return serviceResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting course.");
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
                var isStudentExist =  await _appDbContext.Student
                            .FirstOrDefaultAsync(s => s.StudentId == payload.StudentId);

                if (isStudentExist == null)
                {
                    serviceResponse.Message = "Student not found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var isCourseExist = await _appDbContext.Course
                            .FirstOrDefaultAsync(c => c.CourseId == payload.CourseId);

                if (isCourseExist == null)
                {
                    serviceResponse.Message = "Course not found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var alreadyEnrolled = await _appDbContext.StudentCourse
                            .AnyAsync(sc => sc.StudentId == payload.StudentId && sc.CourseId == payload.CourseId);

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
                    AssignedAt = DateTime.UtcNow
                };

                await _appDbContext.StudentCourse.AddAsync(enrollment);
                await _appDbContext.SaveChangesAsync();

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

                var isStudentExist = _appDbContext.Student
                            .FirstOrDefault(s => s.StudentId == studentId);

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

                serviceResponse.Data = enrollments
                    .Select(sc => StudentCourseMapper.ToDto(sc))  
                    .ToList();

                serviceResponse.Message = "Courses retrieved successfully.";
                serviceResponse.StatusCode = (int)HttpStatusCode.OK;
                serviceResponse.IsSuccess = true;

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
                var isStudentExist = await _appDbContext.Student.FirstOrDefaultAsync(s => s.StudentId == studentId);

                if (isStudentExist == null)
                {
                    serviceResponse.Message = "Student not found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var isCourseExist = await _appDbContext.Course
                                        .FirstOrDefaultAsync(c => c.CourseId == courseId);

                if (isCourseExist == null)
                {
                    serviceResponse.Message = "Course not found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var enrollment = await _appDbContext.StudentCourse
                                    .FirstOrDefaultAsync(sc => sc.StudentId == studentId && sc.CourseId == courseId);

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
