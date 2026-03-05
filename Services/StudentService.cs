using Azure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using StudentCourseManagementAPI.Data;
using StudentCourseManagementAPI.DTO;
using StudentCourseManagementAPI.Model;
using StudentCourseManagementAPI.Profiles;
using StudentCourseManagementAPI.Services.Interface;
using System.Net;
using System.Reflection;
using System.Reflection.Emit;

namespace StudentCourseManagementAPI.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _appDbContext;
        private readonly ILogger<StudentService> _logger;
        private readonly IMemoryCache _cache;

        public StudentService(AppDbContext appDbContext, ILogger<StudentService> logger, IMemoryCache cache)
        {
            _appDbContext = appDbContext;
            _logger = logger;
            _cache = cache;
        }

        public async Task<ServiceResponse<StudentDto>> CreateStudentAsync(Guid userId, CreateStudentDto payload)
        {
            var serviceResponse = new ServiceResponse<StudentDto>();

            try
            {
                var isUserExist = await _appDbContext.Users
                        .FirstOrDefaultAsync(u => u.UserId == userId);

                if (isUserExist == null)
                { 
                    serviceResponse.Message = "User not found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;

                }


                var MatricNo = payload.MatricNo.Trim();

                var isMatricExist = await _appDbContext.Student
                            .AnyAsync(x => x.MatricNo.Trim()  == MatricNo);

                if (isMatricExist)
                {
                    serviceResponse.Message = "Student with this matric number already exists.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var student = Mappers.ToEntity(payload, userId);

                await _appDbContext.Student.AddAsync(student);
                await _appDbContext.SaveChangesAsync();

                //var createdStudent = await _appDbContext.Student
                //    .Include(s => s.User)
                //    .Include(s => s.StudentCourse)
                //        .ThenInclude(sc => sc.Course)
                //    .FirstOrDefaultAsync(s => s.StudentId == student.StudentId);

                for (int i = 1; i <= 10; i++)
                    for (int j = 5; j <= 50; j += 5)
                        _cache.Remove($"Students_Page{i}_Size{j}");

                serviceResponse.Data = Mappers.ToDto(student);
                serviceResponse.Message = "Student created successfully";
                serviceResponse.StatusCode = (int)HttpStatusCode.OK;
                serviceResponse.IsSuccess = true;
                return serviceResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating student");
                serviceResponse.Message = "Internal Server Error.";
                serviceResponse.StatusCode = (int)HttpStatusCode.InternalServerError;
                serviceResponse.IsSuccess = false;
            }
            return serviceResponse;
        }

        public async Task<ServiceResponse<PaginatedResult<StudentDto>>> GetAllStudentsRecordAsync(int pageNumber = 1, int pageSize = 10)
        {
            string cacheKey = $"Students_Page{pageNumber}_Size{pageSize}";

            if (_cache.TryGetValue(cacheKey, out ServiceResponse<PaginatedResult<StudentDto>> cached))
            {
                return cached;
            }
            var serviceResponse = new ServiceResponse<PaginatedResult<StudentDto>>();

            try
            {
                var totalCount = await _appDbContext.Student.CountAsync();

                var students = await _appDbContext.Student
                      .Include(s => s.User)              
                    .Include(s => s.StudentCourse)
                        .ThenInclude(sc => sc.Course)   
                    .AsNoTracking()
                    .OrderBy(s => s.CreatedAt)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                if (students.Count == 0)
                {
                    serviceResponse.Data = null; ;
                    serviceResponse.Message = "No student record found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var studentDtos = students.Select(s => Mappers.ToDto(s)).ToList();

                var result = new PaginatedResult<StudentDto>
                {
                    Items = studentDtos,
                    PageSize = pageSize,
                    PageNumber = pageNumber,
                    TotalCount = totalCount
                };

                serviceResponse.Data = result;
                serviceResponse.Message = "Students record retrieved successfully.";
                serviceResponse.StatusCode = (int)HttpStatusCode.OK;
                serviceResponse.IsSuccess = true;

                _cache.Set(cacheKey, serviceResponse, TimeSpan.FromMinutes(5));
                return serviceResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving student records");
                serviceResponse.Data = null;
                serviceResponse.Message = "Internal Server Error.";
                serviceResponse.StatusCode = (int)HttpStatusCode.InternalServerError;
                serviceResponse.IsSuccess = false;
            }
            return serviceResponse;
        }

        public async Task<ServiceResponse<StudentDto>> GetStudentByIdAsync(Guid studentId)
        {
            var serviceResponse = new ServiceResponse<StudentDto>();

            try
            {
                var student = await _appDbContext.Student
                                    .Include(s => s.User)               
                                    .Include(s => s.StudentCourse)
                                        .ThenInclude(sc => sc.Course)  
                                    .AsNoTracking()
                                    .FirstOrDefaultAsync(x => x.StudentId == studentId);
                if (student == null)
                {
                    serviceResponse.Data = null;
                    serviceResponse.Message = "Student not found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.NotFound;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                serviceResponse.Data = Mappers.ToDto(student);
                serviceResponse.Message = "Students record retrieved successfully.";
                serviceResponse.StatusCode = (int)HttpStatusCode.OK;
                serviceResponse.IsSuccess = true;
                return serviceResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving student records");
                serviceResponse.Data = null;
                serviceResponse.Message = "Internal Server Error.";
                serviceResponse.StatusCode = (int)HttpStatusCode.InternalServerError;
                serviceResponse.IsSuccess = false;
            }
            return serviceResponse;
        }

        public async Task<ServiceResponse<StudentDto>> UpdateStudentRecordAsync(Guid studentId, UpdateStudentDto payload)
        {
            var serviceResponse = new ServiceResponse<StudentDto>();

            try
            {
                var student = await _appDbContext.Student
                                .Include(s => s.User)
                                .FirstOrDefaultAsync(x => x.StudentId == studentId);

                if (student == null)
                {
                    serviceResponse.Data = null;
                    serviceResponse.Message = "Student record not found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                Mappers.UpdateEntity(student, payload);
                student.UpdatedAt = DateTime.UtcNow;
                await _appDbContext.SaveChangesAsync();

                for (int i = 1; i <= 10; i++)
                    for (int j = 5; j <= 50; j += 5)
                        _cache.Remove($"Students_Page{i}_Size{j}");

                serviceResponse.Data = Mappers.ToDto(student);
                serviceResponse.Message = "Students record updated successfully.";
                serviceResponse.StatusCode = (int)HttpStatusCode.OK;
                serviceResponse.IsSuccess = true;
                return serviceResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating student records");
                serviceResponse.Data = null;
                serviceResponse.Message = "Internal Server Error.";
                serviceResponse.StatusCode = (int)HttpStatusCode.InternalServerError;
                serviceResponse.IsSuccess = false;
            }
            return serviceResponse;
        }

        public async Task<ServiceResponse<StudentDto>> DeleteStudentRecordAsync(Guid studentId)
        {
            var serviceResponse = new ServiceResponse<StudentDto>();

            try
            {
                var student = await _appDbContext.Student
                            .Include(s => s.User)
                            .FirstOrDefaultAsync(x => x.StudentId == studentId);

                if (student == null)
                {
                    serviceResponse.Data = null;
                    serviceResponse.Message = "Student record not found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                _appDbContext.Student.Remove(student);
                await _appDbContext.SaveChangesAsync();

                for (int i = 1; i <= 10; i++)
                    for (int j = 5; j <= 50; j += 5)
                        _cache.Remove($"Students_Page{i}_Size{j}");

                serviceResponse.Data = Mappers.ToDto(student);
                serviceResponse.Message = "Students record deleted successfully.";
                serviceResponse.StatusCode = (int)HttpStatusCode.OK;
                serviceResponse.IsSuccess = true;
                return serviceResponse;
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating student records");
                serviceResponse.Data = null;
                serviceResponse.Message = "Internal Server Error.";
                serviceResponse.StatusCode = (int)HttpStatusCode.InternalServerError;
                serviceResponse.IsSuccess = false;
            }
            return serviceResponse;
        }
    }
}
