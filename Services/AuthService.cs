using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Student.DTOs.Request;
using Student.DTOs.Response;
using Student.Entities;
using Student.Repositories.Interface;
using Student.Services.Interface;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Student.Services
{
    public class AuthService : IAuthService
    {
        private readonly EmailOtpService emailOtpService;
        private readonly IConfiguration configuration;
        private readonly IAuthRepository authRepository;
        public AuthService(EmailOtpService emailOtpService, IAuthRepository authRepository ,IConfiguration configuration)
        {
            this.emailOtpService = emailOtpService;
            this.authRepository = authRepository;
            this.configuration = configuration;
        }

        public async Task<StudentInfo?> RegisterAsync(StudentRegistrationDTO
            request)
        {
            var normalizedEmail = request.Email.Trim().ToLowerInvariant();

            if (await authRepository.EmailExistAsync(normalizedEmail))
                return null;

            
            bool isVerified = emailOtpService.VerifyOtp(
                normalizedEmail,
                request.Otp
            );


            if
                (!isVerified)
                return null;

           
            var user = new StudentInfo
            {
                name = request.Name,
                email = normalizedEmail,
                status_id = 1,
                createdAt = DateTime.UtcNow

            };

           
            user.password = new PasswordHasher<StudentInfo>()
                .HashPassword(user, request.Password);

            // Save User
            return await authRepository.CreateAsync(user);
        }

        public async Task<TokenResponseDTO?> LoginAsync(StudentLoginDTO request)
        {

            StudentInfo? student = await authRepository.ExistAsync(request.Email.Trim().ToLowerInvariant());

            if (student == null)
                return null;

            if (string.IsNullOrEmpty(student.password) ||
                new PasswordHasher<StudentInfo>().VerifyHashedPassword(student, student.password, request.Password) == PasswordVerificationResult.Failed)
                return null;

            var token = new TokenResponseDTO
            {
                AccessToken = CreateToken(student),
                RefreshToken = await GenerateAndSaveRefreshToken(student)
            };

            return token;
        }

        public string CreateToken(StudentInfo student)
        {
            var claim = new List<Claim>
            {
                new Claim(ClaimTypes.Email, student.email ?? throw new InvalidOperationException("Student email is missing.")),
                new Claim(ClaimTypes.NameIdentifier, student.student_id.ToString())
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration.GetValue<string>("AppSettings:Token")!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var tokenDescriptor = new JwtSecurityToken(
                issuer: configuration.GetValue<string>("AppSettings:Issuer"),
                audience: configuration.GetValue<string>("AppSettings:Audience"),
                claims: claim,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
                );

            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }
        private async Task<string> GenerateAndSaveRefreshToken(StudentInfo user)
        {
            var randomNumber = RandomNumberGenerator.GetBytes(32);
            var refreshToken = Convert.ToBase64String(randomNumber);
            var refreshTokenHash = HashRefreshToken(refreshToken);


            var student = new StudentInfo
            {
                student_id = user.student_id,
                email = user.email,
                refreshTokenHash = refreshTokenHash,
                refreshTokenExpiry = DateTime.UtcNow.AddDays(7)

            };

            await authRepository.SaveChangesAsync(student);

            return refreshToken;
        }

        public async Task RevokeRefreshTokenAsync(string refreshToken)
        {
            var user = await authRepository.RefreshTokenExistAsync(HashRefreshToken(refreshToken));

            if (user is null)
                return;

            var student = new StudentInfo
            {
                student_id = user.student_id,
                email = user.email,
                refreshTokenHash = null,
                refreshTokenExpiry = null
            };


            await authRepository.SaveChangesAsync(student);
        }

        public async Task<TokenResponseDTO?> ResponseTokenAsync(
            string? refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return null;

            var user = await authRepository.RefreshTokenExistAsync(HashRefreshToken(refreshToken));

            if (user is null ||
                user.refreshTokenExpiry is null ||
                user.refreshTokenExpiry <= DateTime.UtcNow)
            {
                return null;
            }

            var token = new TokenResponseDTO
            {
                AccessToken = CreateToken(user),
                RefreshToken = await GenerateAndSaveRefreshToken(user)
            };

            return token;
        }

        private static string HashRefreshToken(string refreshToken)
        {
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));
        }



    }
}
