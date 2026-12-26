namespace Student.Entities
{
    public class StudentInfo
    {
        public long student_id { get; set; }
        public string? name { get; set; }
        public string? email { get; set; }
        public string? mobile { get; set; }
        public string? password { get; set; }
        public int? status_id { get; set; }
        public DateTime? createdAt { get; set; }
        public DateTime? updatedAt { get; set; }
        public string? refreshTokenHash { get; set; }
        public DateTime? refreshTokenExpiry { get; set; }
    }

}
