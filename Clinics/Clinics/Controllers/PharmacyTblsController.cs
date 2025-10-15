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
    public class PharmacyTblsController : ControllerBase
    {
        private readonly ClinicsContext _context;

        public PharmacyTblsController(ClinicsContext context)
        {
            _context = context;
        }

        // GET: api/PharmacyTbls
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PharmacyTbl>>> GetPharmacyTbl()
        {
            return await _context.PharmacyTbl.ToListAsync();
        }

        // GET: api/PharmacyTbls/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PharmacyTbl>> GetPharmacyTbl(int id)
        {
            var pharmacyTbl = await _context.PharmacyTbl.FindAsync(id);

            if (pharmacyTbl == null)
            {
                return NotFound();
            }

            return pharmacyTbl;
        }

        // PUT: api/PharmacyTbls/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPharmacyTbl(int id, PharmacyTbl pharmacyTbl)
        {
            if (id != pharmacyTbl.MedicionId)
            {
                return BadRequest();
            }

            _context.Entry(pharmacyTbl).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PharmacyTblExists(id))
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

        // POST: api/PharmacyTbls
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<PharmacyTbl>> PostPharmacyTbl(PharmacyTbl pharmacyTbl)
        {
            _context.PharmacyTbl.Add(pharmacyTbl);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPharmacyTbl", new { id = pharmacyTbl.MedicionId }, pharmacyTbl);
        }

        // DELETE: api/PharmacyTbls/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePharmacyTbl(int id)
        {
            var pharmacyTbl = await _context.PharmacyTbl.FindAsync(id);
            if (pharmacyTbl == null)
            {
                return NotFound();
            }

            _context.PharmacyTbl.Remove(pharmacyTbl);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PharmacyTblExists(int id)
        {
            return _context.PharmacyTbl.Any(e => e.MedicionId == id);
        }
    }
}
