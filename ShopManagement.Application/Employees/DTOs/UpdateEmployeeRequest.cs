using System;
using System.Collections.Generic;
using System.Text;

namespace ShopManagement.Application.Employees.DTOs
{
    public class UpdateEmployeeRequest
    {
        public required string FullName { get; set; }
        public required string Title { get; set; }
        public required DateOnly DateOfBirth { get; set; }
        public required string Gender { get; set; }
        public required string Email { get; set; }
        public int? ManagerId { get; set; }
    }
}
