using SkillBridge.Models;
using System.Net.Http.Json;

namespace SkillBridge.Services
{
    public class StudentApiService
    {
        private readonly HttpClient _http;

        public StudentApiService(HttpClient http)
        {
            _http = http;
        }

        // GET
        public async Task<List<Student>> GetStudents()
        {
            return await _http
                .GetFromJsonAsync<List<Student>>("api/student")
                ?? new List<Student>(); // Fixes the potential null reference warning
        }

        // ADD
        public async Task AddStudent(Student student)
        {
            await _http.PostAsJsonAsync(
                "api/student",
                student
            );
        }

        // UPDATE / EDIT
        public async Task UpdateStudent(Student student)
        {
            await _http.PutAsJsonAsync(
                $"api/student/{student.Id}",
                student
            );
        }

        // DELETE
        public async Task DeleteStudent(int id)
        {
            await _http.DeleteAsync(
                $"api/student/{id}"
            );
        }
    }
}
