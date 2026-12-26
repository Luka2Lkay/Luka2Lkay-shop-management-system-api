using ShopManagement.Application.Employees.DTOs;
using ShopManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopManagement.Application.Employees.Interfaces
{
    public interface IEmployeeService
    {
        Task<EmployeeResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<EmployeeDetailsResponse?> GetDetailsByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<EmployeeResponse>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<EmployeeResponse> CreateAsync(CreateEmployeeRequest request, CancellationToken cancellationToken = default);
        Task<EmployeeResponse?> UpdateAsync(int id, UpdateEmployeeRequest request, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
