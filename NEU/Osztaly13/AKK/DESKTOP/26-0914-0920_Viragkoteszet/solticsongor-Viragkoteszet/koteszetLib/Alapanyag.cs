namespace koteszetLib
{
    public class Alapanyag
    {
        public string Azonosito { get; }
        public string Nev { get; }
        public int Ar { get; }
        public int ElkeszitesiIdo { get; }

        public Alapanyag(string azonosito, string nev, int ar, int elkeszitesiIdo)
        {
            Azonosito = azonosito;
            Nev = nev;
            Ar = ar;
            ElkeszitesiIdo = elkeszitesiIdo;
        }

        public static Alapanyag Parse(string sor)
        {
            string[] adatok = sor.Split(';');
            return new Alapanyag(adatok[0], adatok[1], int.Parse(adatok[2]), int.Parse(adatok[3]));
        }
    }
}
