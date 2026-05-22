using EmployeesApi.Model;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeesApi.Model
{
    [Table("[dbo].[Employees]")]
    public class Employees
    {
        [Key]
        public int EmployeeId { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        public string? LastName { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        public string? PhoneNumber { get; set; }

        public string? Gender { get; set; }

        public DateTime DateOfBirth { get; set; }

        public DateTime HireDate { get; set; }

        public float Salary { get; set; }

        public int DepartmentId { get; set; }

        public int DesignationId { get; set; }

        public string Address { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}
   