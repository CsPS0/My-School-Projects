using starTrekLib;

namespace StarTrekGUI
{
    public static class DataStore
    {
        // A CSV fájlokat a StarTrekGUI.csproj a kimeneti mappába másolja.
        public static Tablak Betolt() => Tablak.Betolt(AppContext.BaseDirectory);
    }
}
