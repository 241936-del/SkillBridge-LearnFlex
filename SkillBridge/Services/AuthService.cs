using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;
using SkillBridge.Models;
using System.Security.Cryptography;
using System.Text;

namespace SkillBridge.Services
{
    public class AuthService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

        public AuthService(
            IDbContextFactory<ApplicationDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public Student? CurrentUser { get; private set; }

        public bool IsLoggedIn => CurrentUser != null;

        public event Action? OnAuthStateChanged;

        // =========================
        // REGISTER
        // =========================
        public async Task<(bool ok, string msg)> Register(
            Student student,
            string password)
        {
            using var db =
                await _dbFactory.CreateDbContextAsync();

            bool exists = await db.Students
                .AnyAsync(x => x.Email == student.Email);

            if (exists)
                return (false, "Email already exists");

            student.PasswordHash = HashPassword(password);

            db.Students.Add(student);

            await db.SaveChangesAsync();

            return (true, "Registration successful");
        }

        // =========================
        // LOGIN
        // =========================
        public async Task<(bool ok, string msg)> Login(
            string email,
            string password)
        {
            using var db =
                await _dbFactory.CreateDbContextAsync();

            string hash = HashPassword(password);

            var user = await db.Students
                .FirstOrDefaultAsync(x =>
                    x.Email == email &&
                    x.PasswordHash == hash);

            if (user == null)
                return (false, "Invalid email or password");

            CurrentUser = user;

            OnAuthStateChanged?.Invoke();

            return (true, "Login successful");
        }

        // =========================
        // LOGOUT
        // =========================
        public void Logout()
        {
            CurrentUser = null;

            OnAuthStateChanged?.Invoke();
        }

        // =========================
        // HASH PASSWORD
        // =========================
        private string HashPassword(string password)
        {
            using SHA256 sha = SHA256.Create();

            byte[] bytes =
                sha.ComputeHash(
                    Encoding.UTF8.GetBytes(password));

            return Convert.ToBase64String(bytes);
        }
    }
}