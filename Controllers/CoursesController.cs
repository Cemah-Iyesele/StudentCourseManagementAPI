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
    public class CoursesController : Controller
    {
        private readonly ICourseService _courseService;
        private readonly ILogger<CoursesController> _logger;

        public CoursesController(ICourseService courseService, ILogger<CoursesController> logger)
        {
            _courseService = courseService;
            _logger = logger;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("CreateCourse")]
        public async Task<IActionResult> CreateCourse([FromBody] CreateCourseDto createCourseDto)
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

                return BadRequest(new ServiceResponse<CreateCourseDto>
                {
                    Data = null,
                    Message = "Invalid input data",
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    IsSuccess = false
                });
            }

            var serviceResponse = await _courseService.CreateCourseAsync(createCourseDto);

            if (!serviceResponse.IsSuccess)
            {
                return Ok(new ServiceResponse<CourseDto>
                {
                    Data = null,
                    Message = "Course with this code already exists.", 
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    IsSuccess = false
                });
            }

            return Ok(serviceResponse);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("GetAllCourses")]
        public async Task<IActionResult> GetAllCourses([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                var serviceResponse = await _courseService.GetAllCoursesAsync(pageNumber, pageSize);
                if (!serviceResponse.IsSuccess)
                {
                    return Ok(new ServiceResponse<List<StudentDto>>
                    {
                        Data = null,
                        Message = "No course record found.",
                        StatusCode = (int)HttpStatusCode.BadRequest,
                        IsSuccess = false
                    });
                }
                return Ok(serviceResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving courses");
                return StatusCode((int)HttpStatusCode.InternalServerError,
                new ServiceResponse<List<CourseDto>>
                {
                    Data = null,
                    Message = "An error occurred while retrieving courses.",
                    StatusCode = (int)HttpStatusCode.InternalServerError,
                    IsSuccess = false
                });
            }
        }


        [Authorize(Roles = "Admin, Student")]
        [HttpGet("GetCourseById/{courseId}")]
        public async Task<IActionResult> GetCourseById(Guid courseId)
        {
            try
            {
                var serviceResponse = await _courseService.GetCourseByIdAsync(courseId);
                if (!serviceResponse.IsSuccess)
                {
                    return Ok(new ServiceResponse<CourseDto>
                    {
                        Data = null,
                        Message = "Course not found.",
                        StatusCode = (int)HttpStatusCode.BadRequest,
                        IsSuccess = false
                    });
                }
                return Ok(serviceResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving course by ID");
                return StatusCode((int)HttpStatusCode.InternalServerError,
                new ServiceResponse<CourseDto>
                {
                    Data = null,
                    Message = "An error occurred while retrieving the course.",
                    StatusCode = (int)HttpStatusCode.InternalServerError,
                    IsSuccess = false
                });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("UpdateCourse/{courseId}")]
        public async Task<IActionResult> UpdateCourse(Guid courseId, [FromBody] UpdateCourseDto updateCourseDto)
        {
            if (!ModelState.IsValid)
            {
                return Ok(new ServiceResponse<CourseDto>
                {
                    Data = null,
                    Message = "Invalid Data",
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    IsSuccess = false
                });
            }
            try
            {
                var serviceResponse = await _courseService.UpdateCourseAsync(courseId, updateCourseDto);
                if (!serviceResponse.IsSuccess)
                {
                    return Ok(new ServiceResponse<CourseDto>
                    {
                        Data = null,
                        Message = "Course not found.",
                        StatusCode = (int)HttpStatusCode.BadRequest,
                        IsSuccess = false
                    });
                }
                return Ok(serviceResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating course");
                return StatusCode((int)HttpStatusCode.InternalServerError,
                new ServiceResponse<CourseDto>
                {
                    Data = null,
                    Message = "An error occurred while updating the course.",
                    StatusCode = (int)HttpStatusCode.InternalServerError,
                    IsSuccess = false
                });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("DeleteCourse/{courseId}")]
        public async Task<IActionResult> DeleteCourse(Guid courseId)
        {
            try
            {
                var serviceResponse = await _courseService.DeleteCourseAsync(courseId);
                if (!serviceResponse.IsSuccess)
                {
                    return Ok(new ServiceResponse<CourseDto>
                    {
                        Data = null,
                        Message = "Course not found.",
                        StatusCode = (int)HttpStatusCode.BadRequest,
                        IsSuccess = false
                    });
                }
                return Ok(serviceResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting course");
                return StatusCode((int)HttpStatusCode.InternalServerError,
                new ServiceResponse<CourseDto>
                {
                    Data = null,
                    Message = "An error occurred while deleting the course.",
                    StatusCode = (int)HttpStatusCode.InternalServerError,
                    IsSuccess = false
                });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("AssignCourse")]
        public async Task<IActionResult> AssignCourse([FromBody] AssignCourseDto assignCourseDto)
        {
            if (!ModelState.IsValid)
            {
                return Ok(new ServiceResponse<StudentCourseDto>
                {
                    Data = null,
                    Message = "Invalid Data",
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    IsSuccess = false
                });
            }

            try
            {
                var serviceResponse = await _courseService.AssignCourseAsync(assignCourseDto);

                if (!serviceResponse.IsSuccess)
                {
                    return Ok(new ServiceResponse<StudentCourseDto>
                    {
                        Data = null,
                        Message = "Student or Course not found.",
                        StatusCode = (int)HttpStatusCode.BadRequest,
                        IsSuccess = false
                    });
                }

                return Ok(serviceResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning course");
                return StatusCode((int)HttpStatusCode.InternalServerError,
                new ServiceResponse<StudentCourseDto>
                {
                    Data = null,
                    Message = "An error occurred while assigning the course.",
                    StatusCode = (int)HttpStatusCode.InternalServerError,
                    IsSuccess = false
                });
            }
        }

        [Authorize(Roles = "Admin, Student")]
        [HttpGet("ViewStudentCourses/{studentId}")]
        public async Task<IActionResult> ViewStudentCourses(Guid studentId)
        {
            try
            {
                var serviceResponse = await _courseService.ViewStudentCoursesAsync(studentId);

                if (!serviceResponse.IsSuccess)
                {
                    return Ok(new ServiceResponse<List<StudentCourseDto>>
                    {
                        Data = null,
                        Message = "Student or courses not found",
                        StatusCode = (int)HttpStatusCode.BadRequest,
                        IsSuccess = false
                    });
                }

                return Ok(serviceResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving student courses");
                return StatusCode((int)HttpStatusCode.InternalServerError,
                new ServiceResponse<List<StudentCourseDto>>
                {
                    Data = null,
                    Message = "An error occurred while retrieving the student courses.",
                    StatusCode = (int)HttpStatusCode.InternalServerError,
                    IsSuccess = false
                });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("RemoveCourseFromStudent/{studentId}/{courseId}")]
        public async Task<IActionResult> RemoveCourseFromStudent(Guid studentId, Guid courseId)
        {
            try
            {
                var serviceResponse = await _courseService.RemoveCourseFromStudentAsync(studentId, courseId);

                if (!serviceResponse.IsSuccess)
                {
                    return Ok(new ServiceResponse<StudentCourseDto>
                    {
                        Data = null,
                        Message = "Student or Course enrollment not found.",
                        StatusCode = (int)HttpStatusCode.BadRequest,
                        IsSuccess = false
                    });
                }

                return Ok(serviceResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing course from student");
                return StatusCode((int)HttpStatusCode.InternalServerError,
                new ServiceResponse<StudentCourseDto>
                {
                    Data = null,
                    Message = "An error occurred while removing the course from student.",
                    StatusCode = (int)HttpStatusCode.InternalServerError,
                    IsSuccess = false
                });
            }
        }
    }
}
