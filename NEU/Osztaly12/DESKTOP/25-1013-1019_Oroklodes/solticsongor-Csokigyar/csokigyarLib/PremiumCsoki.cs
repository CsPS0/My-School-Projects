namespace csokigyarLib
{
    public sealed class PremiumCsoki : Csoki
    {
        public PremiumCsoki(string csokifajta, IEnumerable<string> alapanyagok, int kakaoTartalom) : base(csokifajta, alapanyagok, kakaoTartalom)
        {
            // ha nem megy, hát nem megy
        }

        public override bool MegfeleloMinosegu => KakoTartalom switch
        {
            > 80 => true,
            >= 0 => false,
            _ => throw new SilanyMinosegException()
        };

        public override string ToString()
        {
            return $"Prémium {base.ToString()}";
        }
    }
}