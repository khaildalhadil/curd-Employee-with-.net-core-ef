
using Employees.Domain.Entities;

namespace Emp.Infrastructure.service
{
    public interface IEmployeeService
    {
        Task<List<Employee>> GetAllEmps();
        Task<Employee> GetEmpByID(int id);
        Task<Employee> AddEmployee(Employee employee);
        Task<Employee> UpdateEmp(Employee employee);
        void DeleteEmp(Employee employee);
    }
}
