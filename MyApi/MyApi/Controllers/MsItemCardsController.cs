using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApi.Data;
using MyApi.Models;

namespace MyApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MsItemCardsController : ControllerBase
    {
        private readonly MyApiDbContext _context;

        public MsItemCardsController(MyApiDbContext context)
        {
            _context = context;
        }

        // GET: api/MsItemCards
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MsItemCard>>> GetItems()
        {
            return await _context.Items.ToListAsync();
        }

        // GET: api/MsItemCards/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MsItemCard>> GetMsItemCard(int id)
        {
            var msItemCard = await _context.Items.FindAsync(id);

            if (msItemCard == null)
            {
                return NotFound();
            }

            return msItemCard;
        }

        // PUT: api/MsItemCards/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMsItemCard(int id, MsItemCard msItemCard)
        {
            if (id != msItemCard.Id)
            {
                return BadRequest();
            }

            _context.Entry(msItemCard).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MsItemCardExists(id))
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

        // POST: api/MsItemCards
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<MsItemCard>> PostMsItemCard(MsItemCard msItemCard)
        {
            _context.Items.Add(msItemCard);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetMsItemCard", new { id = msItemCard.Id }, msItemCard);
        }

        // DELETE: api/MsItemCards/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMsItemCard(int id)
        {
            var msItemCard = await _context.Items.FindAsync(id);
            if (msItemCard == null)
            {
                return NotFound();
            }

            _context.Items.Remove(msItemCard);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool MsItemCardExists(int id)
        {
            return _context.Items.Any(e => e.Id == id);
        }
    }
}
