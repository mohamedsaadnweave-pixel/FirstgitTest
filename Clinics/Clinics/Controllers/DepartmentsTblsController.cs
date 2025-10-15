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
    public class DepartmentsTblsController : ControllerBase
    {
        private readonly ClinicsContext _context;

        public DepartmentsTblsController(ClinicsContext context)
        {
            _context = context;
        }

        // GET: api/DepartmentsTbls
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DepartmentsTbl>>> GetDepartmentsTbl()
        {
            return await _context.DepartmentsTbl.ToListAsync();
        }

        // GET: api/DepartmentsTbls/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DepartmentsTbl>> GetDepartmentsTbl(int id)
        {
            var departmentsTbl = await _context.DepartmentsTbl.FindAsync(id);

            if (departmentsTbl == null)
            {
                return NotFound();
            }

            return departmentsTbl;
        }

        // PUT: api/DepartmentsTbls/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDepartmentsTbl(int id, DepartmentsTbl departmentsTbl)
        {
            if (id != departmentsTbl.DepId)
            {
                return BadRequest();
            }

            _context.Entry(departmentsTbl).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DepartmentsTblExists(id))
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

        // POST: api/DepartmentsTbls
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<DepartmentsTbl>> PostDepartmentsTbl(DepartmentsTbl departmentsTbl)
        {
            _context.DepartmentsTbl.Add(departmentsTbl);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetDepartmentsTbl", new { id = departmentsTbl.DepId }, departmentsTbl);
        }

        // DELETE: api/DepartmentsTbls/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartmentsTbl(int id)
        {
            var departmentsTbl = await _context.DepartmentsTbl.FindAsync(id);
            if (departmentsTbl == null)
            {
                return NotFound();
            }

            _context.DepartmentsTbl.Remove(departmentsTbl);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool DepartmentsTblExists(int id)
        {
            return _context.DepartmentsTbl.Any(e => e.DepId == id);
        }
    }
}
