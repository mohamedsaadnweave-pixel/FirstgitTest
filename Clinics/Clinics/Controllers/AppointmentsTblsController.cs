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
    public class AppointmentsTblsController : ControllerBase
    {
        private readonly ClinicsContext _context;

        public AppointmentsTblsController(ClinicsContext context)
        {
            _context = context;
        }

        // GET: api/AppointmentsTbls
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AppointmentsTbl>>> GetAppointmentsTbl()
        {
            return await _context.AppointmentsTbl.ToListAsync();
        }

        // GET: api/AppointmentsTbls/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AppointmentsTbl>> GetAppointmentsTbl(int id)
        {
            var appointmentsTbl = await _context.AppointmentsTbl.FindAsync(id);

            if (appointmentsTbl == null)
            {
                return NotFound();
            }

            return appointmentsTbl;
        }

        // PUT: api/AppointmentsTbls/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAppointmentsTbl(int id, AppointmentsTbl appointmentsTbl)
        {
            if (id != appointmentsTbl.AppoId)
            {
                return BadRequest();
            }

            _context.Entry(appointmentsTbl).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AppointmentsTblExists(id))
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

        // POST: api/AppointmentsTbls
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<AppointmentsTbl>> PostAppointmentsTbl(AppointmentsTbl appointmentsTbl)
        {
            _context.AppointmentsTbl.Add(appointmentsTbl);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetAppointmentsTbl", new { id = appointmentsTbl.AppoId }, appointmentsTbl);
        }

        // DELETE: api/AppointmentsTbls/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAppointmentsTbl(int id)
        {
            var appointmentsTbl = await _context.AppointmentsTbl.FindAsync(id);
            if (appointmentsTbl == null)
            {
                return NotFound();
            }

            _context.AppointmentsTbl.Remove(appointmentsTbl);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AppointmentsTblExists(int id)
        {
            return _context.AppointmentsTbl.Any(e => e.AppoId == id);
        }
    }
}
