using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TekitSystem.Data;
using TekitSystem.Models;

namespace TicketSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicetsSystemController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TicetsSystemController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/TicetsSystem
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ticet>>> GetTickets()
        {
            return await _context.Tickets.ToListAsync();
        }

        // GET: api/TicetsSystem/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Ticet>> GetTicet(int id)
        {
            var ticet = await _context.Tickets.FindAsync(id);

            if (ticet == null)
            {
                return NotFound();
            }

            return ticet;
        }

        // PUT: api/TicetsSystem/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTicet(int id, Ticet ticet)
        {
            if (id != ticet.Id)
            {
                return BadRequest();
            }

            _context.Entry(ticet).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TicetExists(id))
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

        // POST: api/TicetsSystem
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Ticet>> PostTicet(Ticet ticet)
        {
            _context.Tickets.Add(ticet);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTicet", new { id = ticet.Id }, ticet);
        }

        // DELETE: api/TicetsSystem/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTicet(int id)
        {
            var ticet = await _context.Tickets.FindAsync(id);
            if (ticet == null)
            {
                return NotFound();
            }

            _context.Tickets.Remove(ticet);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TicetExists(int id)
        {
            return _context.Tickets.Any(e => e.Id == id);
        }
    }
}
