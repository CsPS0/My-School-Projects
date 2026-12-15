using System.Text;
using System.Text.Json;

namespace GyogyfurdokLib
{
    public class RestApiHandler : IFurdoStore
    {
        HttpClient client = new() { BaseAddress = new Uri("http://localhost:5081/") };
        JsonSerializerOptions opciok = new() { PropertyNameCaseInsensitive = true };
        public IEnumerable<Furdo> GetAll()
        {
            var res = client.GetAsync("api/furdo").Result;
            if (!res.IsSuccessStatusCode) return [];
            string body = res.Content.ReadAsStringAsync().Result;
            return JsonSerializer.Deserialize<Furdo[]>(body, opciok) ?? [];
        }

        public Furdo? GetById(int id) // /api/furdo/{id}
        {
            var res = client.GetAsync("api/furdo/" + id).Result;
            if (!res.IsSuccessStatusCode) return null;
            string body = res.Content.ReadAsStringAsync().Result;
            return JsonSerializer.Deserialize<Furdo>(body, opciok);
        }

        public bool AddNew(Furdo uj)
        {
            var tartalom = new StringContent(JsonSerializer.Serialize(uj),
            Encoding.UTF8, "application/json");
            return client.PostAsync("api/furdo", tartalom).Result.IsSuccessStatusCode;
        }
    }
}
