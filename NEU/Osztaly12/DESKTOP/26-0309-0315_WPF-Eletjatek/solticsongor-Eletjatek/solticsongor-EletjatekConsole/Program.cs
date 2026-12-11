using Eletjatek;

EletjatekSzimulator szimulator = new EletjatekSzimulator(10, 10);

do
{
    szimulator.Run();
} while (Console.IsInputRedirected || !Console.KeyAvailable);
