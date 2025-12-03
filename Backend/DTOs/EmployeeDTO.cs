namespace EmployeeDetailsProject.DTOs
{
    public class EmployeeDTO
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; } = default!;
        public string Dept { get; set; } = default!;
        public decimal Salary { get; set; }
        public DateTime DateOfJoining { get; set; }
    }
}
