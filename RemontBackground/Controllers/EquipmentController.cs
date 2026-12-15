using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RemontBackground.Data;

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

        [HttpGet("getAllEquip")]
        public async Task<ActionResult<List<string>>> GetAllEquipments()
        {
            return new List<string>();
        }
    }
}
