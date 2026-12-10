namespace csomagokLib;

public sealed class UtazasiCsomag : ProgramElem
{
    private readonly List<UtazasiProgram> programok;

    public UtazasiCsomag() : this([])
    {
    }

    public UtazasiCsomag(IEnumerable<UtazasiProgram> programok)
    {
        this.programok = programok.ToList();
    }

    public IReadOnlyList<UtazasiProgram> Elemek => programok;

    public override string Nev => $"Utazási csomag: {string.Join(", ", programok.Select(x => x.Megnevezes))}";
    public override int Ar => programok.Sum(x => x.Ar);

    // Új csomagot ad vissza, az eredetit nem módosítja.
    public static UtazasiCsomag operator +(UtazasiCsomag csomag, UtazasiProgram program) =>
        new(csomag.programok.Append(program));
}
