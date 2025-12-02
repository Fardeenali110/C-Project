using System.Data.Entity;

namespace MISWebPortal.Models
{
    public class MISDbContext : DbContext
    {
        public MISDbContext() : base("name=DefaultConnection")
        {
            // Disable initializer - we'll use existing database
            Database.SetInitializer<MISDbContext>(null);
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
    }
}