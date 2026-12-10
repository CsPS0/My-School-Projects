namespace koteszetLib
{
    public class Viragkoto : Dolgozo
    {
        public override double Gyakorlottsag => 100;

        public override int MunkaraForditottIdo => Feladatok.Feladatok.Sum(f => f.ElkeszitesiIdo);

        public Viragkoto(int id, string nev) : base(id, nev) {}
    }
}