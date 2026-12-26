using Student.Entities;

namespace Student.DTOs.Response
{
    internal class StudentResponse : StudentInfo
    {
        public object Id { get; set; } = string.Empty;
        public object Name { get; set; } = string.Empty;
        public object Email { get; set; } = string.Empty;
    }
}
