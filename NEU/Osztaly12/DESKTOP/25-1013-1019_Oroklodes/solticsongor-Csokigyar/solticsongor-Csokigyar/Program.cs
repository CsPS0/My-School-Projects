using csokigyarLib;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var etelek = new List<IEtel>();
var gyar = new EtelFactory();

try
{
    using var sr = new StreamReader("input.txt");
    string? dbSor = sr.ReadLine();
    if (dbSor != null)
    {
        int db = int.Parse(dbSor);
        for (int i = 0; i < db; i++)
        {
            string? sor = sr.ReadLine();
            if (sor == null)
            {
                Console.WriteLine($"A fájl kevesebb sort tartalmaz, mint {db}!");
                break;
            }
            try
            {
                etelek.Add(gyar.Factory(sor));
            }
            catch (FormatException)
            {
                Console.WriteLine($"Hibás kakaótartalom a sorban: {sor}");
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine($"Hiányos adatsor: {sor}");
            }
        }
    }
}
catch (FileNotFoundException)
{
    Console.WriteLine("Az input.txt állomány nem található!");
}
catch (FormatException)
{
    Console.WriteLine("Az első sor nem egész szám!");
}
catch (IOException e)
{
    Console.WriteLine($"Hiba a fájl olvasásakor: {e.Message}");
}

foreach (var etel in etelek)
{
    Console.WriteLine(etel);
    try
    {
        Console.WriteLine(etel.MegfeleloMinosegu ? "\tJó minőségű csoki." : "\tRossz minőségű csoki.");
    }
    catch (SilanyMinosegException e)
    {
        Console.WriteLine($"\t{e.Message}");
    }
}
