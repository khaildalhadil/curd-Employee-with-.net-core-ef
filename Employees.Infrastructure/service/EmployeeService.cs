
using Emp.Infrastructure;
using Employees.Application.Dtos.EmployeeDto;
using Employees.Domain.Entities;
using Employees.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Emp.Infrastructure.service
{
    public class EmployeeService(EmpDbContext empDb) : IEmployeeService
    {
        private readonly EmpDbContext _context = empDb;
        public Task<List<Employee>> GetAllEmps()
        {
            return _context.Employees.ToListAsync();
        }

        public async Task<Employee?> GetEmpByID(int id)
        {
            var emp = await _context.Employees.FindAsync(id);
            return emp;
        }
        public async Task<Employee> AddEmployee(CreateEmployeeDto employeeDto)
        {
            Employee employee = CreateEmployeeDto.ToEntity(employeeDto);
            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        public async Task<Employee> UpdateEmp(CreateEmployeeDto employeeDto)
        {
            Employee employee = CreateEmployeeDto.ToEntity(employeeDto);
            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        public void DeleteEmp(Employee employee)
        {
            _context.Employees.Remove(employee);
            _context.SaveChanges();
        }
    }
}
