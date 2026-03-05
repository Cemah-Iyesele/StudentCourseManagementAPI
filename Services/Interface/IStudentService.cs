using StudentCourseManagementAPI.DTO;
using StudentCourseManagementAPI.Model;

namespace StudentCourseManagementAPI.Services.Interface
{
    public interface IStudentService
    {
        Task<ServiceResponse<StudentDto>> CreateStudentAsync(Guid userId, CreateStudentDto payload);        Task<ServiceResponse<PaginatedResult<StudentDto>>> GetAllStudentsRecordAsync(int pageNumber = 1, int pageSize = 10);
        Task<ServiceResponse<StudentDto>> GetStudentByIdAsync(Guid studentId);
        Task<ServiceResponse<StudentDto>> UpdateStudentRecordAsync(Guid studentId, UpdateStudentDto payload);
        Task<ServiceResponse<StudentDto>> DeleteStudentRecordAsync(Guid studentId);
    }
}
