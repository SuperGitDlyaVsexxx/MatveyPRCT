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
    public class OeeReportController : ControllerBase
    {
        private readonly MachineAccountingContext _context;

        public OeeReportController(MachineAccountingContext context)
        {
            _context = context;
        }

        // GET: api/OeeReport
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OeeReport>>> GetOeeReports()
        {
            return await _context.OeeReports.ToListAsync();
        }

        // GET: api/OeeReport/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OeeReport>> GetOeeReport(int id)
        {
            var oeeReport = await _context.OeeReports.FindAsync(id);

            if (oeeReport == null)
            {
                return NotFound();
            }

            return oeeReport;
        }

        // PUT: api/OeeReport/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOeeReport(int id, OeeReport oeeReport)
        {
            if (id != oeeReport.Id)
            {
                return BadRequest();
            }

            _context.Entry(oeeReport).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OeeReportExists(id))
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

        // POST: api/OeeReport
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<OeeReport>> PostOeeReport(OeeReport oeeReport)
        {
            _context.OeeReports.Add(oeeReport);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetOeeReport", new { id = oeeReport.Id }, oeeReport);
        }

        // DELETE: api/OeeReport/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOeeReport(int id)
        {
            var oeeReport = await _context.OeeReports.FindAsync(id);
            if (oeeReport == null)
            {
                return NotFound();
            }

            _context.OeeReports.Remove(oeeReport);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool OeeReportExists(int id)
        {
            return _context.OeeReports.Any(e => e.Id == id);
        }
    }
}
