using Microsoft.AspNetCore.Mvc;
using SkillBridge.Data;
using SkillBridge.Models;

namespace SkillBridge.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SkillController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SkillController(ApplicationDbContext context)
        {
            _context = context;
        }

        // CREATE SKILL
        [HttpPost("add")]
        public async Task<IActionResult> AddSkill(Skill skill)
        {
            _context.Skills.Add(skill);

            await _context.SaveChangesAsync();

            return Ok(skill);
        }

        // GET ALL SKILLS
        [HttpGet("get")]
        public IActionResult GetSkills()
        {
            var skills = _context.Skills.ToList();

            return Ok(skills);
        }

        // GET SKILL BY ID
        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetSkillById(int id)
        {
            var skill = await _context.Skills.FindAsync(id);

            if (skill == null)
            {
                return NotFound();
            }

            return Ok(skill);
        }

        // UPDATE SKILL
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateSkill(int id, Skill updatedSkill)
        {
            var skill = await _context.Skills.FindAsync(id);

            if (skill == null)
            {
                return NotFound();
            }

            skill.SkillName = updatedSkill.SkillName;
            skill.Description = updatedSkill.Description;

            await _context.SaveChangesAsync();

            return Ok(skill);
        }

        // DELETE SKILL
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteSkill(int id)
        {
            var skill = await _context.Skills.FindAsync(id);

            if (skill == null)
            {
                return NotFound();
            }

            _context.Skills.Remove(skill);

            await _context.SaveChangesAsync();

            return Ok("Skill Deleted Successfully");
        }
    }
}