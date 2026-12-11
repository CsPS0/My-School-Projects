namespace koteszetLib
{
    public class Termek : ITermek
    {
        public int Id { get; }
        public string Tipus { get; }
        public string Megnevezes { get; }
        public int Ar { get; }
        public int ElkeszitesiIdo { get; }

        public Dictionary<string, int> SzuksegesAlapanyagok { get; }

        public Termek(int id, string tipus, string megnevezes,
            Dictionary<string, int> szuksegesAlapanyagok, Katalogus alapanyagokKatalogusa)
        {
            Id = id;
            Tipus = tipus;
            Megnevezes = megnevezes;
            SzuksegesAlapanyagok = szuksegesAlapanyagok;

            foreach (var (alapanyagAzonosito, mennyiseg) in SzuksegesAlapanyagok)
            {
                var alapanyag = alapanyagokKatalogusa[alapanyagAzonosito];
                Ar += alapanyag.Ar * mennyiseg;
                ElkeszitesiIdo += alapanyag.ElkeszitesiIdo * mennyiseg;
            }
        }

        public static Termek Parse(string sor, Katalogus alapanyagokKatalogusa)
        {
            var adatok = sor.Split(';');
            var szuksegesAlapanyagok = new Dictionary<string, int>();
            for (int i = 3; i < adatok.Length; i += 2)
            {
                szuksegesAlapanyagok.Add(adatok[i], int.Parse(adatok[i + 1]));
            }

            return new Termek(int.Parse(adatok[0]), adatok[1], adatok[2], szuksegesAlapanyagok, alapanyagokKatalogusa);
        }

        public override string ToString()
        {
            return $"- {Megnevezes}, elkészítési idő: {ElkeszitesiIdo} perc, ár: {Ar} Ft";
        }
    }
}
