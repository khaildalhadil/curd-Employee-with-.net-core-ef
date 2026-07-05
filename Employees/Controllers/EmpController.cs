//using Emp.Application.service;

using Emp.Infrastructure.service;
using Employees.Application.Dtos.EmployeeDto;
using Employees.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Employees.ApiControllers;

[ApiController]
[Route("api/[controller]")]
public class EmpController(IEmployeeService employeeService, ILogger<EmpController> logger) : Controller
{
    private readonly IEmployeeService _service = employeeService;
    private readonly ILogger<EmpController> _logger = logger;
    [HttpGet]
    public async  Task<IActionResult> GetAllEmployees()
    {
        var allEmp = await _service.GetAllEmps();
        if (allEmp.Count < 1) return NotFound();
        _logger.LogInformation("Show All Employees");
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
    public async Task<IActionResult> AddEmp([FromBody] CreateEmployeeDto emp)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        await _service.AddEmployee(emp);
        return Ok(emp);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEmp([FromRoute] int id, [FromBody] CreateEmployeeDto employeeToUpdate)
    {
        var employee = await _service.UpdateEmp(employeeToUpdate);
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
