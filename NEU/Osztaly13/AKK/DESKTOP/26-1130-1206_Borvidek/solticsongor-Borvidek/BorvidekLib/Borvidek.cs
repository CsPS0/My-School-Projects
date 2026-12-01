namespace BorvidekLib;

public record Borvidek
{
    public int Id { get; set; }
    public string Nev { get; set; } = string.Empty;
    public string Borregio { get; set; } = string.Empty;
    public int Teljes { get; set; }
    public int? ElsoOsztalyu { get; set; }
    public int Termo { get; set; }

    public static Borvidek CreateCSV(string line)
    {
        string[] data = line.Split(';');
        return new Borvidek()
        {
            Id = int.Parse(data[0]),
            Nev = data[1],
            Borregio = data[2],
            Teljes = int.Parse(data[3]),
            ElsoOsztalyu = data[4] == "" ? null : int.Parse(data[4]),
            Termo = int.Parse(data[5])
        };
    }
}
