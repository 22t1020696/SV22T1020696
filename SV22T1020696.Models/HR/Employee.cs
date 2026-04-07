namespace SV22T1020696.Models.HR
{
    public class Employee
    {
        public int EmployeeID { get; set; }

        // Cột DB
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        // Chỉ dùng trong code
        public string FullName => $"{FirstName} {LastName}";

        public DateTime? BirthDate { get; set; }
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty; // MD5
        public string Photo { get; set; } = string.Empty;
        public bool IsWorking { get; set; }
        public string? RoleNames { get; set; }
    }
}