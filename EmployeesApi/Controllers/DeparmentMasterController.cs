using EmployeesApi.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace EmployeesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeparmentMasterController : ControllerBase
    {
        private readonly EmployeeDbContext _context;

        public DeparmentMasterController(EmployeeDbContext context)
        {
            _context = context;
        }

        // =========================================
        // GET ALL DEPARTMENTS
        // =========================================
        [HttpGet]
        public async Task<IActionResult> GetDepartments()
        {
            var departments = await _context.Departments
                .OrderBy(x => x.DepartmentName)
                .ToListAsync();

            return Ok(departments);
        }

        // =========================================
        // GET DEPARTMENT BY ID
        // =========================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDepartmentById(int id)
        {
            var department = await _context.Departments
                .FindAsync(id);

            if (department == null)
            {
                return NotFound(new
                {
                    message = "Department not found"
                });
            }

            return Ok(department);
        }

        // =========================================
        // ADD DEPARTMENT
        // =========================================
        [HttpPost]
        public async Task<IActionResult> AddDepartment(
            Department department)
        {
            // Duplicate Check
            bool exists = await _context.Departments
                .AnyAsync(x =>
                    x.DepartmentName.ToLower()
                    == department.DepartmentName.ToLower());

            if (exists)
            {
                return BadRequest(new
                {
                    message = "Department already exists"
                });
            }

            _context.Departments.Add(department);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Department added successfully",
                data = department
            });
        }

        // =========================================
        // UPDATE DEPARTMENT
        // =========================================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDepartment(
            int id,
            Department department)
        {
            if (id != department.DepartmentId)
            {
                return BadRequest(new
                {
                    message = "Department ID mismatch"
                });
            }

            var existingDepartment =
                await _context.Departments.FindAsync(id);

            if (existingDepartment == null)
            {
                return NotFound(new
                {
                    message = "Department not found"
                });
            }

            // Duplicate Check
            bool exists = await _context.Departments
                .AnyAsync(x =>
                    x.DepartmentName.ToLower()
                        == department.DepartmentName.ToLower()
                    && x.DepartmentId != department.DepartmentId);

            if (exists)
            {
                return BadRequest(new
                {
                    message = "Department already exists"
                });
            }

            existingDepartment.DepartmentName =
                department.DepartmentName;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Department updated successfully"
            });
        }

        // =========================================
        // DELETE DEPARTMENT
        // =========================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            var department =
                await _context.Departments.FindAsync(id);

            if (department == null)
            {
                return NotFound(new
                {
                    message = "Department not found"
                });
            }

            _context.Departments.Remove(department);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Department deleted successfully"
            });
        }

        // =========================================
        // FILTER + PAGINATION
        // =========================================
        [HttpGet("filter")]
        public async Task<IActionResult> FilterDepartments(
            string? search = "",
            int pageNumber = 1,
            int pageSize = 5)
        {
            var query = _context.Departments.AsQueryable();

            // Search
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x =>
                    x.DepartmentName.Contains(search));
            }

            // Total Records
            int totalRecords = await query.CountAsync();

            // Pagination
            var data = await query
                .OrderBy(x => x.DepartmentName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                TotalRecords = totalRecords,
                PageNumber = pageNumber,
                PageSize = pageSize,
                Data = data
            });
        }
    }
}
