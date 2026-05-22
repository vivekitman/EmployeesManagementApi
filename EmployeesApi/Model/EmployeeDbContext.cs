using Microsoft.EntityFrameworkCore;

namespace EmployeesApi.Model
{
    public class EmployeeDbContext: DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options)
        {
        }


       public DbSet<Employees> Employees { get; set; }
         public DbSet<Attendance> Attendance { get; set; }
         public DbSet<Leaves> Leaves { get; set; }
            public DbSet<Users> Users { get; set; }
            public DbSet<Department> Roles { get; set; }
        public DbSet<Designations> Salary { get; set; }
    }
}
