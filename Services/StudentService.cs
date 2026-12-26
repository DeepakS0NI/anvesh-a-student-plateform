
using Student.DTOs.Request;
using Student.DTOs.Response;
using Student.Entities;
using Student.Repositories.Interface;
using Student.Services.Interface;
using Microsoft.AspNetCore.Identity;

namespace Student.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository StudentRepository;

        public StudentService(IStudentRepository studentRepository)
        {
            StudentRepository = studentRepository;
        }

        // CREATE
        public async Task<long> CreateStudentAsync(StudentCreateRequestDTO request)
        {
            var student = new StudentInfo
            {
                name = request.Name,
                email = request.Email.Trim().ToLowerInvariant(),
                mobile = request.Mobile,
                createdAt = DateTime.UtcNow
            };

            student.password = new PasswordHasher<StudentInfo>()
                .HashPassword(student, request.Password);

            return await StudentRepository.CreateStudentAsync(student);
        }

        // GET ALL
        public async Task<IEnumerable<StudentInfoResponseDTO>> GetAllStudentsAsync()
        {
            var students = await StudentRepository.GetAllStudentsAsync();

            return students.Select(student => new StudentInfoResponseDTO
            {
                StudentId = student.student_id,
                Name = student.name,
                Email = student.email,
                Mobile = student.mobile
            });
        }

        // GET BY ID
        public async Task<StudentInfoResponseDTO?> GetStudentByIdAsync(long id)
        {
            var student = await StudentRepository.GetStudentByIdAsync(id);

            if (student == null)
                return null;

            return new StudentInfoResponseDTO
            {
                StudentId = student.student_id,
                Name = student.name,
                Email = student.email,
                Mobile = student.mobile
            };
        }

        // UPDATE
        public async Task<bool> UpdateStudentAsync(long id, StudentUpdateRequestDTO request)
        {
            var student = await StudentRepository.GetStudentByIdAsync(id);

            if (student == null)
                return false;

            student.name = request.Name;
            student.email = request.Email.Trim().ToLowerInvariant();
            student.mobile = request.Mobile;
            student.updatedAt = DateTime.UtcNow;

            return await StudentRepository.UpdateStudentAsync(student);
        }

        // DELETE
        public async Task<bool> DeleteStudentAsync(long id)
        {
            var student = await StudentRepository.GetStudentByIdAsync(id);

            if (student == null)
                return false;

            return await StudentRepository.DeleteStudentAsync(id);
        }
    }
}
