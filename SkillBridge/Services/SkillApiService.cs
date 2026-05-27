using SkillBridge.Models;
using System.Net.Http.Json;

namespace SkillBridge.Services
{
    public class SkillApiService
    {
        private readonly HttpClient _http;

        public SkillApiService(HttpClient http)
        {
            _http = http;
        }

        // GET ALL SKILLS

        public async Task<List<Skill>> GetSkills()
        {
            return await _http
                .GetFromJsonAsync<List<Skill>>("api/skill")
                ?? new List<Skill>();
        }

        // ADD SKILL

        public async Task AddSkill(Skill skill)
        {
            await _http.PostAsJsonAsync(
                "api/skill",
                skill
            );
        }

        // DELETE SKILL

        public async Task DeleteSkill(int id)
        {
            await _http.DeleteAsync(
                $"api/skill/{id}"
            );
        }
    }
}