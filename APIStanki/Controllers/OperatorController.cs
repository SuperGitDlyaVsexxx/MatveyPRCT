using APIStanki.Models;
using APIStanki.Models.NewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace APIStanki.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OperatorController : ControllerBase
    {
        private readonly MachineAccountingContext _context;

        public OperatorController(MachineAccountingContext context)
        {
            _context = context;
        }

        // GET: api/Operator
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Operator>>> GetOperators()
        {
            return await _context.Operators.ToListAsync();
        }

        // GET: api/Operator/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Operator>> GetOperator(int id)
        {
            var @operator = await _context.Operators.FindAsync(id);

            if (@operator == null)
            {
                return NotFound();
            }

            return @operator;
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            if (string.IsNullOrEmpty(model.Login) || string.IsNullOrEmpty(model.Password))
                return BadRequest("Логин и пароль обязательны");

            // Поиск пользователя по логину
            var operatorUser = await _context.Operators
                .Include(c=>c.Post)
                .FirstOrDefaultAsync(o => o.Login == model.Login);

            // Проверка существования пользователя
            if (operatorUser == null)
                return Unauthorized("Пользователь не найден");

            // Проверка пароля (в продакшене используйте BCrypt!)
            if (operatorUser.Password != model.Password)
                return Unauthorized("Неверный пароль");

            return Ok(new
            {
                Success = true,
                Message = "Авторизация успешна",
                User = operatorUser
            });
        }


        // PUT: api/Operator/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOperator(int id, Operator @operator)
        {
            if (id != @operator.Id)
            {
                return BadRequest();
            }

            _context.Entry(@operator).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OperatorExists(id))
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

        // POST: api/Operator
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Operator>> PostOperator(Operator @operator)
        {
            _context.Operators.Add(@operator);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetOperator", new { id = @operator.Id }, @operator);
        }

        // DELETE: api/Operator/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOperator(int id)
        {
            var @operator = await _context.Operators.FindAsync(id);
            if (@operator == null)
            {
                return NotFound();
            }

            _context.Operators.Remove(@operator);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool OperatorExists(int id)
        {
            return _context.Operators.Any(e => e.Id == id);
        }
    }
}
