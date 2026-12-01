using System.Text;
using BorvidekLib;

Console.OutputEncoding = Encoding.UTF8;

RestApiHandler api = new();
List<Borvidek> borvidekek;
try
{
    borvidekek = api.GetAll().ToList();
}
catch
{
    Console.WriteLine("Nem sikerult elerni az API-t! Inditsd el elobb az API projektet.");
    return;
}

Console.WriteLine("3.a feladat:");
Console.WriteLine($"\tA borvidekek termoterulete osszesen: {borvidekek.Sum(x => x.Termo)} hektar");

Console.WriteLine("3.b feladat:");
Console.Write("\tAdjon meg egy ID-t: ");
if (int.TryParse(Console.ReadLine(), out int id) && api.GetById(id) is Borvidek borvidek)
{
    Console.WriteLine("\t" + borvidek);
}
else
{
    Console.WriteLine("\tNincs ilyen ID-ju borvidek.");
}

Console.WriteLine("3.c feladat:");
foreach (var regio in borvidekek.GroupBy(x => x.Borregio))
{
    Console.WriteLine($"\t{regio.Key}: {regio.Count()} borvidek");
}

Console.ReadLine();
