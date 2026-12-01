using ConsoleLib;

Console.OutputEncoding = System.Text.Encoding.UTF8;
var api = new MonsterApiHandler("https://www.dnd5eapi.co/api/2014/");

var list = await api.GetMonstersAsync();
if (list == null)
{
    Console.WriteLine("Nem sikerült elérni az API-t.");
    return;
}

// 1. Egyszerű érték
Console.WriteLine($"1. Szörnyek száma az API-ban: {list.count}");

// 2. Összetett adatsorozat
Console.WriteLine("\n2. Az első 20 szörny:");
foreach (var m in list.results.Take(20))
    Console.WriteLine($"   {m.index,-25} {m.name}");

// 3. Összetett adat
while (true)
{
    Console.Write("\n3. Szörny azonosítója (pl. imp, üres = kilépés): ");
    string? index = Console.ReadLine()?.Trim().ToLower();
    if (string.IsNullOrEmpty(index)) break;

    var d = await api.GetMonsterAsync(index);
    if (d == null)
    {
        Console.WriteLine("   Nincs ilyen szörny.");
        continue;
    }
    Console.WriteLine($"   Név:        {d.name}");
    Console.WriteLine($"   Típus:      {d.type} ({d.size})");
    Console.WriteLine($"   Jellem:     {d.alignment}");
    Console.WriteLine($"   Életerő:    {d.hit_points} HP");
    Console.WriteLine($"   Nehézség:   CR {d.challenge_rating}");
}
