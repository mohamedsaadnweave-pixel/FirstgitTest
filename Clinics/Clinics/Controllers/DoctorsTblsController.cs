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
    public class DoctorsTblsController : ControllerBase
    {
        private readonly ClinicsContext _context;

        public DoctorsTblsController(ClinicsContext context)
        {
            _context = context;
        }

        // GET: api/DoctorsTbls
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DoctorsTbl>>> GetDoctorsTbl()
        {
            return await _context.DoctorsTbl.ToListAsync();
        }

        // GET: api/DoctorsTbls/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DoctorsTbl>> GetDoctorsTbl(int id)
        {
            var doctorsTbl = await _context.DoctorsTbl.FindAsync(id);

            if (doctorsTbl == null)
            {
                return NotFound();
            }

            return doctorsTbl;
        }

        // PUT: api/DoctorsTbls/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDoctorsTbl(int id, DoctorsTbl doctorsTbl)
        {
            if (id != doctorsTbl.DorId)
            {
                return BadRequest();
            }

            _context.Entry(doctorsTbl).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DoctorsTblExists(id))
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

        // POST: api/DoctorsTbls
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<DoctorsTbl>> PostDoctorsTbl(DoctorsTbl doctorsTbl)
        {
            _context.DoctorsTbl.Add(doctorsTbl);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetDoctorsTbl", new { id = doctorsTbl.DorId }, doctorsTbl);
        }

        // DELETE: api/DoctorsTbls/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDoctorsTbl(int id)
        {
            var doctorsTbl = await _context.DoctorsTbl.FindAsync(id);
            if (doctorsTbl == null)
            {
                return NotFound();
            }

            _context.DoctorsTbl.Remove(doctorsTbl);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool DoctorsTblExists(int id)
        {
            return _context.DoctorsTbl.Any(e => e.DorId == id);
        }
    }
}
