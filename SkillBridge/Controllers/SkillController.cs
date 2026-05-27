using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;
using SkillBridge.Models;

namespace SkillBridge.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class SkillController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SkillController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET ALL SKILLS

        [HttpGet]

        public async Task<ActionResult<List<Skill>>>
            GetSkills()
        {
            return await _context.Skills
                .OrderByDescending(s => s.Id)
                .ToListAsync();
        }

        // ADD SKILL

        [HttpPost]

        public async Task<ActionResult<Skill>>
            AddSkill([FromBody] Skill skill)
        {
            _context.Skills.Add(skill);

            await _context.SaveChangesAsync();

            return Ok(skill);
        }

        // DELETE SKILL

        [HttpDelete("{id}")]

        public async Task<IActionResult>
            DeleteSkill(int id)
        {
            var skill =
                await _context.Skills.FindAsync(id);

            if (skill == null)
            {
                return NotFound();
            }

            _context.Skills.Remove(skill);

            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}