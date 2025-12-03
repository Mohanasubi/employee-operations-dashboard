namespace EmployeeDetailsProject.DTOs
{
    public class EmployeeFilterRequest
    {
        public List<string>? Department { get; set; }
        public List<string>? Name { get; set; }
        public SalaryFilter? Salary { get; set; }
        public DateFilter? JoiningDate { get; set; }
        public string? SearchTerm { get; set; }
       
    }
}
