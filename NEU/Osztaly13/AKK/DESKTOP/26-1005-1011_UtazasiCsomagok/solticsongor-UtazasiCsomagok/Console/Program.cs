using System.Text;
using csomagokLib;

Console.OutputEncoding = Encoding.UTF8;
string mappa = AppContext.BaseDirectory;

// 9. a) programok.txt beolvasása
var programok = new Programok(
    File.ReadAllLines(Path.Combine(mappa, "programok.txt"))
        .Skip(1)
        .Where(sor => !string.IsNullOrWhiteSpace(sor))
        .Select(sor =>
        {
            string[] adatok = sor.Split(';');
            return new UtazasiProgram(adatok[0], adatok[1], adatok[2], int.Parse(adatok[3]));
        }));

// 9. b) belföldi programok
Console.WriteLine("Elérhető belföldi programok:");
foreach (var program in programok.BelfoldiProgramok())
{
    Console.WriteLine(program);
}

// 9. c) utazasok.txt feldolgozása, hibák a hibalista.txt-be
var objektumok = new List<ProgramElem>();
var hibak = new List<string>();

foreach (string sor in File.ReadAllLines(Path.Combine(mappa, "utazasok.txt")))
{
    if (string.IsNullOrWhiteSpace(sor))
    {
        continue;
    }

    try
    {
        objektumok.Add(UtazasFactory.Factory(sor, programok));
    }
    catch (HibasProgramException ex)
    {
        hibak.Add($"HIBA: {ex.Message} ({sor.Trim()})");
    }
}

File.WriteAllLines(Path.Combine(mappa, "hibalista.txt"), hibak);

// 9. d) elkészített objektumok
Console.WriteLine("Elkészített objektumok:");
foreach (var objektum in objektumok)
{
    Console.WriteLine(objektum);
}

// 9. e) hibák száma
Console.WriteLine($"Hibák száma: {hibak.Count}");
