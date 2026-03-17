using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using APIStanki.Models;

namespace APIStanki.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DefectController : ControllerBase
    {
        private readonly MachineAccountingContext _context;

        public DefectController(MachineAccountingContext context)
        {
            _context = context;
        }

        // GET: api/Defect
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Defect>>> GetDefects()
        {
            return await _context.Defects.ToListAsync();
        }

        // GET: api/Defect/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Defect>> GetDefect(int id)
        {
            var defect = await _context.Defects.FindAsync(id);

            if (defect == null)
            {
                return NotFound();
            }

            return defect;
        }

        // GET: api/Defect/5
        [HttpGet("{id}/repairs")]
        public async Task<ActionResult<List<Repair>>> GetDefectRepairs(int id)
        {
            var defect = await _context.Repairs.Include(c=>c.Defects).Include(c=>c.RepairType).Include(c => c.Technician).Include(c => c.Status).Where(c=>c.DefectsId==id).ToListAsync();

            if (defect == null)
            {
                return NotFound();
            }

            return defect;
        }

        // PUT: api/Defect/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDefect(int id, Defect defect)
        {
            if (id != defect.Id)
            {
                return BadRequest();
            }

            _context.Entry(defect).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DefectExists(id))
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

        // POST: api/Defect
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Defect>> PostDefect(Defect defect)
        {
            _context.Defects.Add(defect);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetDefect", new { id = defect.Id }, defect);
        }

        // DELETE: api/Defect/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDefect(int id)
        {
            var defect = await _context.Defects.FindAsync(id);
            if (defect == null)
            {
                return NotFound();
            }

            _context.Defects.Remove(defect);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool DefectExists(int id)
        {
            return _context.Defects.Any(e => e.Id == id);
        }
    }
}
