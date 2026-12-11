namespace Eletjatek;

public class EletjatekSzimulator
{
    private int[,] Matrix;
    private int OszlopokSzama;
    private int SorokSzama;

    public EletjatekSzimulator(int sorokSzama, int oszlopokSzama)
    {
        SorokSzama = sorokSzama;
        OszlopokSzama = oszlopokSzama;

        // két extra sor és oszlop: a külső cellák mindig 0 értékűek
        Matrix = new int[SorokSzama + 2, OszlopokSzama + 2];
        Random rnd = new Random();
        for (int i = 1; i <= SorokSzama; i++)
        {
            for (int j = 1; j <= OszlopokSzama; j++)
            {
                Matrix[i, j] = rnd.Next(0, 2);
            }
        }
    }

    private void Megjelenit()
    {
        if (!Console.IsOutputRedirected)
        {
            Console.Clear();
        }

        for (int i = 0; i < SorokSzama + 2; i++)
        {
            for (int j = 0; j < OszlopokSzama + 2; j++)
            {
                bool kulso = i == 0 || j == 0 || i == SorokSzama + 1 || j == OszlopokSzama + 1;
                if (kulso)
                {
                    Console.Write("X");
                }
                else
                {
                    Console.Write(Matrix[i, j] == 1 ? "S" : " ");
                }
            }
            Console.WriteLine();
        }
    }

    private void KovetkezoAllapot()
    {
        int[,] uj = new int[SorokSzama + 2, OszlopokSzama + 2];
        for (int i = 1; i <= SorokSzama; i++)
        {
            for (int j = 1; j <= OszlopokSzama; j++)
            {
                int szomszedok = 0;
                for (int di = -1; di <= 1; di++)
                {
                    for (int dj = -1; dj <= 1; dj++)
                    {
                        if (di == 0 && dj == 0) continue;
                        szomszedok += Matrix[i + di, j + dj];
                    }
                }

                if (Matrix[i, j] == 1)
                {
                    uj[i, j] = szomszedok == 2 || szomszedok == 3 ? 1 : 0;
                }
                else
                {
                    uj[i, j] = szomszedok == 3 ? 1 : 0;
                }
            }
        }
        Matrix = uj;
    }

    public void Run()
    {
        Megjelenit();
        KovetkezoAllapot();
        Thread.Sleep(500);
    }
}
