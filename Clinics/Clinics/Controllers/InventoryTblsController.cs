using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Clinics.Data;
using Clinics.Models;

namespace Clinics.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryTblsController : ControllerBase
    {
        private readonly ClinicsContext _context;

        public InventoryTblsController(ClinicsContext context)
        {
            _context = context;
        }

        // GET: api/InventoryTbls
        [HttpGet]
        public async Task<ActionResult<IEnumerable<InventoryTbl>>> GetInventoryTbl()
        {
            return await _context.InventoryTbl.ToListAsync();
        }

        // GET: api/InventoryTbls/5
        [HttpGet("{id}")]
        public async Task<ActionResult<InventoryTbl>> GetInventoryTbl(int id)
        {
            var inventoryTbl = await _context.InventoryTbl.FindAsync(id);

            if (inventoryTbl == null)
            {
                return NotFound();
            }

            return inventoryTbl;
        }

        // PUT: api/InventoryTbls/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutInventoryTbl(int id, InventoryTbl inventoryTbl)
        {
            if (id != inventoryTbl.ItemId)
            {
                return BadRequest();
            }

            _context.Entry(inventoryTbl).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InventoryTblExists(id))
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

        // POST: api/InventoryTbls
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<InventoryTbl>> PostInventoryTbl(InventoryTbl inventoryTbl)
        {
            _context.InventoryTbl.Add(inventoryTbl);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetInventoryTbl", new { id = inventoryTbl.ItemId }, inventoryTbl);
        }

        // DELETE: api/InventoryTbls/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInventoryTbl(int id)
        {
            var inventoryTbl = await _context.InventoryTbl.FindAsync(id);
            if (inventoryTbl == null)
            {
                return NotFound();
            }

            _context.InventoryTbl.Remove(inventoryTbl);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool InventoryTblExists(int id)
        {
            return _context.InventoryTbl.Any(e => e.ItemId == id);
        }
    }
}
