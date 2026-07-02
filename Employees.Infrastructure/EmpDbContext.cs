using Employees.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Employees.Infrastructure;

public class EmpDbContext(DbContextOptions<EmpDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees { get; set; }
}
