using System.Net.Http.Json;

namespace BorvidekLib;

public class RestApiHandler : IBorvidekStore
{
    HttpClient client = new HttpClient() { BaseAddress = new Uri("http://localhost:5198/") };

    public IEnumerable<Borvidek> GetAll()
    {
        return client.GetFromJsonAsync<Borvidek[]>("api/regions").Result ?? [];
    }

    public Borvidek? GetById(int id)
    {
        var res = client.GetAsync("api/regions/" + id).Result;
        if (!res.IsSuccessStatusCode)
        {
            return null;
        }
        return res.Content.ReadFromJsonAsync<Borvidek>().Result;
    }

    public bool AddNew(Borvidek borvidek)
    {
        return client.PostAsJsonAsync("api/regions", borvidek).Result.IsSuccessStatusCode;
    }
}
