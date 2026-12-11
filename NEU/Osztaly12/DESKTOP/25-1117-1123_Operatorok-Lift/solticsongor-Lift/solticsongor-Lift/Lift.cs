namespace solticsongor_Lift
{
    internal class Lift : IMozog
    {
        public static readonly Random random = new Random();
        public readonly int maxEmelet;
        public int aktualisEmelet { get; set; }

        public Lift(int emeletekSzama)
        {
            this.maxEmelet = emeletekSzama;
            this.aktualisEmelet = random.Next(1, emeletekSzama + 1);
        }

        public void Lefele()
        {
            if (random.Next(1, 101) == 1)
            {
                throw new Exception("A lift elromlott");
            }

            if (aktualisEmelet == 1)
            {
                throw new HibasIranyException("A lift már így is a legalsó emeleten van, nem mehet lejjebb!");
            }
            aktualisEmelet--;
        }

        public void Felfele()
        {
            if (random.Next(1, 101) == 1)
            {
                throw new Exception("A lift elromlott");
            }

            if (aktualisEmelet == maxEmelet)
            {
                throw new HibasIranyException($"A lift már így is a legfelső ({maxEmelet}.) emeleten van, nem mehet feljebb!");
            }
            aktualisEmelet++;
        }

        public override string ToString()
        {
            return $"A lift a(z) {aktualisEmelet}. emeleten van ({maxEmelet} emeletes).";
        }
    }
}