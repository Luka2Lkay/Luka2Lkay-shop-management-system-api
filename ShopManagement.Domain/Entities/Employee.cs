using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ShopManagement.Domain.Entities
{
    public class Employee
    {
        public int Id { get; set; }
        public required string EmployeeNumber { get; set; }
        public required string FullName { get; set; }
        public required string Title { get; set; }
        public required DateOnly DateOfBirth { get; set; }
        public required string Gender { get; set; }
        public required string Email { get; set; }
        public bool IsActive { get; set; } = true;

        public int? ManagerId { get; set; }
        public Employee? Manager { get; set; }
        public ICollection<Employee> ManagedEmployees { get; set; } = new List<Employee> ();
    }
}
