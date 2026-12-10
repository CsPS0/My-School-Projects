namespace starTrekLib
{
    public class Faj(int fajId, string fajNev)
    {
        public int FajId { get; } = fajId;
        public string FajNev { get; } = fajNev;
        public List<Urhajo> Urhajok { get; } = [];
    }
}
