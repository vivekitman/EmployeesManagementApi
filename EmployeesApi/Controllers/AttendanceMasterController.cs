using EmployeesApi.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace EmployeesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceMasterController : ControllerBase
    {

        private readonly EmployeeDbContext _context;

        public AttendanceMasterController(EmployeeDbContext context)
        {
            _context = context;
        }

        // =========================================
        // GET ALL ATTENDANCE
        // =========================================
        [HttpGet]
        public async Task<IActionResult> GetAttendance()
        {
            var attendance = await _context.Attendance.ToListAsync();

            return Ok(attendance);
        }

        // =========================================
        // GET ATTENDANCE BY ID
        // =========================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAttendanceById(int id)
        {
            var attendance = await _context.Attendance.FindAsync(id);

            if (attendance == null)
            {
                return NotFound(new
                {
                    message = "Attendance record not found"
                });
            }

            return Ok(attendance);
        }

        // =========================================
        // ADD ATTENDANCE
        // =========================================
        [HttpPost]
        public async Task<IActionResult> AddAttendance(Attendance attendance)
        {
            // Employee Exists Check
            bool employeeExists = await _context.Employees
                .AnyAsync(x => x.EmployeeId == attendance.EmployeeId);

            if (!employeeExists)
            {
                return BadRequest(new
                {
                    message = "Employee does not exist"
                });
            }

            // One Attendance Per Day Check
            bool attendanceExists = await _context.Attendance
                .AnyAsync(x =>
                    x.EmployeeId == attendance.EmployeeId &&
                    x.AttendanceDate.Date == attendance.AttendanceDate.Date);

            if (attendanceExists)
            {
                return BadRequest(new
                {
                    message = "Attendance already marked for this date"
                });
            }

            _context.Attendance.Add(attendance);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Attendance added successfully",
                data = attendance
            });
        }

        // =========================================
        // UPDATE ATTENDANCE
        // =========================================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAttendance(
            int id,
            Attendance attendance)
        {
            if (id != attendance.AttendanceId)
            {
                return BadRequest(new
                {
                    message = "Attendance ID mismatch"
                });
            }

            var existingAttendance =
                await _context.Attendance.FindAsync(id);

            if (existingAttendance == null)
            {
                return NotFound(new
                {
                    message = "Attendance record not found"
                });
            }

            existingAttendance.EmployeeId = attendance.EmployeeId;
            existingAttendance.AttendanceDate = attendance.AttendanceDate;
            existingAttendance.CheckIn = attendance.CheckIn;
            existingAttendance.CheckOut = attendance.CheckOut;
            existingAttendance.Status = attendance.Status;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Attendance updated successfully"
            });
        }

        // =========================================
        // DELETE ATTENDANCE
        // =========================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAttendance(int id)
        {
            var attendance =
                await _context.Attendance.FindAsync(id);

            if (attendance == null)
            {
                return NotFound(new
                {
                    message = "Attendance record not found"
                });
            }

            _context.Attendance.Remove(attendance);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Attendance deleted successfully"
            });
        }

        // =========================================
        // FILTER + PAGINATION API
        // =========================================
        [HttpGet("filter")]
        public async Task<IActionResult> FilterAttendance(
            string? search = "",
            DateTime? fromDate = null,
            DateTime? toDate = null,
            int pageNumber = 1,
            int pageSize = 5)
        {
            var query = _context.Attendance.AsQueryable();

            // Search by Status
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x =>
                    x.Status.Contains(search));
            }

            // Date Filter
            if (fromDate.HasValue)
            {
                query = query.Where(x =>
                    x.AttendanceDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(x =>
                    x.AttendanceDate <= toDate.Value);
            }

            // Total Records
            int totalRecords = await query.CountAsync();

            // Pagination
            var data = await query
                .OrderByDescending(x => x.AttendanceDate)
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
