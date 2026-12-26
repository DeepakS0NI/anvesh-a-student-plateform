using Student.DTOs.Request;
using Student.DTOs.Response;
using Student.Entities;

namespace Student.Services.Interface
{
    public interface IAuthService
    {
        Task<StudentInfo?> RegisterAsync(StudentRegistrationDTO request);

        Task<TokenResponseDTO?> LoginAsync(StudentLoginDTO request);
        Task<TokenResponseDTO?> ResponseTokenAsync(string? refreshToken);
        Task RevokeRefreshTokenAsync(string refreshToken);
    }
}
