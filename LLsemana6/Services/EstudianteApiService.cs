using LLsemana6.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//Luis LLumiquinga
namespace LLsemana6.Services
{
    public class EstudianteApiService
    {
        private readonly HttpClient _httpClient;


        private const string BaseUrl = "http://192.168.100.3/wsestudiante/post.php";

        public EstudianteApiService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<List<Estudiante>> GetEstudiantesAsync()
        {
            var response = await _httpClient.GetAsync(BaseUrl);

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            // 👇 Aquí usamos Newtonsoft.Json
            var lista = JsonConvert.DeserializeObject<List<Estudiante>>(json);

            return lista ?? new List<Estudiante>();
        }
    }
}
