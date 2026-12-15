namespace GyogyfurdokLib
{
    public class Furdo
    {
        public int ID { get; set; }
        public string Nev { get; set; } = "";
        public string Telepules { get; set; } = "";
        public int Irsz { get; set; }
        public string Megye { get; set; } = "";

        public static Furdo Beolvas(string sor)
        {
            string[] d = sor.Split(";");
            return new Furdo
            {
                ID = int.Parse(d[0]),
                Nev = d[1],
                Telepules = d[2],
                Irsz = int.Parse(d[3]),
                Megye = d[4],
            };
        }
    }
}
