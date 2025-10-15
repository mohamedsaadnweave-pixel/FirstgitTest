using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperHeroAPI.Data;
using SuperHeroAPI.Models;

namespace SuperHeroAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuperHController : ControllerBase
    {
        private readonly SuperHeroAPIContext _context;

        public SuperHController(SuperHeroAPIContext context)
        {
            _context = context;
        }

        // GET: api/SuperH
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SuperH>>> GetSuperH()
        {
            return await _context.SuperH.ToListAsync();
        }

        // GET: api/SuperH/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SuperH>> GetSuperH(int id)
        {
            var superH = await _context.SuperH.FindAsync(id);

            if (superH == null)
            {
                return NotFound();
            }

            return superH;
        }

        // PUT: api/SuperH/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSuperH(int id, SuperH superH)
        {
            if (id != superH.Id)
            {
                return BadRequest();
            }

            _context.Entry(superH).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SuperHExists(id))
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

        // POST: api/SuperH
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<SuperH>> PostSuperH(SuperH superH)
        {
            _context.SuperH.Add(superH);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetSuperH", new { id = superH.Id }, superH);
        }

        // DELETE: api/SuperH/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSuperH(int id)
        {
            var superH = await _context.SuperH.FindAsync(id);
            if (superH == null)
            {
                return NotFound();
            }

            _context.SuperH.Remove(superH);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool SuperHExists(int id)
        {
            return _context.SuperH.Any(e => e.Id == id);
        }
    }
}
