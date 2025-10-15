using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stock.Models;

namespace Stock.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MsItemCard : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MsItemCard>>> GetMsItemCard()
        {
            
            return Ok(new[] { new MsItemCard() });
        }
    }
}
// GET: api/MsCustomerCategories
//[HttpGet]
//public async Task<ActionResult<IEnumerable<MsCustomerCategory>>> GetMsCustomerCategory()
//{
//    return await _context.MsCustomerCategory.ToListAsync();
//}
