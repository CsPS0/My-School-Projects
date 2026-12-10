using starTrekLib;

// 3. feladat
Tablak tablak = Tablak.Betolt(".");

// 4. feladat
Console.WriteLine($"4. feladat: {tablak.EnterpriseDarab()} darab űrhajó nevében szerepel az Enterprise név.");

// 5. feladat
Console.Write("5. feladat: A szerep neve: ");
string szerepNev = Console.ReadLine() ?? "";
int osztalyDb = tablak.OsztalyokSzerepSzerint(szerepNev);
if (osztalyDb == -1)
{
    Console.WriteLine("\tIlyen szerep nincs az adatbázisban.");
}
else
{
    Console.WriteLine($"\t{osztalyDb} hajóosztály rendeltetése a megadott szerep.");
}

// 6. feladat
Console.WriteLine("6. feladat:");
foreach (var (nev, darab) in tablak.LegtobbHajosOsztalyok(3))
{
    Console.WriteLine($"\t{nev}: {darab} űrhajó");
}