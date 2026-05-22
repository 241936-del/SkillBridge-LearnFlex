using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;
using SkillBridge.Models;

namespace SkillBridge.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET ALL STUDENTS (With Linked Skills)
        [HttpGet]
        public async Task<ActionResult<List<Student>>> GetStudents()
        {
            return await _context.Students
                .Include(s => s.StudentSkills)
                .ThenInclude(ss => ss.Skill)
                .OrderByDescending(s => s.Id)
                .ToListAsync();
        }

        // GET STUDENT BY ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetStudentById(int id)
        {
            var student = await _context.Students
                .Include(s => s.StudentSkills)
                .ThenInclude(ss => ss.Skill)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
            {
                return NotFound();
            }

            return Ok(student);
        }

        // ADD STUDENT (Many-to-Many Relationship Fixed)
        [HttpPost]
        public async Task<ActionResult<Student>> AddStudent([FromBody] Student student)
        {
            // FIX: Clear validation errors for nested properties
            ModelState.Clear();

            if (student == null)
            {
                return BadRequest();
            }

            // 1. Temporary taur par skills ki list save karke object se remove karein
            var incomingSkills = student.StudentSkills?.ToList() ?? new List<StudentSkill>();
            student.StudentSkills = new List<StudentSkill>();

            // 2. Pehle student record create karein taake identity id generate ho sake
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            // 3. Ab loop chala kar check karein aur safe bridge entries insert karein
            foreach (var sSkill in incomingSkills)
            {
                var skillExists = await _context.Skills.AnyAsync(x => x.Id == sSkill.SkillId);
                if (skillExists)
                {
                    var newLink = new StudentSkill
                    {
                        StudentId = student.Id,
                        SkillId = sSkill.SkillId
                    };
                    _context.StudentSkills.Add(newLink);
                }
            }

            // 4. Final relationship link save karein
            await _context.SaveChangesAsync();

            student.StudentSkills = incomingSkills;
            return Ok(student);
        }

        // UPDATE STUDENT (Many-to-Many Relationship Edit Fixed)
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] Student updatedStudent)
        {
            // FIX: Clear validation errors for nested properties
            ModelState.Clear();

            var student = await _context.Students
                .Include(s => s.StudentSkills)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
            {
                return NotFound();
            }

            // Student fields update karein
            student.Name = updatedStudent.Name;
            student.Email = updatedStudent.Email;
            student.Department = updatedStudent.Department;

            // Purane relationship links ko clear karein taake naye add kiye ja sakein
            if (student.StudentSkills != null)
            {
                _context.StudentSkills.RemoveRange(student.StudentSkills);
            }

            // Naye link keys assign karein
            if (updatedStudent.StudentSkills != null)
            {
                foreach (var sSkill in updatedStudent.StudentSkills)
                {
                    var skillExists = await _context.Skills.AnyAsync(x => x.Id == sSkill.SkillId);
                    if (skillExists)
                    {
                        var newLink = new StudentSkill
                        {
                            StudentId = student.Id,
                            SkillId = sSkill.SkillId
                        };
                        _context.StudentSkills.Add(newLink);
                    }
                }
            }

            await _context.SaveChangesAsync();
            return Ok(student);
        }

        // DELETE STUDENT
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return Ok("Student Deleted Successfully");
        }
    }
}
