namespace kolcsonzoLib;

public class Berles : IBerles
{
    private static readonly DateOnly SzezonKezdet = new(2024, 12, 2);
    private static readonly DateOnly SzezonVeg = new(2025, 4, 21);

    public string SporteszkozID { get; }
    public DateOnly BerlesKezdet { get; }
    public int NapokSzama { get; }
    public string BerloNeve { get; }

    // A minta szerint a bérlés vége a kezdőnap + napok száma (pl. 12.20. + 6 nap -> 12.26.).
    public DateOnly BerlesVege => Vege(BerlesKezdet, NapokSzama);

    public static DateOnly Vege(DateOnly kezdet, int napokSzama) => kezdet.AddDays(napokSzama);

    public Berles(string sporteszkozID, DateOnly berlesKezdet, int napokSzama, string berloNeve)
    {
        if (!SzezonbanVan(berlesKezdet, napokSzama))
        {
            throw new HibasDatumException();
        }

        SporteszkozID = sporteszkozID;
        BerlesKezdet = berlesKezdet;
        NapokSzama = napokSzama;
        BerloNeve = berloNeve;
    }

    public static bool SzezonbanVan(DateOnly kezdet, int napokSzama)
    {
        return kezdet >= SzezonKezdet && Vege(kezdet, napokSzama) <= SzezonVeg;
    }

    public override string ToString() =>
        $"{BerlesKezdet:yyyy. MM. dd.} - {BerlesVege:yyyy. MM. dd.} {BerloNeve}";
}