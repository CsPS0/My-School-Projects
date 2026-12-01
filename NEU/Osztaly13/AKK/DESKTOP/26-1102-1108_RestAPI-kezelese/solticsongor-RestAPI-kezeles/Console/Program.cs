using ConsoleLib;

var api = new MonsterApiHandler("https://www.dnd5eapi.co/api/2014/");
var list = await api.GetMonsterListAsync();

Console.WriteLine($"Count of the monsters: {list!.count}");
Console.WriteLine("The first 40 monster:\n");
foreach (var mo in list.results.Take(40))
{
    Console.WriteLine($"\tindex: {mo.index,-45} name: {mo.name}");
}
while (true)
{
    Console.Write("\nMonster's ID: ");
    string? index = Console.ReadLine()?.ToLower();
    if (string.IsNullOrEmpty(index)) break;
    var data = await api.GetMonsterDetailAsync(index);
    if (data == null) continue; // unknown ID: ask again instead of crashing

    Console.WriteLine($"\tIndex: {data.index}");
    Console.WriteLine($"\tName: {data.name}");
    Console.WriteLine($"\tType: {data.type}");
    Console.WriteLine($"\tHit Points: {data.hit_points} Health Point");
}
