using System.Net.Http.Json;

namespace AllatkertLib;

public class RestApiHandler : IAllatkertStore
{
    HttpClient client = new HttpClient() { BaseAddress = new Uri("http://localhost:5197/") };

    public IEnumerable<Allatkert> GetAll()
    {
        return client.GetFromJsonAsync<Allatkert[]>("api/zoos").Result ?? [];
    }

    public Allatkert? GetById(int id)
    {
        var res = client.GetAsync("api/zoos/" + id).Result;
        if (!res.IsSuccessStatusCode)
        {
            return null;
        }
        return res.Content.ReadFromJsonAsync<Allatkert>().Result;
    }

    public bool AddNew(Allatkert allatkert)
    {
        return client.PostAsJsonAsync("api/zoos", allatkert).Result.IsSuccessStatusCode;
    }
}
