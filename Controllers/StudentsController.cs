using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentCourseManagementAPI.DTO;
using StudentCourseManagementAPI.Model;
using StudentCourseManagementAPI.Services.Interface;
using System.Net;

namespace StudentCourseManagementAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class StudentsController : Controller
    {
        private readonly IStudentService _studentService;
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(IStudentService studentService, ILogger<StudentsController> logger)
        {
            _studentService = studentService;
            _logger = logger;
        }

        [Authorize(Roles = "SuperAdmin, Admin")]
        [HttpPost("CreateStudent")]
        public async Task<IActionResult> CreateStudent([FromBody] CreateStudentDto createstudentDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => new
                    {
                        Field = x.Key,
                        Errors = x.Value.Errors.Select(e => e.ErrorMessage)
                    });

                return BadRequest(new ServiceResponse<CreateStudentDto>
                {
                    Data = null,
                    Message = "Invalid input data",
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    IsSuccess = false
                });
            }

            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
            {
                return Unauthorized(new ServiceResponse<CreateStudentDto>
                {
                    Data = null,
                    Message = "Invalid or missing user ID",
                    StatusCode = (int)HttpStatusCode.Unauthorized,
                    IsSuccess = false
                });
            }


            var serviceResponse = await _studentService.CreateStudentAsync(userId, createstudentDto);

            if (!serviceResponse.IsSuccess)
            {
                return Ok(new ServiceResponse<StudentDto>
                {
                    Data = null,
                    Message = "Student with matric number already exist.",
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    IsSuccess = false
                });
            }

            return Ok(serviceResponse);
        }

        [Authorize(Roles = "SuperAdmin, Admin")]
        [HttpGet("GetStudentsRecord")]
        public async Task<IActionResult> GetStudentsRecord([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                var serviceResponse = await _studentService.GetAllStudentsRecordAsync(pageNumber, pageSize);

                if (!serviceResponse.IsSuccess)
                {
                    return Ok(new ServiceResponse<List<StudentDto>>
                    {
                        Data = null,
                        Message = "No students record found.",
                        StatusCode = (int)HttpStatusCode.BadRequest,
                        IsSuccess = false
                    });
                }
                return Ok(serviceResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving students record");
                return StatusCode((int)HttpStatusCode.InternalServerError,
                new ServiceResponse<List<StudentDto>>
                {
                    Data = null,
                    Message =  "An error occurred while retrieving the students record.",
                    StatusCode = (int)HttpStatusCode.InternalServerError,
                    IsSuccess = false
                });
            }
        }

        [Authorize(Roles = "SuperAdmin, Admin, Student")]
        [HttpGet("GetStudentById/{studentId}")]
        public async Task<IActionResult> GetStudentById(Guid studentId)
        {
            try
            {
                var serviceResponse = await _studentService.GetStudentByIdAsync(studentId);

                if (!serviceResponse.IsSuccess)
                {
                    return Ok(new ServiceResponse<StudentDto>
                    {
                        Data = null,
                        Message = "Student record not found.",
                        StatusCode = (int)HttpStatusCode.BadRequest,
                        IsSuccess = false
                    });
                }
                return Ok(serviceResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving student record by ID");
                return StatusCode((int)HttpStatusCode.InternalServerError,
                new ServiceResponse<StudentDto>
                {
                    Data = null,
                    Message = "An error occurred while retrieving the student record.",
                    StatusCode = (int)HttpStatusCode.InternalServerError,
                    IsSuccess = false
                });
            }
        }

        [Authorize(Roles = "SuperAdmin, Admin")]
        [HttpPut("UpdateStudentRecord/{studentId}")]
        public async Task<IActionResult> UpdateStudentRecord(Guid studentId, [FromBody] UpdateStudentDto updateStudentDto)
        {
            if (!ModelState.IsValid)
            {
                return Ok(new ServiceResponse<StudentDto>
                {
                    Data = null,
                    Message = "Invalid Data",
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    IsSuccess = false
                });
            }
            try
            {
                var serviceResponse = await _studentService.UpdateStudentRecordAsync(studentId, updateStudentDto);
                if (!serviceResponse.IsSuccess)
                {
                    return Ok(new ServiceResponse<StudentDto>
                    {
                        Data = null,
                        Message = "Student record not found.",
                        StatusCode = (int)HttpStatusCode.BadRequest,
                        IsSuccess = false
                    });
                }
                return Ok(serviceResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating student record");
                return StatusCode((int)HttpStatusCode.InternalServerError,
                new ServiceResponse<StudentDto>
                {
                    Data = null,
                    Message = "An error occurred while updating the student record.",
                    StatusCode = (int)HttpStatusCode.InternalServerError,
                    IsSuccess = false
                });
            }
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpDelete("DeleteStudentRecord/{studentId}")]
        public async Task<IActionResult> DeleteStudentRecord(Guid studentId)
        {
            try
            {
                var serviceResponse = await _studentService.DeleteStudentRecordAsync(studentId);
                if (!serviceResponse.IsSuccess)
                {
                    return Ok(new ServiceResponse<StudentDto>
                    {
                        Data = null,
                        Message = "Student record not found.",
                        StatusCode = (int)HttpStatusCode.BadRequest,
                        IsSuccess = false
                    });
                }
                return Ok(serviceResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting student record");
                return StatusCode((int)HttpStatusCode.InternalServerError,
                new ServiceResponse<StudentDto>
                {
                    Data = null,
                    Message = "An error occurred while deleting the student record.",
                    StatusCode = (int)HttpStatusCode.InternalServerError,
                    IsSuccess = false
                });
            }
        }
    }
}
