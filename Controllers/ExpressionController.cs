using ExpressionApp.Data;

using ExpressionApp.Models;
using ExpressionApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpressionApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExpressionController : ControllerBase
    {
        private readonly ExpressionService _service;
        private readonly AppDbContext _context;

        // Constructor Dependency Injection
        public ExpressionController(ExpressionService service, AppDbContext context)
        {
            _service = service;
            _context = context;
        }

        // POST: api/expression/solve
        [HttpPost("solve")]
        public async Task<IActionResult> Solve([FromBody] ExpressionRequest request)
        {
            try
            {
                // Validate input
                if (request == null || string.IsNullOrEmpty(request.Expression))
                {
                    return BadRequest("Invalid input");
                }

                // Call service (IMPORTANT: await)
                var result = await _service.Calculate(
                    request.Expression,
                    request.A,
                    request.B,
                    request.C
                );

                // Save to DB
                var data = new ExpressionResult
                {
                    Expression = request.Expression,
                    A = request.A,
                    B = request.B,
                    C = request.C,
                    Result = result,
                    UserId = "test-user",
                    CreatedAt = DateTime.UtcNow
                };

                _context.Results.Add(data);
                _context.SaveChanges();

                // Return response
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error: " + ex.Message);
            }
        }

        // GET: api/expression/history
        [HttpGet("history")]
        public IActionResult GetHistory()
        {
            var data = _context.Results
                .OrderByDescending(x => x.CreatedAt)
                .ToList();

            return Ok(data);
        }
    }
}