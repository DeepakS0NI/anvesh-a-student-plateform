using Dapper;
using Student.Data;
using Student.Entities;
using System.Data;
using Student.Repositories.Interface;

namespace Student.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDbContext context;

        public AuthRepository(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<bool> EmailExistAsync(string email)
        {
            using IDbConnection connection = context.CreateConnection();

            const string sql = @"
                SELECT CASE WHEN EXISTS
                    (SELECT 1 FROM student_info WHERE LOWER(email) = LOWER(@Email))
                    THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END;
            ";

            return await connection.ExecuteScalarAsync<bool>(
                sql, new { Email = email });

        }

        public async Task<StudentInfo> CreateAsync(StudentInfo user)
        {
            using IDbConnection connection = context.CreateConnection();

            const string sql = @"
                INSERT INTO student_info (name, email,status_id, password, createdAt)
                OUTPUT INSERTED.student_id AS student_id,
                       INSERTED.name AS name,
                       INSERTED.email AS email,
                       INSERTED.status_id AS status_id,
                       INSERTED.password AS password,
                       INSERTED.createdAt AS createdAt
                VALUES (@Name, @Email,@Status_id, @Password, @CreatedAt);
            ";

            return await connection.QuerySingleAsync<StudentInfo>(sql, new
            {
                Name = user.name,
                Email = user.email,
                Status_id = user.status_id,
                Password = user.password,
                CreatedAt = user.createdAt
            });
        }

        public async Task<StudentInfo?> ExistAsync(string email)
        {
            using IDbConnection connection = context.CreateConnection();
            const string sql = @"
                SELECT student_id, name, email, password, mobile, status_id,
                       createdAt, updatedAt, refreshTokenHash, refreshTokenExpiry
                FROM student_info
                WHERE LOWER(email) = LOWER(@Email);
            ";
            return await connection.QuerySingleOrDefaultAsync<StudentInfo>(
                sql, new { Email = email }
            );
        }


        public async Task<StudentInfo?> RefreshTokenExistAsync(string refreshToken)
        {
            using IDbConnection connection = context.CreateConnection();
            const string sql = @"
                SELECT student_id, name, email, password, mobile, status_id,
                       createdAt, updatedAt, refreshTokenHash, refreshTokenExpiry
                FROM student_info
                WHERE refreshTokenHash = @RefreshTokenHash;
            ";
            return await connection.QuerySingleOrDefaultAsync<StudentInfo>(
                sql, new { RefreshTokenHash = refreshToken }
            );
        }

      
        public async Task<StudentInfo> SaveChangesAsync(StudentInfo student)
        {
            using IDbConnection connection = context.CreateConnection();
            const string sql = @"
                UPDATE student_info
                SET refreshTokenHash = @RefreshTokenHash,
                    refreshTokenExpiry = @RefreshTokenExpiry
                WHERE student_id = @StudentId;
            ";
            await connection.ExecuteAsync(sql, new
            {
                StudentId = student.student_id,
                RefreshTokenHash = student.refreshTokenHash,
                RefreshTokenExpiry = student.refreshTokenExpiry
            });
            return student;
        }


    }
}
