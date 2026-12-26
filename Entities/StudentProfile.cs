namespace Student.Entities
{
    public class StudentProfile
    {
        public long? student_id { get; set; }
        public string? gender { get; set; }
        public string? skills { get; set; }
        public string? stream { get; set; }
        public string? school_id { get; set; } // SQL script mein varchar hai
        public string? achivements { get; set; }
        public long? rank { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? address { get; set; }
    }
}
