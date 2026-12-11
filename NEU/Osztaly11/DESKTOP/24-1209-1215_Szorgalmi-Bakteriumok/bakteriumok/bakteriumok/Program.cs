#region Files
string[] meres = File.ReadAllLines("meres.txt");

int sor = 50;
int oszlop = 50;

int[,] adat = new int[sor, oszlop];

for (int i = 0; i < sor; i++)
{
    string[] adatok = meres[i].Split("\t");
    for (int j = 0; j < oszlop; j++)
    {
        if (adatok[j] == "")
        {
            adat[i, j] = 0;
        }

        else
        {
            adat[i, j] = int.Parse(adatok[j]);
        }
    }
}
Console.WriteLine("A meres.txt beolvasása sikeres!");
#endregion

#region 1.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("1. Feladat");
Console.ResetColor();

Console.Write("Adj meg egy számot 1 és 50 között: ");
int szam = int.Parse(Console.ReadLine()!);

bool keres_szam = false;
for (int i = 0;i < sor; i++)
{
    for (int j = 0;j < oszlop; j++)
    {
        if (adat[i, j] == szam)
        {
            keres_szam = true;
        }
    }
}

if (keres_szam)
{
    Console.WriteLine($"A(z) {szam}. sorszámú baktérium szerepel a képen.");
}
else
{
    Console.WriteLine($"A(z) {szam}. sorszámú baktérium nem szerepel a képen.");
}
#endregion

Pause();

#region 2.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("2. Feladat");
Console.ResetColor();

// Egy baktérium több cellát is elfoglal, ezért a különböző sorszámokat számoljuk meg
bool[] szerepel = new bool[51];
for (int i = 0; i < sor ; i++)
{
    for (int j=0; j < oszlop;j++)
    {
        if (adat[i, j] != 0)
        {
            szerepel[adat[i, j]] = true;
        }
    }
}

int osszeg = 0;
for (int k = 1; k <= 50; k++)
{
    if (szerepel[k])
    {
        osszeg++;
    }
}
Console.WriteLine($"A képen összesen {osszeg} baktérium van.");
#endregion

Pause();

#region 3.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("3. Feladat");
Console.ResetColor();

int[] terulet = new int[51];
for (int i = 0; i < sor; i++)
{
    for (int j = 0; j < oszlop; j++)
    {
        terulet[adat[i, j]]++;
    }
}

int legnagyobbSorszam = 1;
for (int k = 2; k <= 50; k++)
{
    if (terulet[k] > terulet[legnagyobbSorszam])
    {
        legnagyobbSorszam = k;
    }
}
Console.WriteLine($"A legnagyobb területet a(z) {legnagyobbSorszam}. baktérium foglalja el, ez {terulet[legnagyobbSorszam]} cella.");
#endregion

Pause();

#region 4.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("4. Feladat");
Console.ResetColor();

// A fekete a konzol alapszíne, azt kihagyjuk
ConsoleColor[] szinek =
{
    ConsoleColor.Blue, ConsoleColor.Green, ConsoleColor.Cyan, ConsoleColor.Red,
    ConsoleColor.Magenta, ConsoleColor.Yellow, ConsoleColor.Gray, ConsoleColor.DarkBlue,
    ConsoleColor.DarkGreen, ConsoleColor.DarkCyan, ConsoleColor.DarkRed, ConsoleColor.DarkMagenta,
    ConsoleColor.DarkYellow, ConsoleColor.DarkGray, ConsoleColor.White
};

for (int i = 0; i < sor; i++)
{
    for (int j = 0; j < oszlop; j++)
    {
        if (adat[i, j] != 0)
        {
            Console.BackgroundColor = szinek[(adat[i, j] - 1) % szinek.Length];
        }
        Console.Write("  ");
        Console.ResetColor();
    }
    Console.WriteLine();
}
#endregion

Pause();

#region 5.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("5. Feladat");
Console.ResetColor();

int minSor = sor;
int maxSor = -1;
int minOszlop = oszlop;
int maxOszlop = -1;

for (int i = 0; i < sor; i++)
{
    for (int j = 0; j < oszlop; j++)
    {
        if (adat[i, j] != 0)
        {
            if (i < minSor) minSor = i;
            if (i > maxSor) maxSor = i;
            if (j < minOszlop) minOszlop = j;
            if (j > maxOszlop) maxOszlop = j;
        }
    }
}

int szelesseg = maxOszlop - minOszlop + 1;
int magassag = maxSor - minSor + 1;
Console.WriteLine($"A legkisebb téglalap, amelyben minden baktérium benne van: {szelesseg} cella széles és {magassag} cella magas.");
#endregion

Pause();

#region 6.feladat
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("6. Feladat");
Console.ResetColor();

// Két baktérium akkor érintkezik, ha két cellájuk oldalával szomszédos
int elso = 0;
int masodik = 0;

for (int i = 0; i < sor && elso == 0; i++)
{
    for (int j = 0; j < oszlop && elso == 0; j++)
    {
        if (adat[i, j] != 0)
        {
            if (j + 1 < oszlop && adat[i, j + 1] != 0 && adat[i, j + 1] != adat[i, j])
            {
                elso = adat[i, j];
                masodik = adat[i, j + 1];
            }
            else if (i + 1 < sor && adat[i + 1, j] != 0 && adat[i + 1, j] != adat[i, j])
            {
                elso = adat[i, j];
                masodik = adat[i + 1, j];
            }
        }
    }
}

if (elso != 0)
{
    Console.WriteLine($"A(z) {elso}. és a(z) {masodik}. baktérium érintkezik.");
}
else
{
    Console.WriteLine("Nincsenek egymással érintkező baktériumok.");
}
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
        //asd
    }
    Console.WriteLine("1 másodperc...");
    Thread.Sleep(1000);
    Console.ResetColor();
}
