using System.Globalization;

namespace starTrekLib
{
    public class Tablak
    {
        public List<Faj> Fajok { get; } = [];
        public List<HajoOsztaly> HajoOsztalyok { get; } = [];
        public List<HajoSzerep> HajoSzerepek { get; } = [];
        public List<Urhajo> Urhajok { get; } = [];

        // 3. feladat
        public static Tablak Betolt(string mappa)
        {
            Tablak tablak = new Tablak();

            foreach (string[] m in Sorok(mappa, "fajok.csv"))
            {
                tablak.Fajok.Add(new Faj(int.Parse(m[0]), m[1].Trim()));
            }

            foreach (string[] m in Sorok(mappa, "hajo_szerepek.csv"))
            {
                tablak.HajoSzerepek.Add(new HajoSzerep(int.Parse(m[0]), m[1].Trim()));
            }

            foreach (string[] m in Sorok(mappa, "hajo_osztalyok.csv"))
            {
                tablak.HajoOsztalyok.Add(new HajoOsztaly(int.Parse(m[0]), m[1].Trim(), int.Parse(m[2])));
            }

            foreach (string[] m in Sorok(mappa, "urhajok.csv"))
            {
                tablak.Urhajok.Add(new Urhajo(int.Parse(m[0]), m[1].Trim(), m[2].Trim(), int.Parse(m[3]), int.Parse(m[4])));
            }

            tablak.KapcsolatokBeallitasa();
            return tablak;
        }

        private static IEnumerable<string[]> Sorok(string mappa, string fajlNev)
        {
            return File.ReadAllLines(Path.Combine(mappa, fajlNev))
                .Skip(1)
                .Where(sor => sor.Trim() != "")
                .Select(sor => sor.Split(';'));
        }

        // 1:N kapcsolatok: hajo_szerepek -> hajo_osztalyok, hajo_osztalyok -> urhajok, fajok -> urhajok
        private void KapcsolatokBeallitasa()
        {
            Dictionary<int, HajoSzerep> szerepek = HajoSzerepek.ToDictionary(sz => sz.SzerepId);
            Dictionary<int, HajoOsztaly> osztalyok = HajoOsztalyok.ToDictionary(o => o.OsztalyId);
            Dictionary<int, Faj> fajok = Fajok.ToDictionary(f => f.FajId);

            foreach (HajoOsztaly osztaly in HajoOsztalyok)
            {
                if (szerepek.TryGetValue(osztaly.SzerepId, out HajoSzerep? szerep))
                {
                    osztaly.Szerep = szerep;
                    szerep.HajoOsztalyok.Add(osztaly);
                }
            }

            foreach (Urhajo urhajo in Urhajok)
            {
                if (osztalyok.TryGetValue(urhajo.OsztalyId, out HajoOsztaly? osztaly))
                {
                    urhajo.Osztaly = osztaly;
                    osztaly.Urhajok.Add(urhajo);
                }

                if (fajok.TryGetValue(urhajo.FajId, out Faj? faj))
                {
                    urhajo.Faj = faj;
                    faj.Urhajok.Add(urhajo);
                }
            }
        }

        // 4. feladat
        public int EnterpriseDarab()
        {
            return Urhajok.Count(u => u.UrhajoNev.Contains("Enterprise"));
        }

        // 5. feladat
        public int OsztalyokSzerepSzerint(string szerepNev)
        {
            HajoSzerep? szerep = HajoSzerepek.FirstOrDefault(sz => sz.SzerepNev == szerepNev);

            if (szerep == null) return -1;

            return szerep.HajoOsztalyok.Count;
        }

        // 6. feladat
        public List<(string Nev, int Darab)> LegtobbHajosOsztalyok(int db)
        {
            return HajoOsztalyok
                .Select(o => (Nev: o.OsztalyNev, Darab: o.Urhajok.Count))
                .OrderByDescending(x => x.Darab)
                .Take(db)
                .ToList();
        }

        // 8. feladat
        public List<HajoSzerep> SzerepekRendezve()
        {
            StringComparer magyar = StringComparer.Create(new CultureInfo("hu-HU"), false);
            return HajoSzerepek.OrderBy(sz => sz.SzerepNev, magyar).ToList();
        }

        // 9. feladat
        public List<Urhajo> UrhajokSzerepSzerint(int szerepId)
        {
            return Urhajok.Where(u => u.Osztaly?.SzerepId == szerepId).ToList();
        }
    }
}
