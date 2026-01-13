namespace ASPCoreWebAPI.Dto
{
    public class StudentDtoUpdate
    {
        public int Id { get; set; }
        public string? StudentName { get; set; }
        public string? Class { get; set; }
        public int? Age { get; set; }
        public string? City { get; set; }
        public string? Email { get; set; }
        public string? FatherName { get; set; }
        public string? MotherName { get; set; }
        public DateTime? DOB { get; set; }
    }
}
