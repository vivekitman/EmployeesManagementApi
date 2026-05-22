using EmployeesApi.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace EmployeesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeavesController : ControllerBase
    {
        private readonly EmployeeDbContext _context;

        public LeavesController(EmployeeDbContext context)
        {
            _context = context;
        }

        // =========================================
        // GET ALL LEAVES
        // =========================================
        [HttpGet]
        public async Task<IActionResult> GetLeaves()
        {
            var leaves = await _context.Leaves
                .OrderByDescending(x => x.FromDate)
                .ToListAsync();

            return Ok(leaves);
        }

        // =========================================
        // GET LEAVE BY ID
        // =========================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetLeaveById(int id)
        {
            var leave = await _context.Leaves.FindAsync(id);

            if (leave == null)
            {
                return NotFound(new
                {
                    message = "Leave record not found"
                });
            }

            return Ok(leave);
        }

        // =========================================
        // APPLY LEAVE
        // =========================================
        [HttpPost]
        public async Task<IActionResult> ApplyLeave(Leaves leave)
        {
            // Employee Exists Check
            bool employeeExists = await _context.Employees
                .AnyAsync(x => x.EmployeeId == leave.EmployeeId);

            if (!employeeExists)
            {
                return BadRequest(new
                {
                    message = "Employee does not exist"
                });
            }

            // One Leave Per Month Rule
            bool leaveExists = await _context.Leaves
                .AnyAsync(x =>
                    x.EmployeeId == leave.EmployeeId &&
                    x.FromDate.Month == leave.FromDate.Month &&
                    x.FromDate.Year == leave.FromDate.Year);

            if (leaveExists)
            {
                return BadRequest(new
                {
                    message = "Only one leave allowed per month"
                });
            }

            // Date Validation
            if (leave.ToDate < leave.FromDate)
            {
                return BadRequest(new
                {
                    message = "ToDate cannot be less than FromDate"
                });
            }

            _context.Leaves.Add(leave);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Leave applied successfully",
                data = leave
            });
        }

        // =========================================
        // UPDATE LEAVE
        // =========================================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLeave(
            int id,
            Leaves leave)
        {
            if (id != leave.LeaveId)
            {
                return BadRequest(new
                {
                    message = "Leave ID mismatch"
                });
            }

            var existingLeave =
                await _context.Leaves.FindAsync(id);

            if (existingLeave == null)
            {
                return NotFound(new
                {
                    message = "Leave record not found"
                });
            }

            // One Leave Per Month Rule
            bool leaveExists = await _context.Leaves
                .AnyAsync(x =>
                    x.EmployeeId == leave.EmployeeId &&
                    x.FromDate.Month == leave.FromDate.Month &&
                    x.FromDate.Year == leave.FromDate.Year &&
                    x.LeaveId != leave.LeaveId);

            if (leaveExists)
            {
                return BadRequest(new
                {
                    message = "Only one leave allowed per month"
                });
            }

            // Date Validation
            if (leave.ToDate < leave.FromDate)
            {
                return BadRequest(new
                {
                    message = "ToDate cannot be less than FromDate"
                });
            }

            existingLeave.EmployeeId = leave.EmployeeId;
            existingLeave.LeaveType = leave.LeaveType;
            existingLeave.FromDate = leave.FromDate;
            existingLeave.ToDate = leave.ToDate;
            existingLeave.Reason = leave.Reason;
            existingLeave.Status = leave.Status;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Leave updated successfully"
            });
        }

        // =========================================
        // DELETE LEAVE
        // =========================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLeave(int id)
        {
            var leave = await _context.Leaves.FindAsync(id);

            if (leave == null)
            {
                return NotFound(new
                {
                    message = "Leave record not found"
                });
            }

            _context.Leaves.Remove(leave);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Leave deleted successfully"
            });
        }

        // =========================================
        // FILTER + PAGINATION
        // =========================================
        [HttpGet("filter")]
        public async Task<IActionResult> FilterLeaves(
            string? search = "",
            string? status = "",
            int pageNumber = 1,
            int pageSize = 5)
        {
            var query = _context.Leaves.AsQueryable();

            // Search by Leave Type
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x =>
                    x.LeaveType.Contains(search));
            }

            // Filter by Status
            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(x =>
                    x.Status == status);
            }

            // Total Records
            int totalRecords = await query.CountAsync();

            // Pagination
            var data = await query
                .OrderByDescending(x => x.FromDate)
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
