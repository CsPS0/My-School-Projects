using System.Text;
using KonyvtarLib;

Console.OutputEncoding = Encoding.UTF8;

RestApiHandler api = new();
List<Konyvtar> konyvtarak;
try
{
    konyvtarak = api.GetAll().ToList();
}
catch
{
    Console.WriteLine("Nem sikerult elerni az API-t! Inditsd el elobb az API projektet.");
    return;
}

Console.WriteLine("3.a feladat:");
Console.WriteLine($"\tPest megyeben talalhato konyvtarak szama: {konyvtarak.Count(x => x.MegyeNev == "Pest")}");

Console.WriteLine("3.b feladat:");
Console.Write("\tAdjon meg egy ID-t: ");
if (int.TryParse(Console.ReadLine(), out int id) && api.GetById(id) is Konyvtar konyvtar)
{
    Console.WriteLine("\t" + konyvtar);
}
else
{
    Console.WriteLine("\tNincs ilyen ID-ju konyvtar.");
}

Console.WriteLine("3.c feladat:");
var megyek = konyvtarak.GroupBy(x => x.MegyeNev).Where(x => x.Count() >= 40).ToList();
foreach (var megye in megyek)
{
    Console.WriteLine($"\t{megye.Key}: {megye.Count()} konyvtar");
}
if (megyek.Count == 0)
{
    Console.WriteLine("\tNincs olyan megye, ahol legalabb 40 konyvtar talalhato.");
}

Console.ReadLine();
