using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RemontBackground.Data;
using RemontShared.Models;

namespace RemontBackground.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EquipmentController : Controller
    {
        private AppDataContext _context;
        public EquipmentController(AppDataContext context)
        {
            _context = context;
        }

        [HttpGet("getRoles")]
        public async Task<ActionResult<List<Role>>> GetAllRoles()
        {
            try
            {
                var list = await (from r in _context.Roles select r).ToListAsync();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500);
            }
        }
    }
}
