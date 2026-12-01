using System.Net.Http.Json;

namespace ConsoleLib;

public record MonsterItem(string index, string name);
public record MonsterListResponse(int count, MonsterItem[] results);
public record MonsterDetail(string index, string name, string type, int hit_points);

public class MonsterApiHandler(string baseUrl)
{
    readonly HttpClient _httpClient = new() { BaseAddress = new Uri(baseUrl) };

    public Task<MonsterListResponse?> GetMonsterListAsync() => GetAsync<MonsterListResponse>("monsters");
    public Task<MonsterDetail?> GetMonsterDetailAsync(string index) => GetAsync<MonsterDetail>($"monsters/{index}");

    async Task<T?> GetAsync<T>(string path)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<T>(path);
        }
        catch (HttpRequestException)
        {
            return default;
        }
    }
}
