namespace AllatkertLib;

public record Allatkert
{
    public int Id { get; set; }
    public string AllatkertNev { get; set; } = string.Empty;
    public string Regio { get; set; } = string.Empty;
    public int TeljesTerulet { get; set; }
    public int AllatokSzama { get; set; }
    public int? VedettFajok { get; set; }

    public Allatkert() { }

    public Allatkert(string data)
    {
        string[] datas = data.Split(";");
        Id = int.Parse(datas[0]);
        AllatkertNev = datas[1];
        Regio = datas[2];
        TeljesTerulet = int.Parse(datas[3]);
        AllatokSzama = int.Parse(datas[4]);
        if (datas.Length > 5 && datas[5] != "")
        {
            VedettFajok = int.Parse(datas[5]);
        }
    }

    public bool Ervenyes()
    {
        return AllatkertNev != "" && Regio != "";
    }
}
