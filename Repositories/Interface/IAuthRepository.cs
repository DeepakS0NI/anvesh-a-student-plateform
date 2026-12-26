using Student.DTOs.Request;
using Student.Entities;

namespace Student.Repositories.Interface
{
    public interface IAuthRepository
    {
        
       Task<bool> EmailExistAsync(string email);
        Task<StudentInfo> CreateAsync(StudentInfo user);
        Task<StudentInfo?> ExistAsync(string email);

        Task<StudentInfo> SaveChangesAsync(StudentInfo student);
        Task<StudentInfo?> RefreshTokenExistAsync(string refreshToken);
    }
}
