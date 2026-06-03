using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Compliance_Hub.api.Data;
using System.Threading.Tasks;
using System.Linq;

namespace Compliance_Hub.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DepartmentsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetDepartments()
        {
            var departments = await _context.Departments
                .OrderBy(d => d.Name)
                .Select(d => new { id = d.Id, name = d.Name })
                .ToListAsync();

            return Ok(departments);
        }
    }
}
