namespace kolcsonzoLib;

public interface IBerles
{
    string SporteszkozID { get; }
    DateOnly BerlesKezdet { get; }
    int NapokSzama { get; }
}