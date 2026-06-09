using Microsoft.EntityFrameworkCore;
using SkillBridge.Models;
namespace SkillBridge.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }
        // ── Tables ──
        public DbSet<HelpRequest> HelpRequests { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<StudentSkill> StudentSkills { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<Rating> Ratings => Set<Rating>();
        // ✅ Added

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // ── Many-to-many: Student ↔ Skill ──
            modelBuilder.Entity<StudentSkill>()
                .HasKey(ss => new { ss.StudentId, ss.SkillId });
            modelBuilder.Entity<StudentSkill>()
                .HasOne(ss => ss.Student)
                .WithMany(s => s.StudentSkills)
                .HasForeignKey(ss => ss.StudentId);
            modelBuilder.Entity<StudentSkill>()
                .HasOne(ss => ss.Skill)
                .WithMany(s => s.StudentSkills)
                .HasForeignKey(ss => ss.SkillId);
            // ── Seed: Students (Tutors & Learners) ──
            var pwdHash = "pmWkWSBCL51Bfkhn79xPuKBKHz//H6B+mY6G9/eieuM="; // SHA256 of 'password123'

            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, Name = "Alice Smith", Email = "alice@example.com", Department = "Computer Science", PasswordHash = pwdHash, Role = "Tutor", CreatedAt = new DateTime(2023, 1, 1), Rating = 4.8, RatingCount = 12 },
                new Student { Id = 2, Name = "Bob Jones", Email = "bob@example.com", Department = "Software Engineering", PasswordHash = pwdHash, Role = "Tutor", CreatedAt = new DateTime(2023, 1, 1), Rating = 4.5, RatingCount = 8 },
                new Student { Id = 3, Name = "Charlie Brown", Email = "charlie@example.com", Department = "Information Technology", PasswordHash = pwdHash, Role = "Tutor", CreatedAt = new DateTime(2023, 1, 1), Rating = 5.0, RatingCount = 3 },
                new Student { Id = 4, Name = "Diana Prince", Email = "diana@example.com", Department = "Design", PasswordHash = pwdHash, Role = "Tutor", CreatedAt = new DateTime(2023, 1, 1), Rating = 4.9, RatingCount = 20 },
                new Student { Id = 5, Name = "Eve Davis", Email = "eve@example.com", Department = "Computer Science", PasswordHash = pwdHash, Role = "Learner", CreatedAt = new DateTime(2023, 1, 1) },
                new Student { Id = 6, Name = "Frank Miller", Email = "frank@example.com", Department = "Information Technology", PasswordHash = pwdHash, Role = "Learner", CreatedAt = new DateTime(2023, 1, 1) }
            );
            // ── Seed: StudentSkills ──
            modelBuilder.Entity<StudentSkill>().HasData(
                new StudentSkill { StudentId = 1, SkillId = 1 }, // Alice: C#
                new StudentSkill { StudentId = 1, SkillId = 3 }, // Alice: SQL Server
                new StudentSkill { StudentId = 2, SkillId = 2 }, // Bob: React
                new StudentSkill { StudentId = 2, SkillId = 4 }, // Bob: Python
                new StudentSkill { StudentId = 3, SkillId = 1 }, // Charlie: C#
                new StudentSkill { StudentId = 3, SkillId = 4 }, // Charlie: Python
                new StudentSkill { StudentId = 4, SkillId = 5 }, // Diana: Figma
                new StudentSkill { StudentId = 4, SkillId = 2 }  // Diana: React
            );
            // ── Seed: HelpRequests ──
            modelBuilder.Entity<HelpRequest>().HasData(
                new HelpRequest { Id = 1, LearnerName = "Ali", SkillRequired = "C#", Message = "Need help with ASP.NET", Status = "Pending", Urgency = "High" },
                new HelpRequest { Id = 2, LearnerName = "Ahmed", SkillRequired = "Python", Message = "Data Science help needed", Status = "Completed", Urgency = "Medium" },
                new HelpRequest { Id = 3, LearnerName = "Zainab", SkillRequired = "React", Message = "Frontend API Integration", Status = "Pending", Urgency = "Low" },
                new HelpRequest { Id = 4, LearnerName = "Fatima", SkillRequired = "SQL Server", Message = "Database normalization help", Status = "Accepted", Urgency = "High" }
            );
            // ── Seed: Skills ──
            modelBuilder.Entity<Skill>().HasData(
                new Skill { Id = 1, SkillName = "C#", Category = "Programming", Description = "Learn foundational and advanced C# concepts." },
                new Skill { Id = 2, SkillName = "React", Category = "Web Development", Description = "Build dynamic user interfaces with modern React." },
                new Skill { Id = 3, SkillName = "SQL Server", Category = "Database", Description = "Master relational database management and querying." },
                new Skill { Id = 4, SkillName = "Python", Category = "Data Science", Description = "Python for data analysis, ML and general programming." },
                new Skill { Id = 5, SkillName = "Figma", Category = "Design", Description = "UI/UX design with Figma prototyping." }
            );
        }
    }
}
