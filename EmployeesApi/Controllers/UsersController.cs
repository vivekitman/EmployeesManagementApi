using EmployeesApi.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace EmployeesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly EmployeeDbContext _context;

        public UsersController(EmployeeDbContext context)
        {
            _context = context;
        }

        // =========================================
        // GET ALL USERS
        // =========================================
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users
                .OrderBy(x => x.Username)
                .ToListAsync();

            return Ok(users);
        }

        // =========================================
        // GET USER BY ID
        // =========================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _context.Users
                .FindAsync(id);

            if (user == null)
            {
                return NotFound(new
                {
                    message = "User not found"
                });
            }

            return Ok(user);
        }

        // =========================================
        // ADD USER
        // =========================================
        [HttpPost]
        public async Task<IActionResult> AddUser(Users user)
        {
            // Username Unique Check
            bool usernameExists = await _context.Users
                .AnyAsync(x =>
                    x.Username.ToLower()
                    == user.Username.ToLower());

            if (usernameExists)
            {
                return BadRequest(new
                {
                    message = "Username already exists"
                });
            }

            // Employee Exists Check
            bool employeeExists = await _context.Employees
                .AnyAsync(x =>
                    x.EmployeeId == user.EmployeeId);

            if (!employeeExists)
            {
                return BadRequest(new
                {
                    message = "Employee does not exist"
                });
            }

            // One Login Per Employee
            bool userExists = await _context.Users
                .AnyAsync(x =>
                    x.EmployeeId == user.EmployeeId);

            if (userExists)
            {
                return BadRequest(new
                {
                    message = "User already created for this employee"
                });
            }

            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "User created successfully",
                data = user
            });
        }

        // =========================================
        // UPDATE USER
        // =========================================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(
            int id,
            Users user)
        {
            if (id != user.UserId)
            {
                return BadRequest(new
                {
                    message = "User ID mismatch"
                });
            }

            var existingUser =
                await _context.Users.FindAsync(id);

            if (existingUser == null)
            {
                return NotFound(new
                {
                    message = "User not found"
                });
            }

            // Username Duplicate Check
            bool usernameExists = await _context.Users
                .AnyAsync(x =>
                    x.Username.ToLower()
                        == user.Username.ToLower()
                    && x.UserId != user.UserId);

            if (usernameExists)
            {
                return BadRequest(new
                {
                    message = "Username already exists"
                });
            }

            // One User Per Employee
            bool employeeExists = await _context.Users
                .AnyAsync(x =>
                    x.EmployeeId == user.EmployeeId
                    && x.UserId != user.UserId);

            if (employeeExists)
            {
                return BadRequest(new
                {
                    message = "Employee already assigned to another user"
                });
            }

            existingUser.Username = user.Username;
            existingUser.PasswordHash = user.PasswordHash;
            existingUser.RoleName = user.RoleName;
            existingUser.EmployeeId = user.EmployeeId;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "User updated successfully"
            });
        }

        // =========================================
        // DELETE USER
        // =========================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound(new
                {
                    message = "User not found"
                });
            }

            _context.Users.Remove(user);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "User deleted successfully"
            });
        }

        // =========================================
        // FILTER + PAGINATION
        // =========================================
        [HttpGet("filter")]
        public async Task<IActionResult> FilterUsers(
            string? search = "",
            string? role = "",
            int pageNumber = 1,
            int pageSize = 5)
        {
            var query = _context.Users.AsQueryable();

            // Search
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x =>
                    x.Username.Contains(search));
            }

            // Role Filter
            if (!string.IsNullOrEmpty(role))
            {
                query = query.Where(x =>
                    x.RoleName == role);
            }

            // Total Records
            int totalRecords = await query.CountAsync();

            // Pagination
            var data = await query
                .OrderBy(x => x.Username)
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
