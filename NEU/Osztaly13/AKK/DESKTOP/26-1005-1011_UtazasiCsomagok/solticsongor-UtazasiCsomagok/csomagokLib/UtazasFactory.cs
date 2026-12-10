namespace csomagokLib;

public static class UtazasFactory
{
    public static ProgramElem Factory(string sor, Programok programok)
    {
        string[] azonositok = sor.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (azonositok.Length == 1)
        {
            return new EgyszeruProgram(programok[azonositok[0]]);
        }

        var csomag = new UtazasiCsomag();
        foreach (string azonosito in azonositok)
        {
            csomag += programok[azonosito];
        }
        return csomag;
    }
}
