
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Student.DTOs.Request;
using Student.DTOs.Response;
using Student.Services.Interface;
namespace Student.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class StudentController : BaseController
    {
        private readonly IStudentService service;

        public StudentController(IStudentService service)
        {
            this.service = service;
        }

        // CREATE
        [HttpPost("create")]
        public async Task<IActionResult> Create(StudentCreateRequestDTO request)
        {
            var studentId = await service.CreateStudentAsync(request);

            return Success(
                new { StudentId = studentId },
                "Student created successfully."
            );
        }

        // GET ALL
        [HttpGet("getall")]
        public async Task<IActionResult> GetAll()
        {
            var students = await service.GetAllStudentsAsync();

            return Success(
                students,
                "Students fetched successfully."
            );
        }

        // GET BY ID
        [HttpGet("getbyid/{id:long}")]
        public async Task<IActionResult> GetById(long id)
        {
            var user = await service.GetStudentByIdAsync(id);

            if (user is null)
            {
                return NotFoundResponse<StudentInfoResponseDTO>(
                    "Student not found.",
                    new List<string>
                    {
                        "No student exists with this ID."
                    });
            }

            return Success(user, "Student fetched successfully.");
        }

        // UPDATE
        [HttpPut("update/{id:long}")]
        public async Task<IActionResult> Update(
            long id,
            StudentUpdateRequestDTO request)
        {
            var result = await service.UpdateStudentAsync(id, request);

            if (!result)
            {
                return NotFoundResponse<bool>(
                    "Student not found.",
                    new List<string>
                    {
                        "No student exists with this ID."
                    });
            }

            return Success(
                true,
                "Student updated successfully."
            );
        }

        // DELETE
        [HttpDelete("delete/{id:long}")]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await service.DeleteStudentAsync(id);

            if (!result)
            {
                return NotFoundResponse<bool>(
                    "Student not found.",
                    new List<string>
                    {
                        "No student exists with this ID."
                    });
            }

            return Success(
                true,
                "Student deleted successfully."
            );
        }
    }
}
