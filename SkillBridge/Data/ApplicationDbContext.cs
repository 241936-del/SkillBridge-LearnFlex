using Microsoft.EntityFrameworkCore;
using SkillBridge.Models;

namespace SkillBridge.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }

        public DbSet<HelpRequest> HelpRequests
        { get; set; }

        public DbSet<Skill> Skills
        { get; set; }

        public DbSet<Student> Students
        { get; set; }

        public DbSet<StudentSkill> StudentSkills
        { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // MANY TO MANY RELATION

            modelBuilder.Entity<StudentSkill>()
                .HasKey(ss => new
                {
                    ss.StudentId,
                    ss.SkillId
                });

            modelBuilder.Entity<StudentSkill>()
                .HasOne(ss => ss.Student)
                .WithMany(s => s.StudentSkills)
                .HasForeignKey(ss => ss.StudentId);

            modelBuilder.Entity<StudentSkill>()
                .HasOne(ss => ss.Skill)
                .WithMany(s => s.StudentSkills)
                .HasForeignKey(ss => ss.SkillId);

            // HELP REQUEST SEED DATA

            modelBuilder.Entity<HelpRequest>()
                .HasData(

                new HelpRequest
                {
                    Id = 1,
                    LearnerName = "Ali",
                    SkillRequired = "C#",
                    Message = "Need help with ASP.NET",
                    Status = "Pending"
                },

                new HelpRequest
                {
                    Id = 2,
                    LearnerName = "Ahmed",
                    SkillRequired = "Python",
                    Message = "Data Science help needed",
                    Status = "Completed"
                },

                new HelpRequest
                {
                    Id = 3,
                    LearnerName = "Zainab",
                    SkillRequired = "React",
                    Message = "Frontend API Integration",
                    Status = "Pending"
                },

                new HelpRequest
                {
                    Id = 4,
                    LearnerName = "Fatima",
                    SkillRequired = "SQL Server",
                    Message = "Database normalization",
                    Status = "In Progress"
                }
            );

            // SKILL SEED DATA

            modelBuilder.Entity<Skill>()
                .HasData(

                new Skill
                {
                    Id = 1,
                    SkillName = "C#",
                    Category = "Programming",
                    Description =
                    "Learn foundational and advanced C# concepts."
                },

                new Skill
                {
                    Id = 2,
                    SkillName = "React",
                    Category = "Web Development",
                    Description =
                    "Build dynamic user interfaces with modern React."
                },

                new Skill
                {
                    Id = 3,
                    SkillName = "SQL Server",
                    Category = "Database",
                    Description =
                    "Master relational database management and querying."
                }
            );
        }
    }
}