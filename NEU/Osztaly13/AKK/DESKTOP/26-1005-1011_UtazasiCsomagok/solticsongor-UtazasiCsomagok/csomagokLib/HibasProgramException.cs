namespace csomagokLib;

public class HibasProgramException : Exception
{
    public HibasProgramException() : base("A megadott programazonosító nem létezik.")
    {
    }
}
