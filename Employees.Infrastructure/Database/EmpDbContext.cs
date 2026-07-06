using HRMangment.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HRMangment.Infrastructure.Database;

public class EmpDbContext(DbContextOptions<EmpDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees { get; set; }
}
