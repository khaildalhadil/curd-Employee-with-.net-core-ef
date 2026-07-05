
using Employees.Application.Dtos.EmployeeDto;
using Employees.Domain.Entities;

namespace Emp.Infrastructure.service
{
    public interface IEmployeeService
    {
        Task<List<Employee>> GetAllEmps();
        Task<Employee> GetEmpByID(int id);
        Task<Employee> AddEmployee(CreateEmployeeDto employeeDto);
        Task<Employee> UpdateEmp(CreateEmployeeDto employeeDto);
        void DeleteEmp(Employee employee);

    }
}
