using StudentCourseManagementAPI.DTO;
using StudentCourseManagementAPI.Model;

namespace StudentCourseManagementAPI.Services.Interface
{
    public interface ICourseService
    {
        Task<ServiceResponse<CourseDto>> CreateCourseAsync(CreateCourseDto payload, Guid createdByUserId);
        Task<ServiceResponse<CourseDto>> GetCourseByIdAsync(Guid courseId);
        Task<ServiceResponse<PaginatedResult<CourseDto>>> GetAllCoursesAsync(int pageNumber = 1, int pageSize = 10);
        Task<ServiceResponse<CourseDto>> UpdateCourseAsync(Guid courseId, UpdateCourseDto payload);
        Task<ServiceResponse<CourseDto>> DeleteCourseAsync(Guid courseId);
        Task<ServiceResponse<StudentCourseDto>> AssignCourseAsync(AssignCourseDto payload);
        Task<ServiceResponse<List<StudentCourseDto>>> ViewStudentCoursesAsync(Guid studentId);
        Task<ServiceResponse<StudentCourseDto>> RemoveCourseFromStudentAsync(Guid studentId, Guid courseId);
    }
}
