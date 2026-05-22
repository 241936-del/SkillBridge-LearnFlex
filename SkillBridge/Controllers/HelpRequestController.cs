using Microsoft.AspNetCore.Mvc;
using SkillBridge.Data;
using SkillBridge.Models;

namespace SkillBridge.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HelpRequestController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public HelpRequestController(ApplicationDbContext context)
        {
            _context = context;
        }

        // CREATE HELP REQUEST
        [HttpPost("send")]
        public async Task<IActionResult> SendRequest([FromBody] HelpRequest request)
        {
            if (request == null)
            {
                return BadRequest();
            }

            _context.HelpRequests.Add(request);

            await _context.SaveChangesAsync();

            return Ok(request);
        }
        // GET ALL REQUESTS
        [HttpGet("get")]
        public IActionResult GetRequests()
        {
            var requests = _context.HelpRequests.ToList();

            return Ok(requests);
        }

        // GET REQUEST BY ID
        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetRequestById(int id)
        {
            var request = await _context.HelpRequests.FindAsync(id);

            if (request == null)
            {
                return NotFound();
            }

            return Ok(request);
        }

        // UPDATE REQUEST STATUS
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateRequest(int id, HelpRequest updatedRequest)
        {
            var request = await _context.HelpRequests.FindAsync(id);

            if (request == null)
            {
                return NotFound();
            }

            request.LearnerName = updatedRequest.LearnerName;
            request.SkillRequired = updatedRequest.SkillRequired;
            request.Message = updatedRequest.Message;
            request.Status = updatedRequest.Status;

            await _context.SaveChangesAsync();

            return Ok(request);
        }

        // DELETE REQUEST
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteRequest(int id)
        {
            var request = await _context.HelpRequests.FindAsync(id);

            if (request == null)
            {
                return NotFound();
            }

            _context.HelpRequests.Remove(request);

            await _context.SaveChangesAsync();

            return Ok("Request Deleted Successfully");
        }
    }
}