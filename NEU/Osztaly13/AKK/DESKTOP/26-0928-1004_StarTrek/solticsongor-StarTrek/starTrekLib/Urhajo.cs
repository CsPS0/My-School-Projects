namespace starTrekLib
{
    public class Urhajo(int urhajoId, string azonosito, string urhajoNev, int osztalyId, int fajId)
    {
        public int UrhajoId { get; } = urhajoId;
        public string Azonosito { get; } = azonosito;
        public string UrhajoNev { get; } = urhajoNev;
        public int OsztalyId { get; } = osztalyId;
        public int FajId { get; } = fajId;
        public HajoOsztaly? Osztaly { get; set; }
        public Faj? Faj { get; set; }
    }
}
