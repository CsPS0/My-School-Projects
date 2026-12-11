using ijaszLib;

// a konzolos tesztprogram mindent a naplo.txt fájlba is kiír
StreamWriter naplo = new StreamWriter("naplo.txt");
void Kiir(string szoveg)
{
    Console.WriteLine(szoveg);
    naplo.WriteLine(szoveg);
}

List<Ijasz> _lista = new();
Random rnd = new Random();

// kezdő íjász paraméterek nélkül
Ijasz kezdo = new Ijasz();
_lista.Add(kezdo);
Kiir("Új kezdő íjász: " + kezdo.Info());

// ügyes íjászok, az ügyesség 3 és 5 közötti véletlen érték
for (int i = 0; i < 3; i++)
{
    Ijasz ugyes = new Ijasz(rnd.Next(3, 6));
    _lista.Add(ugyes);
    Kiir("Új ügyes íjász: " + ugyes.Info());
}

foreach (var ijasz in _lista)
{
    Kiir("");
    Kiir("Íjász: " + ijasz.Info());
    // addig lő, amíg el nem fárad
    while (ijasz.Lo())
    {
        Kiir("Sikeres lövés! " + ijasz.Info());
    }
    Kiir("Túl fáradt, pihennie kell. " + ijasz.Info());
    Kiir("Az íjász pihen egy kicsit...");
    ijasz.Pihen();
    Kiir("Pihent: " + ijasz.Info());
}

naplo.Close();
