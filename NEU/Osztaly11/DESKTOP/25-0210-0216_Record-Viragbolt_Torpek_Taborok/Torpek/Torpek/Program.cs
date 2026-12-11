using Torpek;

List<Torpe> torpek = new List<Torpe>();

#region 1.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("1. feladat");
Console.ResetColor();

StreamReader sr = new StreamReader("torpek.txt");
sr.ReadLine(); // Bence megoldás
while (!sr.EndOfStream)
{
    string[] adatok = sr.ReadLine().Split(';');
    torpek.Add(new Torpe(adatok[0], adatok[1], adatok[2][0], int.Parse(adatok[3]), int.Parse(adatok[4])));
}
sr.Close();
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("A fájlok beolvasása sikeres!");
Console.ResetColor();
#endregion

#region 2.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("2. feladat");
Console.ResetColor();

Console.WriteLine($"Az állományban található törpék száma: {torpek.Count} db");
#endregion

#region 3.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("3. feladat");
Console.ResetColor();

double atlagSuly = torpek.Average(t => t.Suly);
Console.WriteLine($"A törpék átlagos súlya: {atlagSuly:F1} kg");
#endregion

#region 4.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("4. feladat");
Console.ResetColor();

Torpe legmagasabb = torpek[0];
foreach (var torpe in torpek)
{
    if (torpe.Magassag > legmagasabb.Magassag)
    {
        legmagasabb = torpe;
    }
}
Console.WriteLine("A legmagasabb törpe adatai:");
Console.WriteLine($"Név: {legmagasabb.Nev}");
Console.WriteLine($"Klán: {legmagasabb.Klan}");
Console.WriteLine($"Nem: {(legmagasabb.Nem == 'F' ? "férfi" : "nő")}");
Console.WriteLine($"Súly: {legmagasabb.Suly} kg");
Console.WriteLine($"Magasság: {legmagasabb.Magassag} cm");
#endregion

#region 5.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("5. feladat");
Console.ResetColor();

Console.Write("A klán neve: ");
string keresettKlan = Console.ReadLine();
bool vanE = false;
foreach (var torpe in torpek)
{
    if (torpe.Klan.Equals(keresettKlan, StringComparison.OrdinalIgnoreCase))
    {
        vanE = true;
        break;
    }
}
Console.WriteLine(vanE ? $"Van {keresettKlan} nevű klánba tartozó törpe." : $"Nincs {keresettKlan} nevű klánba tartozó törpe.");
#endregion

#region 6.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("6. feladat");
Console.ResetColor();

double legkisebbTTI = torpek[0].TTI();
foreach (var torpe in torpek)
{
    if (torpe.TTI() < legkisebbTTI)
    {
        legkisebbTTI = torpe.TTI();
    }
}
Console.WriteLine($"A legkisebb TTI érték: {legkisebbTTI:F2}");
#endregion

#region 7.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("7. feladat");
Console.ResetColor();

Console.Write("Nőnemű törpék: ");
bool elso = true;
foreach (var torpe in torpek)
{
    if (torpe.Nem == 'N')
    {
        if (!elso) Console.Write(", ");
        Console.Write($"{torpe.Nev} ({torpe.Klan})");
        elso = false;
    }
}
Console.WriteLine();
#endregion

#region 8.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("8. feladat");
Console.ResetColor();

torpek.Sort((a, b) =>
{
    int klanCompare = a.Klan.CompareTo(b.Klan);
    if (klanCompare != 0) return klanCompare;
    return a.Nev.CompareTo(b.Nev);
});
Console.WriteLine("Résztvevők:");
foreach (var torpe in torpek)
{
    Console.WriteLine($"{torpe.Nev} ({torpe.Klan})");
}
#endregion

#region 9.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("9. feladat");
Console.ResetColor();

HashSet<string> klanok = new HashSet<string>();
foreach (var torpe in torpek)
{
    klanok.Add(torpe.Klan);
}
Console.WriteLine($"Klánok: {string.Join(", ", klanok)}");
#endregion

#region 10.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("10. feladat");
Console.ResetColor();

torpek.Sort((a, b) => b.TTI().CompareTo(a.TTI()));
Console.WriteLine("A 3 legnagyobb TTI-vel rendelkező törpe:");
for (int i = 0; i < Math.Min(3, torpek.Count); i++)
{
    Console.WriteLine($"{torpek[i].Nev} ({torpek[i].Klan})");
}
#endregion

#region 11.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("11. feladat");
Console.ResetColor();

Console.WriteLine($"Nőnemű törpék száma: {torpek.Count(t => t.Nem == 'N')} db");
#endregion

#region 12.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("12. feladat");
Console.ResetColor();

Console.WriteLine($"A Kova klánba tartozó törpék száma: {torpek.Count(t => t.Klan == "Kova")} db");
#endregion

