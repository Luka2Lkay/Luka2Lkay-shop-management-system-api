using ShopManagement.Application.Employees.DTOs;
using ShopManagement.Application.Employees.Interfaces;
using ShopManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopManagement.Application.Employees.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }
        public async Task<EmployeeResponse> CreateAsync(CreateEmployeeRequest request, CancellationToken cancellationToken = default)
        {
            bool existByEmployeeNumber = await _employeeRepository.ExistsByEmployeeNumberAsync(request.EmployeeNumber, cancellationToken);
            bool existByEmail = await _employeeRepository.ExistsByEmailAsync(request.Email, cancellationToken);

            if (existByEmployeeNumber)
            {
                throw new InvalidOperationException("Employee number already exists!");
            }

            if (existByEmail)
            {
                throw new InvalidOperationException("Email already exists");
            }

            Employee employee = new Employee
            {
                EmployeeNumber = request.EmployeeNumber,
                FullName = request.FullName,
                Title = request.Title,
                DateOfBirth = request.DateOfBirth,
                Gender = request.Gender,
                Email = request.Email,
                ManagerId = request.ManagerId
            };

            await _employeeRepository.AddAsync(employee, cancellationToken);

            return MapToResponse(employee);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            Employee? employee = await _employeeRepository.GetByIdAsync(id, cancellationToken);

            if (employee is null) return false;

            await _employeeRepository.DeleteAsync(employee, cancellationToken);

            return true;
        }

        public async Task<IReadOnlyList<EmployeeResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            IReadOnlyList<Employee> employees = await _employeeRepository.GetAllAsync(cancellationToken);


            return employees.Select(MapToResponse).ToList();
        }

        public async Task<EmployeeResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            Employee? employee = await _employeeRepository.GetByIdAsync(id, cancellationToken);

            return employee is null ? null : MapToResponse(employee);
        }

        public async Task<EmployeeDetailsResponse?> GetDetailsByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            Employee? employee = await _employeeRepository.GetByIdAsync(id, cancellationToken);

            return employee is null ? null : MapToDetailsResponse(employee);
        }

        public async Task<EmployeeResponse?> UpdateAsync(int id, UpdateEmployeeRequest request, CancellationToken cancellationToken = default)
        {
            Employee? employee = await _employeeRepository.GetByIdAsync(id, cancellationToken);

            if (employee is null) return null;

            employee.FullName = request.FullName;
            employee.DateOfBirth = request.DateOfBirth;
            employee.Gender = request.Gender;
            employee.Email = request.Email;
            employee.ManagerId = request.ManagerId;

            await _employeeRepository.UpdateAsync(employee, cancellationToken);

            return MapToResponse(employee);
        }

        private static EmployeeResponse MapToResponse(Employee employee)
        {
            return new EmployeeResponse
            {
                Id = employee.Id,
                EmployeeNumber = employee.EmployeeNumber,
                FullName = employee.FullName,
                DateOfBirth = employee.DateOfBirth,
                Gender = employee.Gender,
                Title = employee.Title,
                Email = employee.Email,
                IsActive = employee.IsActive,
                ManagerId = employee.ManagerId
            };
        }

        private static EmployeeDetailsResponse MapToDetailsResponse(Employee employee)
        {
            return new EmployeeDetailsResponse
            {
                Id = employee.Id,
                EmployeeNumber = employee.EmployeeNumber,
                FullName = employee.FullName,
                DateOfBirth = employee.DateOfBirth,
                Gender = employee.Gender,
                Title = employee.Title,
                Email = employee.Email,
                IsActive = employee.IsActive,
                ManagerId = employee.ManagerId,
                Manager = employee.Manager is null ? null : MapToEmployeeSummaryResponse(employee),
                ManagedEmployees = employee.ManagedEmployees.Where(e => e.IsActive).Select(MapToEmployeeSummaryResponse).ToList()
            };
        }

        private static EmployeeSummaryResponse MapToEmployeeSummaryResponse(Employee employee)
        {
            return new EmployeeSummaryResponse
            {
                Id = employee.Id,
                EmployeeNumber = employee.EmployeeNumber,
                FullName = employee.FullName,
                Email = employee.Email
            };
        }
    }
};
