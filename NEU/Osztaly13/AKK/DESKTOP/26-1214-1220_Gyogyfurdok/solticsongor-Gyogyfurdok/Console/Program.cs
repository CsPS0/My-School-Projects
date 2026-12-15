using GyogyfurdokLib;

Console.OutputEncoding = System.Text.Encoding.UTF8;

IFurdoStore api = new RestApiHandler();
List<Furdo> furdok = [];
try { furdok = api.GetAll().ToList(); }
catch { Console.WriteLine("Nem érhető el az API!"); return; }

try
{
    // 3.a feladat | Budapesti gyógyfürdők száma
    Console.WriteLine("3.a feladat:");
    Console.WriteLine($"\tBudapesten {furdok.Count(f => f.Telepules == "Budapest")} gyógyfürdő található.");

    // 3.b feladat | ID alapján kiírás
    Console.WriteLine("3.b feladat:");
    Console.Write("\tAdj meg egy ID-t: ");
    int.TryParse(Console.ReadLine(), out int id);
    var talalat = api.GetById(id);
    Console.WriteLine(talalat == null
        ? "\tNincs ilyen ID!"
        : $"\t{talalat.ID}; {talalat.Nev}; {talalat.Telepules}; {talalat.Irsz}; {talalat.Megye}");

    // 3.c feladat | Fürdők száma településenként (legalább 2)
    Console.WriteLine("3.c feladat:");
    foreach (var g in furdok.GroupBy(f => f.Telepules).Where(g => g.Count() >= 2))
        Console.WriteLine($"\t{g.Key}: {g.Count()} db");
}
catch { Console.WriteLine("Nem érhető el az API!"); }
