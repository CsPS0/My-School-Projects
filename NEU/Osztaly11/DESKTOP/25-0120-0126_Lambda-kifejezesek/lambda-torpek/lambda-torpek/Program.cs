#region files
string[] file = File.ReadAllLines("torpek.txt");
List<Smurf> Smurfs = new List<Smurf>();

for (int i = 1; i < file.Length; i++)
{
    string[] attr = file[i].Split(';');
    string name = attr[0];
    string clan = attr[1];
    string sex = attr[2];
    int weight = int.Parse(attr[3]);
    int height = int.Parse(attr[4]);
    Smurfs.Add(new Smurf(name, clan, sex, weight, height));
}
#endregion

#region 2.fel
int list_ct = 0;
for (int i = 0; i < Smurfs.Count; i++)
{
    list_ct++;
}
Console.WriteLine($"2. feladat: Az állományban található törpék száma: {list_ct} db");
#endregion

#region 3.fel
double smurf_avg = 0;
for (int i = 0;i < Smurfs.Count; i++)
{
    smurf_avg += Smurfs[i].Weight;
}
smurf_avg /= (Smurfs.Count);
Console.WriteLine($"3. feladat: A törpék átlagos súlya: {Math.Round(smurf_avg, 1)} kg");
#endregion

#region 4.fel
int hgst_smf = int.MinValue;
string hgst_smf_name = "";
string hgst_smf_clan = "";
string hgst_smf_sex = "";
int hgst_smf_weight = 0;

for (int i = 0;i < Smurfs.Count ; i++)
{
    if (Smurfs[i].Height > hgst_smf)
    {
        hgst_smf = Smurfs[i].Height;
        hgst_smf_name = Smurfs[i].Name;
        hgst_smf_clan = Smurfs[i].Clan;
        hgst_smf_sex = Smurfs[i].Sex;
        hgst_smf_weight = Smurfs[i].Weight;
    }
}
Console.WriteLine($"4. feladat: A legmagasabb törpe adatai: \n\t Név: {hgst_smf_name} \n\t Klán: {hgst_smf_clan} \n\t Nem: {(hgst_smf_sex == "F" ? "férfi" : "nő")} \n\t Súly: {hgst_smf_weight} kg \n\t Magasság: {hgst_smf} cm");
#endregion

#region 5.fel
Console.Write("5. feladat: A klán neve: ");
string clan_inp = Convert.ToString(Console.ReadLine()!);

// Any() megáll az első találatnál
bool byClan = Smurfs.Any(s => s.Clan.ToLower() == clan_inp.ToLower());
if (byClan)
{
    Console.WriteLine($"\t Van {clan_inp} nevű klánba tartozó törpe.");
}
else
{
    Console.WriteLine($"\t Nincs {clan_inp} nevű klánba tartozó törpe.");
}
#endregion

#region 6.fel
double min_tti = Smurfs.Min(s => s.Tti);
Console.WriteLine($"6. feladat: A legkisebb TTI érték: {Math.Round(min_tti, 2)}");
#endregion

#region 7.fel
List<string> women = Smurfs.Where(s => s.Sex == "N").Select(s => $"{s.Name} ({s.Clan})").ToList();
Console.WriteLine($"7. feladat: Nőnemű törpék: {string.Join(", ", women)}");
#endregion

#region 8.fel
Console.WriteLine("8. feladat: Résztvevők:");
Smurfs.OrderBy(s => s.Clan).ThenBy(s => s.Name).ToList().ForEach(s => Console.WriteLine($"\t {s.Name} ({s.Clan})"));
#endregion

#region 9.fel
List<string> clans = Smurfs.Select(s => s.Clan).Distinct().ToList();
Console.WriteLine($"9. feladat: Klánok: {string.Join(", ", clans)}");
#endregion

#region 10.fel
Console.WriteLine("10. feladat: A 3 legnagyobb TTI-vel rendelkező törpe:");
Smurfs.OrderByDescending(s => s.Tti).Take(3).ToList().ForEach(s => Console.WriteLine($"\t {s.Name} ({s.Clan})"));
#endregion

