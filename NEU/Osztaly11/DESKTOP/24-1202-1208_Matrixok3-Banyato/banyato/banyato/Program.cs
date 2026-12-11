#region 1.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("1. Feladat");
Console.ResetColor();

string[] melysegSorok = File.ReadAllLines("melyseg.txt");

int sorokSzama = int.Parse(melysegSorok[0]);
int oszlopokSzama = int.Parse(melysegSorok[1]);

int[,] melyseg = new int[sorokSzama, oszlopokSzama];

for (int i = 0; i < sorokSzama; i++)
{
    string[] sor = melysegSorok[i + 2].Split(" ", StringSplitOptions.RemoveEmptyEntries);
    for (int j = 0; j < oszlopokSzama; j++)
    {
        melyseg[i, j] = int.Parse(sor[j]);
    }
}

Console.WriteLine("A fájl beolvasása sikeres!");
#endregion

Pause();

#region 2.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("2. Feladat");
Console.ResetColor();

Console.ForegroundColor = ConsoleColor.White;
Console.Write("A mérés sorának azonosítója=");
Console.ForegroundColor = ConsoleColor.Yellow;
int bekertSor = int.Parse(Console.ReadLine()!);
Console.ResetColor();

Console.ForegroundColor = ConsoleColor.White;
Console.Write("A mérés oszlopának azonosítója=");
Console.ForegroundColor = ConsoleColor.Yellow;
int bekertOszlop = int.Parse(Console.ReadLine()!);
Console.ResetColor();

Console.WriteLine($"A mért mélység az adott helyen {melyseg[bekertSor - 1, bekertOszlop - 1]} dm");
#endregion

Pause();

#region 3.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("3. Feladat");
Console.ResetColor();

int felszin = 0;
int osszMelyseg = 0;

for (int i = 0; i < sorokSzama; i++)
{
    for (int j = 0; j < oszlopokSzama; j++)
    {
        if (melyseg[i, j] > 0)
        {
            felszin++;
            osszMelyseg += melyseg[i, j];
        }
    }
}

// dm -> m: osztás 10-zel
double atlagMelyseg = (double)osszMelyseg / felszin / 10;

Console.WriteLine($"A tó felszíne: {felszin} m2, átlagos mélysége: {atlagMelyseg:0.00} m");
#endregion

Pause();

#region 4.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("4. Feladat");
Console.ResetColor();

int legnagyobbMelyseg = 0;

for (int i = 0; i < sorokSzama; i++)
{
    for (int j = 0; j < oszlopokSzama; j++)
    {
        if (melyseg[i, j] > legnagyobbMelyseg)
        {
            legnagyobbMelyseg = melyseg[i, j];
        }
    }
}

Console.WriteLine($"A tó legnagyobb mélysége: {legnagyobbMelyseg} dm");
Console.WriteLine("A legmélyebb helyek sor-oszlop koordinátái:");

for (int i = 0; i < sorokSzama; i++)
{
    for (int j = 0; j < oszlopokSzama; j++)
    {
        if (melyseg[i, j] == legnagyobbMelyseg)
        {
            Console.Write($"({i + 1}; {j + 1}) ");
        }
    }
}
Console.WriteLine();
#endregion

Pause();

#region 5.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("5. Feladat");
Console.ResetColor();

// A tábla szélén mindenhol 0 van, ezért a szomszédokat nem kell külön ellenőrizni
int partvonal = 0;

for (int i = 0; i < sorokSzama; i++)
{
    for (int j = 0; j < oszlopokSzama; j++)
    {
        if (melyseg[i, j] > 0)
        {
            if (melyseg[i - 1, j] == 0) partvonal++;
            if (melyseg[i + 1, j] == 0) partvonal++;
            if (melyseg[i, j - 1] == 0) partvonal++;
            if (melyseg[i, j + 1] == 0) partvonal++;
        }
    }
}

Console.WriteLine($"A tó partvonala {partvonal} m hosszú");
#endregion

Pause();

#region 6.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("6. Feladat");
Console.ResetColor();

Console.ForegroundColor = ConsoleColor.White;
Console.Write("A vizsgált szelvény oszlopának azonosítója=");
Console.ForegroundColor = ConsoleColor.Yellow;
int vizsgaltOszlop = int.Parse(Console.ReadLine()!);
Console.ResetColor();

string[] diagram = new string[sorokSzama];

for (int i = 0; i < sorokSzama; i++)
{
    // dm -> m, kerekítés a matematika szabályai szerint
    int meter = (int)Math.Round(melyseg[i, vizsgaltOszlop - 1] / 10.0, MidpointRounding.AwayFromZero);
    diagram[i] = $"{i + 1:00}" + new string('*', meter);
}

File.WriteAllLines("diagram.txt", diagram);
Console.WriteLine("A diagram.txt fájl elkészült.");
#endregion

void Pause()
{
    // Átirányított bemenetnél (pl. tesztelés) nincs mit megvárni
    if (Console.IsInputRedirected)
    {
        return;
    }

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Nyomj entert a továbblépéshez!");
    while (Console.ReadKey().Key != ConsoleKey.Enter)
    {
        // skibidi hiba bypass
    }
    Console.WriteLine("1 másodperc...");
    Thread.Sleep(1000);
    Console.ResetColor();
}
