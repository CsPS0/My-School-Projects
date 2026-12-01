namespace ConsoleLib;

using System.Net.Http.Json;

public record MonsterItem(string index, string name);
public record MonsterListResponse(int count, MonsterItem[] results);
public record MonsterDetail(string index, string name, string type, string size, string alignment, int hit_points, double challenge_rating);

public class MonsterApiHandler(string baseUrl)
{
    readonly HttpClient _httpClient = new() { BaseAddress = new Uri(baseUrl) };

    // Összetett adatsorozat (results) + egyszerű érték (count)
    public Task<MonsterListResponse?> GetMonstersAsync() => GetAsync<MonsterListResponse>("monsters");

    // Összetett adat
    public Task<MonsterDetail?> GetMonsterAsync(string index) => GetAsync<MonsterDetail>($"monsters/{Uri.EscapeDataString(index)}");

    async Task<T?> GetAsync<T>(string path)
    {
        try
        {https://csps0.github.io/My-School-Projects/
            return await _httpClient.GetFromJsonAsync<T>(path);
        }
        catch (HttpRequestException)
        {
            return default; // nem elérhető API vagy 404 (ismeretlen szörny)
        }
    }
}
