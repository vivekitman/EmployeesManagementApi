using EmployeesApi.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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

        [HttpGet("GetAllDepartment")]
        public IActionResult GetDepartments()
        {
            var departList = _context.Roles.ToList();
            return Ok(departList);
        }
    }
}
