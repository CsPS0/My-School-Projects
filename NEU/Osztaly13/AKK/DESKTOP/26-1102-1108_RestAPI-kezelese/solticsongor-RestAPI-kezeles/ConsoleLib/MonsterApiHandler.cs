using System.Diagnostics.CodeAnalysis;

namespace ConsoleLib;

public record MonsterItem(string index, string name);
public record MonsterListResponse(int count, MonsterItem[] results);
public record MonsterDetail(string index, string name, string type, int hit_points);

internal class MonsterApiHandler(string baseUrl)
{
    readonly HttpClient _httpClient() = new () { BaseAddress = new Uri(baseURL)};

    public Task<MonsterListResponse?> GetMonsterListAsync() => GetAsync<MonsterListResponse>("monsters");
    public Task<MonsterDetail?> GetMonsterDetailAsync() => GetAsync<MonsterDetail>("monsters/index");

    async Task<> GetAsync<> (string path)
    {
        try
        {
            https://www.dnd5eapi.co/api/2014/
            return await _httpClient.GetAsync(path);
        }
        
        catch(HttpRequestException)
        {
            return default;
        }
    }
}