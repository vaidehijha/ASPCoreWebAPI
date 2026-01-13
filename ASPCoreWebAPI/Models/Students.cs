namespace ASPCoreWebAPI.Models
{
    public class Students
    {
        public int Id { get; set; }
        public string ? StudentName { get; set; }
        public string ? Class { get; set; }
        public int ? Age { get; set; }
        public string ? City { get; set; }
        public string ? Email { get; set; }
        public string ? FatherName { get; set; }
        public string? MotherName { get; set; }
        public DateTime ? DOB { get; set; }

        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string? UpdatedBy { get; set; }

        public string OwnerUserName { get; set; }

        public string LoginUserName { get; set; }   // login ke liye
        public string LoginPassword { get; set; }   // demo ke liye plain text



    }
}
