
namespace ShopManagement.Application.Employees.DTOs
{
    public class EmployeeSummaryResponse
    {
        public int Id { get; set; }
        public required string EmployeeNumber { get; set; }
        public required string FullName { get; set; }
        public required string Email { get; set; }
    }
}
