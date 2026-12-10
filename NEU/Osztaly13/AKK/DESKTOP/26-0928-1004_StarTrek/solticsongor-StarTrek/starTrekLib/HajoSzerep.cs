namespace starTrekLib
{
    public class HajoSzerep(int szerepId, string szerepNev)
    {
        public int SzerepId { get; } = szerepId;
        public string SzerepNev { get; } = szerepNev;
        public List<HajoOsztaly> HajoOsztalyok { get; } = [];
    }
}
