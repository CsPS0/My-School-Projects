using System.Net.Http.Json;

namespace KonyvtarLib;

public class RestApiHandler : IKonyvtarStore
{
    HttpClient client = new HttpClient() { BaseAddress = new Uri("http://localhost:5199/") };

    public IEnumerable<Konyvtar> GetAll()
    {
        return client.GetFromJsonAsync<Konyvtar[]>("api/konyvtar").Result ?? [];
    }

    public Konyvtar? GetById(int id)
    {
        var res = client.GetAsync("api/konyvtar/" + id).Result;
        if (!res.IsSuccessStatusCode)
        {
            return null;
        }
        return res.Content.ReadFromJsonAsync<Konyvtar>().Result;
    }

    public bool AddNew(Konyvtar konyvtar)
    {
        return client.PostAsJsonAsync("api/konyvtar", konyvtar).Result.IsSuccessStatusCode;
    }
}
