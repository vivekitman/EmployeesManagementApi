using EmployeesApi.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace EmployeesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly EmployeeDbContext _context;

        public AuthController(EmployeeDbContext context)
        {
            _context = context;
        }

        // =========================================
        // LOGIN API
        // =========================================
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            string username,
            string password)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.Username == username &&
                    x.PasswordHash == password);

            if (user == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid username or password"
                });
            }

            return Ok(new
            {
                message = "Login successful",
                data = user
            });
        }
    }
}
