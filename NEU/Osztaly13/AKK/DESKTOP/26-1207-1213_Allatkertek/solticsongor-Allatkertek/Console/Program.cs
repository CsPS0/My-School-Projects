using System.Text;
using AllatkertLib;

Console.OutputEncoding = Encoding.UTF8;

RestApiHandler api = new();
List<Allatkert> allatkertek;
try
{
    allatkertek = api.GetAll().ToList();
}
catch
{
    Console.WriteLine("Nem sikerult elerni az API-t! Inditsd el elobb az API projektet.");
    return;
}

Console.WriteLine("3.a feladat:");
Console.WriteLine($"\tOsszesen {allatkertek.Sum(x => x.AllatokSzama)} allat el az allatkertekben.");

Console.WriteLine("3.b feladat:");
Console.Write("\tAdjon meg egy ID-t: ");
if (int.TryParse(Console.ReadLine(), out int id) && api.GetById(id) is Allatkert allatkert)
{
    Console.WriteLine("\t" + allatkert);
}
else
{
    Console.WriteLine("\tNincs ilyen ID-ju allatkert.");
}

Console.WriteLine("3.c feladat:");
foreach (var regio in allatkertek.GroupBy(x => x.Regio).OrderBy(x => x.Key))
{
    Console.WriteLine($"\t{regio.Key}: {regio.Count()} allatkert");
}

Console.ReadLine();