#region 13.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("13. feladat");
Console.ResetColor();

Console.WriteLine($"Az Acél klánba tartozó nőnemű törpék száma: {torpek.Count(t => t.Klan == "Acél" && t.Nem == 'N')} db");
#endregion

#region 14.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("14. feladat");
Console.ResetColor();

Console.WriteLine($"A törpék átlagos TTI-je: {torpek.Average(t => t.TTI()):F2}");
#endregion

#region 15.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("15. feladat");
Console.ResetColor();

Console.WriteLine($"A férfi törpék átlagos TTI-je: {torpek.Where(t => t.Nem == 'F').Average(t => t.TTI()):F2}");
#endregion

#region 16.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("16. feladat");
Console.ResetColor();

Torpe legkisebbTTITorpe = torpek[0];
foreach (var torpe in torpek)
{
    if (torpe.TTI() < legkisebbTTITorpe.TTI())
    {
        legkisebbTTITorpe = torpe;
    }
}
Console.WriteLine($"A legkisebb TTI-vel rendelkező törpe: {legkisebbTTITorpe.Nev} ({legkisebbTTITorpe.Klan}), TTI: {legkisebbTTITorpe.TTI():F2}");
#endregion

#region 17.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("17. feladat");
Console.ResetColor();

Console.WriteLine($"A legkisebb súlyú férfi törpe súlya: {torpek.Where(t => t.Nem == 'F').Min(t => t.Suly)} kg");
#endregion

#region 18.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("18. feladat");
Console.ResetColor();

Torpe? legmagasabbNo = null;
foreach (var torpe in torpek)
{
    if (torpe.Nem == 'N' && (legmagasabbNo == null || torpe.Magassag > legmagasabbNo.Magassag))
    {
        legmagasabbNo = torpe;
    }
}
if (legmagasabbNo != null)
{
    Console.WriteLine("A legmagasabb nőnemű törpe adatai:");
    Console.WriteLine($"Név: {legmagasabbNo.Nev}");
    Console.WriteLine($"Klán: {legmagasabbNo.Klan}");
    Console.WriteLine($"Súly: {legmagasabbNo.Suly} kg");
    Console.WriteLine($"Magasság: {legmagasabbNo.Magassag} cm");
}
#endregion

#region 19.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("19. feladat");
Console.ResetColor();

Console.WriteLine(torpek.Any(t => t.TTI() > 40) ? "Van olyan törpe, akinek 40-nél nagyobb a TTI-je." : "Nincs olyan törpe, akinek 40-nél nagyobb a TTI-je.");
#endregion

#region 20.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("20. feladat");
Console.ResetColor();

Console.WriteLine(torpek.Any(t => t.Klan == "Kova" && t.Nem == 'N') ? "Jött női törpe a Kova klánból." : "Nem jött női törpe a Kova klánból.");
#endregion

#region 21.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("21. feladat");
Console.ResetColor();

int ferfiak = torpek.Count(t => t.Nem == 'F');
int nok = torpek.Count(t => t.Nem == 'N');
Console.WriteLine($"A férfi és a női törpék számának különbsége: {ferfiak - nok}");
#endregion

#region 22.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("22. feladat");
Console.ResetColor();

torpek.Sort((a, b) =>
{
    int klanCompare = a.Klan.CompareTo(b.Klan);
    if (klanCompare != 0) return klanCompare;
    return b.Magassag.CompareTo(a.Magassag);
});
foreach (var torpe in torpek)
{
    Console.WriteLine($"{torpe.Klan}: {torpe.Nev} ({torpe.Magassag} cm)");
}
#endregion

#region 23.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("23. feladat");
Console.ResetColor();

torpek.Sort((a, b) =>
{
    // 'N' előre, 'F' hátra
    int nemCompare = b.Nem.CompareTo(a.Nem);
    if (nemCompare != 0) return nemCompare;
    return a.Nev.CompareTo(b.Nev);
});
foreach (var torpe in torpek)
{
    Console.WriteLine($"{torpe.Nev} ({(torpe.Nem == 'F' ? "férfi" : "nő")})");
}
#endregion

#region 24.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("24. feladat");
Console.ResetColor();

HashSet<int> sulyok = new HashSet<int>();
foreach (var torpe in torpek)
{
    sulyok.Add(torpe.Suly);
}
Console.WriteLine($"Különböző testsúlyú törpék száma: {sulyok.Count}");
#endregion

#region 25.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("25. feladat");
Console.ResetColor();

Console.WriteLine("Az 5 legalacsonyabb férfi törpe:");
foreach (var torpe in torpek.Where(t => t.Nem == 'F').OrderBy(t => t.Magassag).Take(5))
{
    Console.WriteLine($"{torpe.Nev} ({torpe.Magassag} cm)");
}
#endregion
