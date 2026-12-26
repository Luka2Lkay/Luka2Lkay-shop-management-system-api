
namespace ShopManagement.Application.Employees.DTOs
{
    public class EmployeeDetailsResponse : EmployeeResponse
    {
        public EmployeeSummaryResponse? Manager { get; set; }
        public IReadOnlyList<EmployeeSummaryResponse?> ManagedEmployees { get; set; } = [];

    }
}
