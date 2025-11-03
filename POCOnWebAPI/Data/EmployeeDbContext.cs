using Microsoft.EntityFrameworkCore;
using POCOnWebAPI.Models;

namespace POCOnWebAPI.Data
{
    public class EmployeeDbContext : DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options)
        {
        }

        public DbSet<Employees> Employees { get; set; }
    }
}
