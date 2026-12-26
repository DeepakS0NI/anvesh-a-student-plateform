using Dapper;
using System.Data;
using Student.Entities;
using Student.Repositories.Interface;
using Student.Data;

namespace Student.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        // CREATE
        public async Task<long> CreateStudentAsync(StudentInfo student)
        {
            const string sql = @"
                INSERT INTO student_info
                (
                    name,
                    email,
                    password,
                    mobile,
                    createdAt
                )
                OUTPUT INSERTED.student_id
                VALUES
                (
                    @Name,
                    @Email,
                    @Password,
                    @Mobile,
                    @CreatedAt
                );";

            using IDbConnection connection = _context.CreateConnection();

            return await connection.ExecuteScalarAsync<long>(
                sql,
                student
            );
        }

        // GET ALL
        public async Task<IEnumerable<StudentInfo>> GetAllStudentsAsync()
        {
            const string sql = @"
                SELECT
                    student_id,
                    name,
                    email,
                    mobile,
                    createdAt,
                    updatedAt
                FROM student_info;
            ";

            using IDbConnection connection = _context.CreateConnection();

            return await connection.QueryAsync<StudentInfo>(sql);
        }

        // GET BY ID
        public async Task<StudentInfo?> GetStudentByIdAsync(long studentId)
        {
            const string sql = @"
                SELECT
                    student_id,
                    name,
                    email,
                    mobile,
                    createdAt,
                    updatedAt
                FROM student_info
                WHERE student_id = @StudentId;
            ";

            using IDbConnection connection = _context.CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<StudentInfo>(
                sql,
                new { StudentId = studentId }
            );
        }

        // UPDATE
        public async Task<bool> UpdateStudentAsync(StudentInfo student)
        {
            const string sql = @"
                UPDATE student_info
                SET
                    name = @Name,
                    email = @Email,
                    mobile = @Mobile,
                    updatedAt = @UpdatedAt
                WHERE student_id = @StudentId;
            ";

            using IDbConnection connection = _context.CreateConnection();

            int rowsAffected = await connection.ExecuteAsync(sql, new
            {
                StudentId = student.student_id,
                Name = student.name,
                Email = student.email,
                Mobile = student.mobile,
                UpdatedAt = student.updatedAt
            });

            return rowsAffected > 0;
        }

        // DELETE
        public async Task<bool> DeleteStudentAsync(long studentId)
        {
            const string sql = @"
                DELETE FROM student_info
                WHERE student_id = @StudentId;
            ";

            using IDbConnection connection = _context.CreateConnection();

            int rowsAffected = await connection.ExecuteAsync(
                sql,
                new { StudentId = studentId }
            );

            return rowsAffected > 0;
        }
    }
}
