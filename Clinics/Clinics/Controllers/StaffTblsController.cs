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
    public class StaffTblsController : ControllerBase
    {
        private readonly ClinicsContext _context;

        public StaffTblsController(ClinicsContext context)
        {
            _context = context;
        }

        // GET: api/StaffTbls
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StaffTbl>>> GetStaffTbl()
        {
            return await _context.StaffTbl.ToListAsync();
        }

        // GET: api/StaffTbls/5
        [HttpGet("{id}")]
        public async Task<ActionResult<StaffTbl>> GetStaffTbl(int id)
        {
            var staffTbl = await _context.StaffTbl.FindAsync(id);

            if (staffTbl == null)
            {
                return NotFound();
            }

            return staffTbl;
        }

        // PUT: api/StaffTbls/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStaffTbl(int id, StaffTbl staffTbl)
        {
            if (id != staffTbl.StafId)
            {
                return BadRequest();
            }

            _context.Entry(staffTbl).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StaffTblExists(id))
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

        // POST: api/StaffTbls
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<StaffTbl>> PostStaffTbl(StaffTbl staffTbl)
        {
            _context.StaffTbl.Add(staffTbl);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetStaffTbl", new { id = staffTbl.StafId }, staffTbl);
        }

        // DELETE: api/StaffTbls/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStaffTbl(int id)
        {
            var staffTbl = await _context.StaffTbl.FindAsync(id);
            if (staffTbl == null)
            {
                return NotFound();
            }

            _context.StaffTbl.Remove(staffTbl);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool StaffTblExists(int id)
        {
            return _context.StaffTbl.Any(e => e.StafId == id);
        }
    }
}
