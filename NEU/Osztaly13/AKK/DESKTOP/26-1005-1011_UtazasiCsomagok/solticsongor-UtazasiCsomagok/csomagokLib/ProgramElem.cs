namespace csomagokLib;

public abstract class ProgramElem : IProgram
{
    public abstract string Nev { get; }
    public abstract int Ar { get; }

    public override string ToString() => $"{Nev} - {ArFormatum.Formaz(Ar)}";
}
