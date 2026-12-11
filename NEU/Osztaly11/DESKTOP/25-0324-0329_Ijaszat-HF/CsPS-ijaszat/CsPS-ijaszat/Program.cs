using ijaszatLib;

class Program
{
    static void Main()
    {
        // a csapat mindent a konzolra és a naplo.txt fájlba is kiír
        Ijaszok csapat = new Ijaszok("naplo.txt");

        // kezdő íjász paraméterek nélkül
        Ijasz kezdo = new Ijasz();
        csapat.Hozzaad(kezdo);
        csapat.Naplo($"Új kezdő íjász: {kezdo.Info()}");

        Random rnd = new Random();
        for (int i = 0; i < 3; i++)
        {
            int ugy = rnd.Next(3, 6);
            Ijasz ugyes = new Ijasz(ugy);
            csapat.Hozzaad(ugyes);
            csapat.Naplo($"Új ügyes íjász: {ugyes.Info()}");
        }

        csapat.Naplo("");
        csapat.Listaz();

        // addig lövetünk, hogy a kezdő íjász biztosan elfáradjon
        for (int kor = 1; kor <= 10; kor++)
        {
            csapat.Naplo($"\nLövetés mindenkivel ({kor}. kör):");
            csapat.LoMind();
        }

        csapat.Naplo("\nPihentetés mindenkivel:");
        csapat.PihentetMind();

        csapat.Naplo("\nLegügyesebb:");
        csapat.Naplo(csapat.Legugyesebb()?.Info() ?? "");

        csapat.Naplo("\nLegmagasabb szintű:");
        csapat.Naplo(csapat.LegmagasabbSzintu()?.Info() ?? "");
    }
}
