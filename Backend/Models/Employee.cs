namespace EmployeeDetailsProject.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        
        public string Department { get; set; }
        
        public decimal Salary { get; set; }

        public DateTime DateOfJoining { get; set; }

        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }

        public string Gender { get; set; }
        public int Age { get; set; }
        public string MaritalStatus { get; set; }
        public string Manager { get; set; }
        public string BloodGroup { get; set; }

    }
}
