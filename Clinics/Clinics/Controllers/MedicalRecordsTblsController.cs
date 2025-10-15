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
    public class MedicalRecordsTblsController : ControllerBase
    {
        private readonly ClinicsContext _context;

        public MedicalRecordsTblsController(ClinicsContext context)
        {
            _context = context;
        }

        // GET: api/MedicalRecordsTbls
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MedicalRecordsTbl>>> GetMedicalRecordsTbl()
        {
            return await _context.MedicalRecordsTbl.ToListAsync();
        }

        // GET: api/MedicalRecordsTbls/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MedicalRecordsTbl>> GetMedicalRecordsTbl(int id)
        {
            var medicalRecordsTbl = await _context.MedicalRecordsTbl.FindAsync(id);

            if (medicalRecordsTbl == null)
            {
                return NotFound();
            }

            return medicalRecordsTbl;
        }

        // PUT: api/MedicalRecordsTbls/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMedicalRecordsTbl(int id, MedicalRecordsTbl medicalRecordsTbl)
        {
            if (id != medicalRecordsTbl.MedReId)
            {
                return BadRequest();
            }

            _context.Entry(medicalRecordsTbl).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MedicalRecordsTblExists(id))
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

        // POST: api/MedicalRecordsTbls
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<MedicalRecordsTbl>> PostMedicalRecordsTbl(MedicalRecordsTbl medicalRecordsTbl)
        {
            _context.MedicalRecordsTbl.Add(medicalRecordsTbl);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetMedicalRecordsTbl", new { id = medicalRecordsTbl.MedReId }, medicalRecordsTbl);
        }

        // DELETE: api/MedicalRecordsTbls/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMedicalRecordsTbl(int id)
        {
            var medicalRecordsTbl = await _context.MedicalRecordsTbl.FindAsync(id);
            if (medicalRecordsTbl == null)
            {
                return NotFound();
            }

            _context.MedicalRecordsTbl.Remove(medicalRecordsTbl);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool MedicalRecordsTblExists(int id)
        {
            return _context.MedicalRecordsTbl.Any(e => e.MedReId == id);
        }
    }
}
