using nullableLib;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

// 1. Feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("1. Feladat");
Console.ResetColor();
Console.Write("Add meg, hogy hanyadik csoportot szeretned kiértékelni: ");
Console.ForegroundColor = ConsoleColor.Yellow;
string csoportValasztas = (Console.ReadLine() ?? "").Trim();
Console.ResetColor();

string filenev = $"csoport{csoportValasztas}.csv";
Tanulok csoport = new Tanulok(filenev);

if (csoportValasztas.Length != 1 || !char.IsDigit(csoportValasztas[0]) || !csoport.LetezikFajl)
{
    Console.WriteLine("Nincs ilyen csoport azonosítóval fájl.");
    return;
}
if (!csoport.MegirtaATesztet)
{
    Console.WriteLine("A fájl létezik, de a csoport még nem írta meg a tesztet.");
    return;
}
Console.WriteLine($"A(z) {csoportValasztas}. csoportban {csoport.JelenlevokSzama} diák írta meg a tesztet, és {csoport.HianyzokSzama} diák hiányzott.");


// 2. Feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("\n2. Feladat");
Console.ResetColor();
Console.Write("Adj meg egy nevet: ");
Console.ForegroundColor = ConsoleColor.Yellow;
string keresettNev = (Console.ReadLine() ?? "").Trim();
Console.ResetColor();

Tanulo? talalat = csoport.KeresesNevvel(keresettNev);
if (talalat != null)
{
    Console.WriteLine($"{talalat.Nev} megírta a tesztet:");
    for (int i = 0; i < talalat.Pontok.Length; i++)
    {
        Console.WriteLine($"\tFeladat {i + 1}: {talalat.Pontok[i]?.ToString() ?? "-"}");
    }
    Console.WriteLine($"\tÖsszesen: {talalat.Osszpontszam} pont");
}
else
{
    Console.WriteLine("Ilyen nevű tanuló nem írt tesztet a csoportban.");
}

// 3. Feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("\n3. Feladat");
Console.ResetColor();

for (int i = 0; i < 5; i++)
{
    int megoldottak = csoport.HanyanOldottakMeg(i);
    double atlagPontszam = csoport.AtlagPontszam(i) ?? 0;
    int nemAdtakBe = csoport.HanyanNemAdtakBe(i);
    Console.WriteLine($"A(z) {i + 1}. feladatot {megoldottak} diák oldotta meg, átlagosan {atlagPontszam:F2} pontot szereztek, {nemAdtakBe} diák nem adott be semmit.");
}


// 4. Feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("\n4. Feladat");
Console.ResetColor();

string szazalekFile = $"szazalek{csoportValasztas}.csv";
using (StreamWriter sw = new StreamWriter(szazalekFile))
{
    sw.WriteLine("sorszám;név;százalék;eredmény");
    int sorszam = 1;
    foreach (Tanulo? tanulo in csoport.Lista)
    {
        sw.WriteLine(tanulo != null
            ? $"{sorszam};{tanulo.Nev};{Math.Round(tanulo.Szazalek)}%;{tanulo.Eredmeny}"
            : $"{sorszam}");
        sorszam++;
    }
}
Console.WriteLine($"A(z) {szazalekFile} fájl sikeresen létrehozva.");
