namespace ijaszatLib
{
    public class Ijaszok
    {
        readonly List<Ijasz> ijaszLista;
        readonly string naploFajl;

        public Ijaszok(string naploFajl = "naplo.txt")
        {
            ijaszLista = new List<Ijasz>();
            this.naploFajl = naploFajl;
            File.WriteAllText(naploFajl, "");
        }

        // kiírja a szöveget a konzolra, és a naplófájlba is elmenti
        public void Naplo(string szoveg)
        {
            Console.WriteLine(szoveg);
            File.AppendAllText(naploFajl, szoveg + Environment.NewLine);
        }

        public void Hozzaad(Ijasz ijasz)
        {
            ijaszLista.Add(ijasz);
        }

        public void LoMind()
        {
            foreach (var ijasz in ijaszLista)
            {
                bool siker = ijasz.Lo();
                Naplo(siker
                    ? $"Lövés sikeres: {ijasz.Info()}"
                    : $"Túl fáradt, pihennie kell: {ijasz.Info()}");
            }
        }

        public void PihentetMind()
        {
            foreach (var ijasz in ijaszLista)
            {
                ijasz.Pihen();
                Naplo($"Az íjász pihen egy kicsit... Pihent: {ijasz.Info()}");
            }
        }

        public void Listaz()
        {
            Naplo("Íjász lista:");
            foreach (var ijasz in ijaszLista)
            {
                Naplo(ijasz.Info());
            }
        }

        public Ijasz Legugyesebb()
        {
            return ijaszLista.OrderByDescending(i => i.Ugyesseg).FirstOrDefault();
        }

        public Ijasz LegmagasabbSzintu()
        {
            return ijaszLista.OrderByDescending(i => i.Szint).FirstOrDefault();
        }

        public int Letszam => ijaszLista.Count;
    }
}