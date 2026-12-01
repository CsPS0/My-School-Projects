using ConsoleLib;

var api = new MonsterApiHandler("https://www.dnd5eapi.co/api/2014/");
var list = await api.GetMonsterAsync;

Console.WriteLine($"Count of the monsters: {list.count}");
Console.WriteLine("The first 40 monster:\n");
foreach (var mo in list.Take(40))
{
    Console.Write($"\tindex: {mo.index, -45} \n\tname: {mo.name} level: \n\t{mo.level}");
}
while (true)
{
    Console.Write("Monster's ID: ");
    string? index = Console.ReadLine()?.ToLower();
    if (string.IsNullOrEmpty(index)) break;
    var data = await api.GetMonsterAsync(index);

    Console.WriteLine($"\tIndex: {data.index}");
    Console.WriteLine($"\tName: {data.name}");
    Console.WriteLine($"\tType: {data.type}");
    Console.WriteLine($"\tHit Points: {data.hit_points} Health Point");
}