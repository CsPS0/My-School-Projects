namespace csomagokLib;

public sealed class EgyszeruProgram : ProgramElem
{
    private readonly UtazasiProgram program;

    public EgyszeruProgram(UtazasiProgram program)
    {
        this.program = program;
    }

    public override string Nev => program.Megnevezes;
    public override int Ar => program.Ar;
}
