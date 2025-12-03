namespace EmployeeDetailsProject.Models
{
    public class CustomView
    {
        public int Id { get; set; }
        public string UserName { get; set; } = "";
        public string ViewName { get; set; } = "";
        public string ViewJson { get; set; } = "";
        public bool Active { get; set; } = true;
    }
}
