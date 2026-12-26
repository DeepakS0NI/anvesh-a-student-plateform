
using Student.DTOs.Request;
using Student.DTOs.Response;

namespace Student.Services.Interface
{
    public interface IStudentService
    {
        Task<long> CreateStudentAsync(StudentCreateRequestDTO request);

        Task<IEnumerable<StudentInfoResponseDTO>> GetAllStudentsAsync();

        Task<StudentInfoResponseDTO?> GetStudentByIdAsync(long id);

        Task<bool> UpdateStudentAsync(long id, StudentUpdateRequestDTO request);

        Task<bool> DeleteStudentAsync(long id);
    }
}
