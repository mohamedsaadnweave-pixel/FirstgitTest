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
    public class InsuranceTblsController : ControllerBase
    {
        private readonly ClinicsContext _context;

        public InsuranceTblsController(ClinicsContext context)
        {
            _context = context;
        }

        // GET: api/InsuranceTbls
        [HttpGet]
        public async Task<ActionResult<IEnumerable<InsuranceTbl>>> GetInsuranceTbl()
        {
            return await _context.InsuranceTbl.ToListAsync();
        }

        // GET: api/InsuranceTbls/5
        [HttpGet("{id}")]
        public async Task<ActionResult<InsuranceTbl>> GetInsuranceTbl(int id)
        {
            var insuranceTbl = await _context.InsuranceTbl.FindAsync(id);

            if (insuranceTbl == null)
            {
                return NotFound();
            }

            return insuranceTbl;
        }

        // PUT: api/InsuranceTbls/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutInsuranceTbl(int id, InsuranceTbl insuranceTbl)
        {
            if (id != insuranceTbl.InsId)
            {
                return BadRequest();
            }

            _context.Entry(insuranceTbl).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InsuranceTblExists(id))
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

        // POST: api/InsuranceTbls
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<InsuranceTbl>> PostInsuranceTbl(InsuranceTbl insuranceTbl)
        {
            _context.InsuranceTbl.Add(insuranceTbl);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetInsuranceTbl", new { id = insuranceTbl.InsId }, insuranceTbl);
        }

        // DELETE: api/InsuranceTbls/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInsuranceTbl(int id)
        {
            var insuranceTbl = await _context.InsuranceTbl.FindAsync(id);
            if (insuranceTbl == null)
            {
                return NotFound();
            }

            _context.InsuranceTbl.Remove(insuranceTbl);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool InsuranceTblExists(int id)
        {
            return _context.InsuranceTbl.Any(e => e.InsId == id);
        }
    }
}
