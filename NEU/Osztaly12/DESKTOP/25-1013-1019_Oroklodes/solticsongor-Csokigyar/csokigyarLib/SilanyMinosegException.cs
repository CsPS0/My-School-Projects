namespace csokigyarLib
{
    public class SilanyMinosegException : Exception
    {
        public SilanyMinosegException() : base("Nem igazi csoki!")
        {
            // ha nem megy, hát nem megy
        }
    }
}