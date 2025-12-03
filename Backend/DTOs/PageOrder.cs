namespace EmployeeDetailsProject.DTOs
{
    public class PageOrder
    {
        public int? PageNumber { get; set; } = 1;

        public int? PageSize { get; set; } = 10;

        public string? SortBy { get; set; }

        public string? OrderBy { get; set; }
    }
}
