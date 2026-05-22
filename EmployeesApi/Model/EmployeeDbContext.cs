using Microsoft.EntityFrameworkCore;

namespace EmployeesApi.Model
{
    public class EmployeeDbContext : DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options)
        {
        }

        public DbSet<Employees> Employees { get; set; }
        public DbSet<Attendance> Attendance { get; set; }
        public DbSet<Leaves> Leaves { get; set; }
        public DbSet<Users> Users { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Designations> Designations { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Unique Email
            modelBuilder.Entity<Employees>()
                .HasIndex(e => e.Email)
                .IsUnique();

            // Unique Phone Number
            modelBuilder.Entity<Employees>()
                .HasIndex(e => e.PhoneNumber)
                .IsUnique();

            // Unique DesignationName
            modelBuilder.Entity<Designations>()
                .HasIndex(x => x.DesignationName)
                .IsUnique();

            // Unique Department
            modelBuilder.Entity<Department>()
           .HasIndex(x => x.DepartmentName)
           .IsUnique();

            // Unique Username
            modelBuilder.Entity<Users>()
                .HasIndex(x => x.Username)
                .IsUnique();

            // One User Per Employee
            modelBuilder.Entity<Users>()
                .HasIndex(x => x.EmployeeId)
                .IsUnique();
        }
    }
}
