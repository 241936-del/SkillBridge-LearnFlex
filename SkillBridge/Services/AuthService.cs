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

        public AuthService(IDbContextFactory<ApplicationDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public Student? CurrentUser { get; private set; }

        public bool IsLoggedIn => CurrentUser != null;

        public event Action? OnAuthStateChanged;

        public async Task<bool> TryRestoreSession(int userId)
        {
            try
            {
                using var db = await _dbFactory.CreateDbContextAsync();

                var user = await db.Students.FindAsync(userId);

                if (user == null)
                    return false;

                CurrentUser = user;
                OnAuthStateChanged?.Invoke();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<(bool ok, string msg)> Register(
            Student student,
            string password)
        {
            try
            {
                using var db = await _dbFactory.CreateDbContextAsync();

                bool exists = await db.Students
                    .AnyAsync(x => x.Email == student.Email);

                if (exists)
                    return (false, "Email already registered.");

                student.PasswordHash = HashPassword(password);

                db.Students.Add(student);

                await db.SaveChangesAsync();

                return (true, "Registration successful.");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool ok, string msg, int userId)> Login(
            string email,
            string password)
        {
            try
            {
                using var db = await _dbFactory.CreateDbContextAsync();

                string hash = HashPassword(password);

                var user = await db.Students.FirstOrDefaultAsync(x =>
                    x.Email == email &&
                    x.PasswordHash == hash);

                if (user == null)
                    return (false, "Invalid email or password.", 0);

                CurrentUser = user;

                OnAuthStateChanged?.Invoke();

                return (true, "Login successful.", user.Id);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, 0);
            }
        }

        public void Logout()
        {
            CurrentUser = null;
            OnAuthStateChanged?.Invoke();
        }

        private string HashPassword(string password)
        {
            using SHA256 sha = SHA256.Create();

            byte[] bytes =
                sha.ComputeHash(Encoding.UTF8.GetBytes(password));

            return Convert.ToBase64String(bytes);
        }
    }
}