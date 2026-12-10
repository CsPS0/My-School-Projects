using System.Globalization;

namespace csomagokLib;

public class Programok
{
    private readonly List<UtazasiProgram> programok;

    public Programok(IEnumerable<UtazasiProgram> programok)
    {
        this.programok = programok.ToList();
    }

    public UtazasiProgram this[string azonosito] =>
        programok.FirstOrDefault(x => x.Azonosito == azonosito) ?? throw new HibasProgramException();

    public IEnumerable<UtazasiProgram> BelfoldiProgramok() =>
        programok
            .Where(x => x.Belfoldi)
            .OrderBy(x => x.Megnevezes, StringComparer.Create(new CultureInfo("hu-HU"), false));
}
