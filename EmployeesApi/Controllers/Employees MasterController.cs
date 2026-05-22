using EmployeesApi.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace EmployeesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Employees_MasterController : ControllerBase
    {

        private readonly EmployeeDbContext _context;

        public Employees_MasterController(EmployeeDbContext context)
        {
            _context = context;
        }

        // =========================================
        // GET ALL EMPLOYEES
        // =========================================
        [HttpGet]
        public async Task<IActionResult> GetEmployees()
        {
            var employees = await _context.Employees.ToListAsync();

            return Ok(employees);
        }

        // =========================================
        // GET EMPLOYEE BY ID
        // =========================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
            {
                return NotFound(new
                {
                    message = "Employee not found"
                });
            }

            return Ok(employee);
        }

        // =========================================
        // INSERT EMPLOYEE
        // =========================================
        [HttpPost]
        public async Task<IActionResult> AddEmployee(Employees employee)
        {
            // Email Unique Check
            bool emailExists = await _context.Employees
                .AnyAsync(x => x.Email == employee.Email);

            if (emailExists)
            {
                return BadRequest(new
                {
                    message = "Email already exists"
                });
            }

            // Phone Unique Check
            bool phoneExists = await _context.Employees
                .AnyAsync(x => x.PhoneNumber == employee.PhoneNumber);

            if (phoneExists)
            {
                return BadRequest(new
                {
                    message = "Phone number already exists"
                });
            }

            _context.Employees.Add(employee);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Employee added successfully",
                data = employee
            });
        }

        // =========================================
        // UPDATE EMPLOYEE
        // =========================================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, Employees employee)
        {
            if (id != employee.EmployeeId)
            {
                return BadRequest(new
                {
                    message = "Employee ID mismatch"
                });
            }

            // Email Unique Check
            bool emailExists = await _context.Employees
                .AnyAsync(x =>
                    x.Email == employee.Email &&
                    x.EmployeeId != employee.EmployeeId);

            if (emailExists)
            {
                return BadRequest(new
                {
                    message = "Email already exists"
                });
            }

            // Phone Unique Check
            bool phoneExists = await _context.Employees
                .AnyAsync(x =>
                    x.PhoneNumber == employee.PhoneNumber &&
                    x.EmployeeId != employee.EmployeeId);

            if (phoneExists)
            {
                return BadRequest(new
                {
                    message = "Phone number already exists"
                });
            }

            _context.Entry(employee).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Employee updated successfully"
            });
        }

        // =========================================
        // DELETE EMPLOYEE
        // =========================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
            {
                return NotFound(new
                {
                    message = "Employee not found"
                });
            }

            _context.Employees.Remove(employee);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Employee deleted successfully"
            });
        }

        // =========================================
        // FILTER + SEARCH + PAGINATION API
        // =========================================
        [HttpGet("filter")]
        public async Task<IActionResult> FilterEmployees(
            string? search = "",
            int pageNumber = 1,
            int pageSize = 5)
        {
            var query = _context.Employees.AsQueryable();

            // Search
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x =>
                    x.FirstName.Contains(search) ||
                    x.LastName!.Contains(search) ||
                    x.Email!.Contains(search) ||
                    x.PhoneNumber!.Contains(search));
            }

            // Total Count
            int totalRecords = await query.CountAsync();

            // Pagination
            var employees = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                TotalRecords = totalRecords,
                PageNumber = pageNumber,
                PageSize = pageSize,
                Data = employees
            });
        }
    }
}
