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
    public class WorkSessionController : ControllerBase
    {
        private readonly MachineAccountingContext _context;

        public WorkSessionController(MachineAccountingContext context)
        {
            _context = context;
        }

        // GET: api/WorkSession
        [HttpGet]
        public async Task<ActionResult<IEnumerable<WorkSession>>> GetWorkSessions()
        {
            return await _context.WorkSessions.ToListAsync();
        }

        // GET: api/WorkSession/5
        [HttpGet("{id}")]
        public async Task<ActionResult<WorkSession>> GetWorkSession(int id)
        {
            var workSession = await _context.WorkSessions.FindAsync(id);

            if (workSession == null)
            {
                return NotFound();
            }

            return workSession;
        }
        // GET: api/WorkSession/5
        [HttpGet("/tasks/{id}")]
        public  async Task<ActionResult<IEnumerable<WorkSession>>> GetWorkSessionTask(int id)
        {
            return await _context.WorkSessions.Where(c => c.TaskId == id).ToListAsync();
        }

        // PUT: api/WorkSession/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutWorkSession(int id, WorkSession workSession)
        {
            if (id != workSession.Id)
            {
                return BadRequest();
            }

            _context.Entry(workSession).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!WorkSessionExists(id))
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

        // POST: api/WorkSession
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<WorkSession>> PostWorkSession(WorkSession workSession)
        {
            _context.WorkSessions.Add(workSession);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetWorkSession", new { id = workSession.Id }, workSession);
        }

        // DELETE: api/WorkSession/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorkSession(int id)
        {
            var workSession = await _context.WorkSessions.FindAsync(id);
            if (workSession == null)
            {
                return NotFound();
            }

            _context.WorkSessions.Remove(workSession);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool WorkSessionExists(int id)
        {
            return _context.WorkSessions.Any(e => e.Id == id);
        }
    }
}
