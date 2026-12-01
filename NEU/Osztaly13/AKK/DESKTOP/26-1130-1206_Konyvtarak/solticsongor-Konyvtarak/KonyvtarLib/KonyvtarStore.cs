namespace KonyvtarLib;

public class KonyvtarStore : IKonyvtarStore
{
    Dictionary<int, Konyvtar> _adat;

    public KonyvtarStore()
    {
        _adat = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "konyvtarak.csv"))
            .Skip(1)
            .Select(Konyvtar.CreateCSV)
            .ToDictionary(x => x.Id);
    }

    public IEnumerable<Konyvtar> GetAll()
    {
        return _adat.Values;
    }

    public Konyvtar? GetById(int id)
    {
        return _adat.GetValueOrDefault(id);
    }

    public bool AddNew(Konyvtar konyvtar)
    {
        return konyvtar.Ervenyes() && _adat.TryAdd(konyvtar.Id, konyvtar);
    }
}
