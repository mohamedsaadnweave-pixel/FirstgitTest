using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stock.Data;
using Stock.Models;

namespace Stock.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MsCustomerCategoriesController : ControllerBase
    {
        private readonly Elsaderp42024Context _context;

        public MsCustomerCategoriesController(Elsaderp42024Context context)
        {
            _context = context;
        }

        // GET: api/MsCustomerCategories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MsCustomerCategory>>> GetMsCustomerCategory()
        {
            return await _context.MsCustomerCategory.ToListAsync();
        }

        // GET: api/MsCustomerCategories/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MsCustomerCategory>> GetMsCustomerCategory(int id)
        {
            var msCustomerCategory = await _context.MsCustomerCategory.FindAsync(id);

            if (msCustomerCategory == null)
            {
                return NotFound();
            }

            return msCustomerCategory;
        }

        // PUT: api/MsCustomerCategories/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMsCustomerCategory(int id, MsCustomerCategory msCustomerCategory)
        {
            if (id != msCustomerCategory.CustomerCatId)
            {
                return BadRequest();
            }

            _context.Entry(msCustomerCategory).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MsCustomerCategoryExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/MsCustomerCategories
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<MsCustomerCategory>> PostMsCustomerCategory(MsCustomerCategory msCustomerCategory)
        {
            _context.MsCustomerCategory.Add(msCustomerCategory);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetMsCustomerCategory", new { id = msCustomerCategory.CustomerCatId }, msCustomerCategory);
        }

        // DELETE: api/MsCustomerCategories/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMsCustomerCategory(int id)
        {
            var msCustomerCategory = await _context.MsCustomerCategory.FindAsync(id);
            if (msCustomerCategory == null)
            {
                return NotFound();
            }

            _context.MsCustomerCategory.Remove(msCustomerCategory);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool MsCustomerCategoryExists(int id)
        {
            return _context.MsCustomerCategory.Any(e => e.CustomerCatId == id);
        }
    }
}
