using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using StudentCourseManagementAPI.Data;
using StudentCourseManagementAPI.DTO;
using StudentCourseManagementAPI.Model;
using StudentCourseManagementAPI.Services.Interface;
using System.Net;
using System.Reflection;
using System.Reflection.Emit;

namespace StudentCourseManagementAPI.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _appDbContext;
        private readonly IMapper _mapper;
        private readonly ILogger<StudentService> _logger;
        private readonly IMemoryCache _cache;

        public StudentService(AppDbContext appDbContext, IMapper mapper, ILogger<StudentService> logger, IMemoryCache cache)
        {
            _appDbContext = appDbContext;
            _mapper = mapper;
            _logger = logger;
            _cache = cache;
        }

        public async Task<ServiceResponse<StudentDto>> CreateStudentAsync(CreateStudentDto payload)
        {
            var serviceResponse = new ServiceResponse<StudentDto>();

            try
            {
                if (string.IsNullOrWhiteSpace(payload.FirstName) ||
                    string.IsNullOrWhiteSpace(payload.LastName) ||
                    string.IsNullOrWhiteSpace(payload.MatricNo))
                {
                    serviceResponse.Message = "FirstName, LastName, and MatricNo are required.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var isStudentExist = await _appDbContext.Student.FirstOrDefaultAsync(x => x.MatricNo == payload.MatricNo);

                if (isStudentExist != null)
                {
                    serviceResponse.Message = "Student with this matric number already exists.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var student = _mapper.Map<Students>(payload);
                student.StudentId = Guid.NewGuid();
                student.CreatedAt = DateTime.UtcNow;
                student.UpdatedAt = DateTime.UtcNow;

                await _appDbContext.Student.AddAsync(student);
                await _appDbContext.SaveChangesAsync();

                var studentDto = _mapper.Map<StudentDto>(student);

                serviceResponse.Data = studentDto;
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
                    .AsNoTracking()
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

                var studentDtos = _mapper.Map<List<StudentDto>>(students);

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
                return serviceResponse;

                _cache.Set(cacheKey, serviceResponse, TimeSpan.FromMinutes(5));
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
                var student = await _appDbContext.Student.AsNoTracking().FirstOrDefaultAsync(x => x.StudentId == studentId);

                if (student == null)
                {
                    serviceResponse.Data = null;
                    serviceResponse.Message = "Student not found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.NotFound;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var studentDto = _mapper.Map<StudentDto>(student);

                serviceResponse.Data = studentDto;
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
                var student = await _appDbContext.Student.FindAsync(studentId);

                if (student == null)
                {
                    serviceResponse.Data = null;
                    serviceResponse.Message = "Student record not found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                _mapper.Map(payload, student);
                student.UpdatedAt = DateTime.UtcNow;
                await _appDbContext.SaveChangesAsync();

                var studentDto = _mapper.Map<StudentDto>(student);

                serviceResponse.Data = studentDto;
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
                var student = await _appDbContext.Student.FirstOrDefaultAsync(x => x.StudentId == studentId);

                if (student == null)
                {
                    serviceResponse.Data = null;
                    serviceResponse.Message = "Student record not found.";
                    serviceResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                    serviceResponse.IsSuccess = false;
                    return serviceResponse;
                }

                var studentDto = _mapper.Map<StudentDto>(student);

                _appDbContext.Student.Remove(student);
                await _appDbContext.SaveChangesAsync();

                serviceResponse.Data = studentDto;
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
