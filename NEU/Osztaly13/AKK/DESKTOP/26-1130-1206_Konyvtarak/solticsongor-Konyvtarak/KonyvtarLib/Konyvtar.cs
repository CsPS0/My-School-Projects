namespace KonyvtarLib;

public record Konyvtar
{
    public int Id { get; set; }
    public string KonyvtarNev { get; set; } = string.Empty;
    public int Irsz { get; set; }
    public string TelepulesNev { get; set; } = string.Empty;
    public string MegyeNev { get; set; } = string.Empty;

    public static Konyvtar CreateCSV(string line)
    {
        string[] data = line.Split(';');
        return new Konyvtar()
        {
            Id = int.Parse(data[0]),
            KonyvtarNev = data[1],
            Irsz = int.Parse(data[2]),
            TelepulesNev = data[3],
            MegyeNev = data[4]
        };
    }

    public static bool JoNev(string nev, int minHossz)
    {
        return nev.Length >= minHossz && char.IsUpper(nev[0]);
    }

    public static bool JoIrsz(int irsz)
    {
        return irsz >= 1000 && irsz <= 9999;
    }

    public bool Ervenyes()
    {
        return JoNev(KonyvtarNev, 5) && JoNev(TelepulesNev, 2) && JoIrsz(Irsz) && MegyeNev != "";
    }
}
