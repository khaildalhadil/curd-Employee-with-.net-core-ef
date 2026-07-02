//using Emp.Application.service;

using Emp.Infrastructure.service;
using Employees.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Employees.ApiControllers;

[ApiController]
[Route("api/[controller]")]
public class EmpController(IEmployeeService employeeService) : Controller
{
    private readonly IEmployeeService _service = employeeService;
    [HttpGet]
    public async  Task<IActionResult> GetAllEmployees()
    {
        var allEmp = await _service.GetAllEmps();
        if (allEmp.Count < 1) return NotFound();
        return Ok(allEmp);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetEmployeeById(int id)
    {
        // Logic to retrieve employee by ID
        var employee = await _service.GetEmpByID(id);
        if (employee is null) return NotFound($"Employee with ID: {id} not found.");
        return Ok(employee);
    }

    [HttpPost]
    public async Task<IActionResult> AddEmp([FromBody] Employee emp)
    {
        await _service.AddEmployee(emp);
        return Ok(emp);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEmp([FromRoute] int id, [FromBody] Employee emp)
    {
        var employee = await _service.UpdateEmp(emp);
        if (employee is null) return NotFound($"Employee with ID: {id} not found.");
        return Ok(employee);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEmp([FromRoute] int id)
    {
        var employee = await _service.GetEmpByID(id);
        if (employee is null) return NotFound($"Employee with ID: {id} not found.");
        _service.DeleteEmp(employee);
        return NoContent();
    }
}
