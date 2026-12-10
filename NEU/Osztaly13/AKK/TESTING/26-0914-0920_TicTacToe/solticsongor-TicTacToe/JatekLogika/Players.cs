namespace JatekLogika
{
    public class Players
    {
        public int PlayerTurn { get; init; }
        public string CharacterName { get; init; }
        // igaz, ha ez a jatekos kovetkezik
        public bool PlayerStep { get; set; }

        public Players(int playerTurn, string characterName)
        {
            if (string.IsNullOrWhiteSpace(characterName))
            {
                throw new ArgumentException("A játékos neve nem lehet üres!");
            }
            PlayerTurn = playerTurn;
            CharacterName = characterName.Trim();
        }

        // egy "sorszam;nev" formatumu CSV sor
        public Players(string datas)
        {
            string[] data = datas.Split(";");
            if (data.Length < 2 || !int.TryParse(data[0], out int turn))
            {
                throw new FormatException($"Hibás sor: '{datas}'");
            }
            if (string.IsNullOrWhiteSpace(data[1]))
            {
                throw new FormatException($"Hiányzó név: '{datas}'");
            }
            PlayerTurn = turn;
            CharacterName = data[1].Trim();
        }

        // az elso sor a fejlec (turn;name), azt es az ures sorokat kihagyja
        public static List<Players> LoadFromLines(IEnumerable<string> lines)
        {
            return lines
                .Skip(1)
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(line => new Players(line))
                .ToList();
        }

        public static List<Players> LoadFromFile(string path)
        {
            return LoadFromLines(File.ReadAllLines(path));
        }

        public override string ToString() => $"{PlayerTurn}: {CharacterName}";
    }
}
