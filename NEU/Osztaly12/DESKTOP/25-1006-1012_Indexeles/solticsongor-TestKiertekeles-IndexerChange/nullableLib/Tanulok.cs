namespace nullableLib
{
    public class Tanulok
    {
        // A fájl sorrendjében: null, ha a tanuló hiányzott (";;;;;" sor)
        public List<Tanulo?> Lista = new List<Tanulo?>();

        public bool LetezikFajl { get; private set; }
        public bool MegirtaATesztet => Lista.Count > 0;
        public IEnumerable<Tanulo> Jelenlevok => Lista.OfType<Tanulo>();
        public int JelenlevokSzama => Jelenlevok.Count();
        public int HianyzokSzama => Lista.Count(t => t == null);

        public Tanulok(string filenev)
        {
            if (File.Exists(filenev))
            {
                LetezikFajl = true;
                string[] sorok = File.ReadAllLines(filenev);
                for (int i = 1; i < sorok.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(sorok[i]))
                    {
                        continue;
                    }
                    string[] adatok = sorok[i].Split(';');
                    if (string.IsNullOrWhiteSpace(adatok[0]))
                    {
                        Lista.Add(null);
                    }
                    else
                    {
                        Lista.Add(new Tanulo(sorok[i]));
                    }
                }
            }
        }

        // Indexer: a megadott nevű, tesztet megíró tanuló, vagy null, ha nincs ilyen
        public Tanulo? this[string nev]
        {
            get
            {
                return Jelenlevok.FirstOrDefault(t => string.Equals(t.Nev, nev, StringComparison.OrdinalIgnoreCase));
            }
        }

        public int HanyanOldottakMeg(int feladat)
        {
            return Jelenlevok.Count(t => t.Pontok[feladat] != null);
        }

        public double? AtlagPontszam(int feladat)
        {
            return Jelenlevok
                .Where(t => t.Pontok[feladat] != null)
                .Average(t => t.Pontok[feladat]);
        }

        public int HanyanNemAdtakBe(int feladat)
        {
            return Jelenlevok.Count(t => t.Pontok[feladat] == null);
        }
    }
}
