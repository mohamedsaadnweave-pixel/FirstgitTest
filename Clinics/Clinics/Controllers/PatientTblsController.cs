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
    public class PatientTblsController : ControllerBase
    {
        private readonly ClinicsContext _context;

        public PatientTblsController(ClinicsContext context)
        {
            _context = context;
        }

        // GET: api/PatientTbls
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PatientTbl>>> GetPatientTbl()
        {
            return await _context.PatientTbl.ToListAsync();
        }

        // GET: api/PatientTbls/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PatientTbl>> GetPatientTbl(int id)
        {
            var patientTbl = await _context.PatientTbl.FindAsync(id);

            if (patientTbl == null)
            {
                return NotFound();
            }

            return patientTbl;
        }

        // PUT: api/PatientTbls/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPatientTbl(int id, PatientTbl patientTbl)
        {
            if (id != patientTbl.PatId)
            {
                return BadRequest();
            }

            _context.Entry(patientTbl).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PatientTblExists(id))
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

        // POST: api/PatientTbls
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<PatientTbl>> PostPatientTbl(PatientTbl patientTbl)
        {
            _context.PatientTbl.Add(patientTbl);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPatientTbl", new { id = patientTbl.PatId }, patientTbl);
        }

        // DELETE: api/PatientTbls/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePatientTbl(int id)
        {
            var patientTbl = await _context.PatientTbl.FindAsync(id);
            if (patientTbl == null)
            {
                return NotFound();
            }

            _context.PatientTbl.Remove(patientTbl);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PatientTblExists(int id)
        {
            return _context.PatientTbl.Any(e => e.PatId == id);
        }
    }
}
