namespace ShopManagement.Application.Employees.DTOs
{
    public class CreateEmployeeRequest
    {
        public required string EmployeeNumber { get; set; }
        public required string FullName { get; set; }
        public required string Title { get; set; }
        public required DateOnly DateOfBirth { get; set; }
        public required string Gender { get; set; }
        public required string Email { get; set; }
        public int? ManagerId { get; set; }
    }
}
