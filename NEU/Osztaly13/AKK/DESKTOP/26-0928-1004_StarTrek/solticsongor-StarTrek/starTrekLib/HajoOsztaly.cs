namespace starTrekLib
{
    public class HajoOsztaly(int osztalyId, string osztalyNev, int szerepId)
    {
        public int OsztalyId { get; } = osztalyId;
        public string OsztalyNev { get; } = osztalyNev;
        public int SzerepId { get; } = szerepId;
        public HajoSzerep? Szerep { get; set; }
        public List<Urhajo> Urhajok { get; } = [];
    }
}
