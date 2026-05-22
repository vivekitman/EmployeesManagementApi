using EmployeesApi.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace EmployeesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DesignationsController : ControllerBase
    {

        private readonly EmployeeDbContext _context;

        public DesignationsController(EmployeeDbContext context)
        {
            _context = context;
        }

        // =========================================
        // GET ALL DESIGNATIONS
        // =========================================
        [HttpGet]
        public async Task<IActionResult> GetDesignations()
        {
            var designations = await _context.Designations
                .OrderBy(x => x.DesignationName)
                .ToListAsync();

            return Ok(designations);
        }

        // =========================================
        // GET DESIGNATION BY ID
        // =========================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDesignationById(int id)
        {
            var designation = await _context.Designations
                .FindAsync(id);

            if (designation == null)
            {
                return NotFound(new
                {
                    message = "Designation not found"
                });
            }

            return Ok(designation);
        }

        // =========================================
        // ADD DESIGNATION
        // =========================================
        [HttpPost]
        public async Task<IActionResult> AddDesignation(
            Designations designation)
        {
            // Duplicate Check
            bool exists = await _context.Designations
                .AnyAsync(x =>
                    x.DesignationName.ToLower()
                    == designation.DesignationName.ToLower());

            if (exists)
            {
                return BadRequest(new
                {
                    message = "Designation already exists"
                });
            }

            _context.Designations.Add(designation);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Designation added successfully",
                data = designation
            });
        }

        // =========================================
        // UPDATE DESIGNATION
        // =========================================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDesignation(
            int id,
            Designations designation)
        {
            if (id != designation.DesignationId)
            {
                return BadRequest(new
                {
                    message = "Designation ID mismatch"
                });
            }

            var existingDesignation =
                await _context.Designations.FindAsync(id);

            if (existingDesignation == null)
            {
                return NotFound(new
                {
                    message = "Designation not found"
                });
            }

            // Duplicate Check
            bool exists = await _context.Designations
                .AnyAsync(x =>
                    x.DesignationName.ToLower()
                        == designation.DesignationName.ToLower()
                    && x.DesignationId != designation.DesignationId);

            if (exists)
            {
                return BadRequest(new
                {
                    message = "Designation already exists"
                });
            }

            existingDesignation.DesignationName =
                designation.DesignationName;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Designation updated successfully"
            });
        }

        // =========================================
        // DELETE DESIGNATION
        // =========================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDesignation(int id)
        {
            var designation =
                await _context.Designations.FindAsync(id);

            if (designation == null)
            {
                return NotFound(new
                {
                    message = "Designation not found"
                });
            }

            _context.Designations.Remove(designation);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Designation deleted successfully"
            });
        }

        // =========================================
        // FILTER + PAGINATION
        // =========================================
        [HttpGet("filter")]
        public async Task<IActionResult> FilterDesignations(
            string? search = "",
            int pageNumber = 1,
            int pageSize = 5)
        {
            var query = _context.Designations.AsQueryable();

            // Search
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x =>
                    x.DesignationName.Contains(search));
            }

            // Total Records
            int totalRecords = await query.CountAsync();

            // Pagination
            var data = await query
                .OrderBy(x => x.DesignationName)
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