#region 11.fel
Console.WriteLine($"11. feladat: Nőnemű törpék száma: {Smurfs.Count(s => s.Sex == "N")} db");
#endregion

#region 12.fel
Console.WriteLine($"12. feladat: A Kova klánba tartozó törpék száma: {Smurfs.Count(s => s.Clan == "Kova")} db");
#endregion

#region 13.fel
Console.WriteLine($"13. feladat: Az Acél klánba tartozó nőnemű törpék száma: {Smurfs.Count(s => s.Clan == "Acél" && s.Sex == "N")} db");
#endregion

#region 14.fel
Console.WriteLine($"14. feladat: A törpék átlagos TTI-je: {Math.Round(Smurfs.Average(s => s.Tti), 2)}");
#endregion

#region 15.fel
Console.WriteLine($"15. feladat: A férfi törpék átlagos TTI-je: {Math.Round(Smurfs.Where(s => s.Sex == "F").Average(s => s.Tti), 2)}");
#endregion

#region 16.fel
Smurf min_tti_smf = Smurfs.MinBy(s => s.Tti)!;
Console.WriteLine($"16. feladat: A legkisebb TTI-vel rendelkező törpe: {min_tti_smf.Name} ({min_tti_smf.Clan})");
#endregion

#region 17.fel
Console.WriteLine($"17. feladat: A legkisebb súlyú férfi törpe súlya: {Smurfs.Where(s => s.Sex == "F").Min(s => s.Weight)} kg");
#endregion

#region 18.fel
Smurf hgst_woman = Smurfs.Where(s => s.Sex == "N").MaxBy(s => s.Height)!;
Console.WriteLine($"18. feladat: A legmagasabb nőnemű törpe adatai: \n\t Név: {hgst_woman.Name} \n\t Klán: {hgst_woman.Clan} \n\t Súly: {hgst_woman.Weight} kg \n\t Magasság: {hgst_woman.Height} cm");
#endregion

#region 19.fel
Console.WriteLine($"19. feladat: {(Smurfs.Any(s => s.Tti > 40) ? "Van" : "Nincs")} olyan törpe, akinek 40-nél nagyobb a TTI-je.");
#endregion

#region 20.fel
Console.WriteLine($"20. feladat: {(Smurfs.Any(s => s.Clan == "Kova" && s.Sex == "N") ? "Jött" : "Nem jött")} női törpe a Kova klánból.");
#endregion

#region 21.fel
int diff = Smurfs.Count(s => s.Sex == "F") - Smurfs.Count(s => s.Sex == "N");
Console.WriteLine($"21. feladat: A férfi és női törpék számának különbsége: {diff}");
#endregion

#region 22.fel
Console.WriteLine("22. feladat: Klánonként magasság szerint csökkenő sorrendben:");
Smurfs.OrderBy(s => s.Clan).ThenByDescending(s => s.Height).ToList().ForEach(s => Console.WriteLine($"\t {s.Clan}: {s.Name} ({s.Height} cm)"));
#endregion

#region 23.fel
Console.WriteLine("23. feladat: Előbb a nők, majd a férfiak, névsorban:");
Smurfs.OrderBy(s => s.Sex == "N" ? 0 : 1).ThenBy(s => s.Name).ToList().ForEach(s => Console.WriteLine($"\t {s.Name} ({s.Sex})"));
#endregion

#region 24.fel
Console.WriteLine($"24. feladat: Különböző testsúlyok száma: {Smurfs.Select(s => s.Weight).Distinct().Count()}");
#endregion

#region 25.fel
Console.WriteLine("25. feladat: Az 5 legalacsonyabb férfi törpe:");
Smurfs.Where(s => s.Sex == "F").OrderBy(s => s.Height).Take(5).ToList().ForEach(s => Console.WriteLine($"\t {s.Name} ({s.Height} cm)"));
#endregion

public record Smurf(string Name, string Clan, string Sex, int Weight, int Height)
{
    public double Tti => Weight / Math.Pow(Height / 100.0, 2);
}