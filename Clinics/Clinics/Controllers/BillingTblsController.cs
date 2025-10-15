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
    public class BillingTblsController : ControllerBase
    {
        private readonly ClinicsContext _context;

        public BillingTblsController(ClinicsContext context)
        {
            _context = context;
        }

        // GET: api/BillingTbls
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BillingTbl>>> GetBillingTbl()
        {
            return await _context.BillingTbl.ToListAsync();
        }

        // GET: api/BillingTbls/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BillingTbl>> GetBillingTbl(int id)
        {
            var billingTbl = await _context.BillingTbl.FindAsync(id);

            if (billingTbl == null)
            {
                return NotFound();
            }

            return billingTbl;
        }

        // PUT: api/BillingTbls/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBillingTbl(int id, BillingTbl billingTbl)
        {
            if (id != billingTbl.BilId)
            {
                return BadRequest();
            }

            _context.Entry(billingTbl).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BillingTblExists(id))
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

        // POST: api/BillingTbls
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<BillingTbl>> PostBillingTbl(BillingTbl billingTbl)
        {
            _context.BillingTbl.Add(billingTbl);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetBillingTbl", new { id = billingTbl.BilId }, billingTbl);
        }

        // DELETE: api/BillingTbls/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBillingTbl(int id)
        {
            var billingTbl = await _context.BillingTbl.FindAsync(id);
            if (billingTbl == null)
            {
                return NotFound();
            }

            _context.BillingTbl.Remove(billingTbl);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool BillingTblExists(int id)
        {
            return _context.BillingTbl.Any(e => e.BilId == id);
        }
    }
}
