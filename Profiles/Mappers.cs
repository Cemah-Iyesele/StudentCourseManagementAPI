using StudentCourseManagementAPI.DTO;
using StudentCourseManagementAPI.DTO.AuthDto;
using StudentCourseManagementAPI.Model;

namespace StudentCourseManagementAPI.Profiles
{
    public static class Mappers
    {
        public static StudentDto ToDto(Students student) => new()
        {
            StudentId = student.StudentId,
            UserId = student.UserId,
            MatricNo = student.MatricNo,
            Faculty = student.Faculty,
            Department = student.Department,
            Level = student.Level,
            CreatedAt = student.CreatedAt,
            UpdatedAt = student.UpdatedAt,
            //Email = student.User?.Email,       
            //PhoneNo = student.User?.PhoneNo,
            Gender = student.Gender,
            DateOfBirth = student.DateOfBirth,
            EnrolledCourses = student.StudentCourse?
                .Where(sc => sc.Course != null && !sc.Course.IsDeleted)
                .Select(sc => new StudentCourseDto
                {
                    CourseId = sc.CourseId,
                    CourseCode = sc.Course.CourseCode,
                    CourseTitle = sc.Course.CourseTitle,
                    CreditUnit = sc.Course.CreditUnit,
                    Level = sc.Course.Level,
                    Semester = sc.Course.Semester,
                    EnrolledAt = sc.AssignedAt
                })
                .ToList() ?? new List<StudentCourseDto>()
        };

        public static Students ToEntity(CreateStudentDto dto, Guid userId)
        {
            return new Students
            {
                StudentId = Guid.NewGuid(),
                UserId = userId,
                MatricNo = dto.MatricNo,
                Faculty = dto.Faculty,
                Department = dto.Department,
                Level = dto.Level,
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }

        public static void UpdateEntity(Students student, UpdateStudentDto dto)
        {
            if (dto == null) return;

            if (dto.MatricNo != null) student.MatricNo = dto.MatricNo;
            if (dto.Faculty != null) student.Faculty = dto.Faculty;
            if (dto.Department != null) student.Department = dto.Department;
            if (dto.Level >= 100) student.Level = dto.Level;
            student.Gender = dto.Gender;
            student.DateOfBirth = dto.DateOfBirth;
            student.UpdatedAt = DateTime.UtcNow;
        }
    }

    public static class CourseMapper
    {
        public static CourseDto ToDto(Courses course) => new()
        {
            CourseId = course.CourseId,
            CourseTitle = course.CourseTitle,
            CourseCode = course.CourseCode,
            CourseDescription = course.CourseDescription,
            CreditUnit = course.CreditUnit,
            Level = course.Level,
            Semester = course.Semester,
            CreatedAt = course.CreatedAt,
            UpdatedAt = course.UpdatedAt,
            CreatedBy = course.CreatedBy != null
                ? $"{course.CreatedBy.FirstName} {course.CreatedBy.LastName}"
                : null
        };

        public static Courses ToEntity(CreateCourseDto dto, Guid createdByUserId) => new()
        {
            CourseId = Guid.NewGuid(),
            CourseTitle = dto.CourseTitle,
            CourseCode = dto.CourseCode,
            CourseDescription = dto.CourseDescription,
            CreditUnit = dto.CreditUnit,
            Level = dto.Level,
            Semester = dto.Semester,
            CreatedByUserId = createdByUserId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        public static void UpdateEntity(Courses course, UpdateCourseDto dto)
        {
            course.CourseTitle = dto.CourseTitle;
            course.CourseDescription = dto.CourseDescription;
            course.CreditUnit = dto.CreditUnit;
            course.Level = dto.Level;
            course.Semester = dto.Semester;
            course.UpdatedAt = DateTime.UtcNow;
        }
    }

    public static class StudentCourseMapper
    {
        public static StudentCourseDto ToDto(StudentCourses sc) => new()
        {
            CourseId = sc.CourseId,
            CourseCode = sc.Course.CourseCode,
            CourseTitle = sc.Course.CourseTitle,
            CreditUnit = sc.Course.CreditUnit,
            Level = sc.Course.Level,
            Semester = sc.Course.Semester,
            EnrolledAt = sc.AssignedAt
        };    
    }

    public static class UserMapper
    {
        public static User ToEntity(RegisterDto dto)
        {
            return new User
            {
                UserId = Guid.NewGuid(),
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                PhoneNo = dto.PhoneNo,
                Email = dto.Email,
                MatricNo = dto.MatricNo,
                StaffNo = dto.StaffNo,
                Role = dto.Role,
                RefreshToken = "",   
                PasswordHash = "", 
                RefreshTokenExpiry = null,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }
        public static RegisterResponseDto ToRegisterResponse(User user)
        {
            return new RegisterResponseDto
            {
                UserId = user.UserId,
                Email = user.Email,
                Role = user.Role
            };
        }

        public static void UpdateEntity(User user, UpdateProfileDto dto)
        {
            if (dto == null) return;

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.PhoneNo = dto.PhoneNo;
            user.Email = dto.Email;
            user.Role = dto.Role;
            user.MatricNo = dto.MatricNo;
            user.StaffNo = dto.StaffNo;
        }
    }
}