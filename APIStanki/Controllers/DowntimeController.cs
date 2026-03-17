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
    public class DowntimeController : ControllerBase
    {
        private readonly MachineAccountingContext _context;

        public DowntimeController(MachineAccountingContext context)
        {
            _context = context;
        }

        // GET: api/Downtime
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Downtime>>> GetDowntimes()
        {
            return await _context.Downtimes.ToListAsync();
        }

        // GET: api/WorkSession/5
        [HttpGet("/WorkSession/{id}")]
        public async Task<ActionResult<IEnumerable<Downtime>>> GetWorkSessionTask(int id)
        {
            return await _context.Downtimes.Where(c => c.SessionId == id).ToListAsync();
        }

        // GET: api/Downtime/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Downtime>> GetDowntime(int id)
        {
            var downtime = await _context.Downtimes.FindAsync(id);

            if (downtime == null)
            {
                return NotFound();
            }

            return downtime;
        }

        // PUT: api/Downtime/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDowntime(int id, Downtime downtime)
        {
            if (id != downtime.Id)
            {
                return BadRequest();
            }

            _context.Entry(downtime).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DowntimeExists(id))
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

        // POST: api/Downtime
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Downtime>> PostDowntime(Downtime downtime)
        {
            _context.Downtimes.Add(downtime);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetDowntime", new { id = downtime.Id }, downtime);
        }

        // DELETE: api/Downtime/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDowntime(int id)
        {
            var downtime = await _context.Downtimes.FindAsync(id);
            if (downtime == null)
            {
                return NotFound();
            }

            _context.Downtimes.Remove(downtime);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool DowntimeExists(int id)
        {
            return _context.Downtimes.Any(e => e.Id == id);
        }
    }
}
