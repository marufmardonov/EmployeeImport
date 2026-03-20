namespace EmployeeImport.Web.Models
{

    // Main model with all the properties of an employee. This will be used for both the database and the view models.
    public class Employee
    {
        public int Id { get; set; }

        public string PayrollNumber { get; set; } = string.Empty;
        public string Forenames { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string? Telephone { get; set; }
        public string? Mobile { get; set; }
        public string Address { get; set; } = string.Empty;
        public string? Address2 { get; set; }
        public string Postcode { get; set; } = string.Empty;
        public string? EmailHome { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
