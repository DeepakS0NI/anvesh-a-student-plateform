
using Student.Entities;

namespace Student.Repositories.Interface
{
    public interface IStudentRepository
    {
        Task<long> CreateStudentAsync(StudentInfo student);

        Task<IEnumerable<StudentInfo>> GetAllStudentsAsync();

        Task<StudentInfo?> GetStudentByIdAsync(long studentId);

        Task<bool> UpdateStudentAsync(StudentInfo student);

        Task<bool> DeleteStudentAsync(long studentId);
    }
}
