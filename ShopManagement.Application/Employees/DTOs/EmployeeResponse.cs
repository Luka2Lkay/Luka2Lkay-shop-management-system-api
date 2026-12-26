
namespace ShopManagement.Application.Employees.DTOs
{
    public class EmployeeResponse
    {
        public int Id { get; set; }
        public required string EmployeeNumber { get; set; }
        public required string FullName { get; set; }
        public required string Title { get; set; }
        public required DateOnly DateOfBirth { get; set; }
        public required string Gender { get; set; }
        public required string Email { get; set; }
        public bool IsActive { get; set; }
        public int? ManagerId { get; set; }
    }
}
