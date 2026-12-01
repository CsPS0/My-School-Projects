namespace BorvidekLib;

public class BorvidekStore : IBorvidekStore
{
    Dictionary<int, Borvidek> _adat;

    public BorvidekStore()
    {
        _adat = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "borvidek.csv"))
            .Skip(1)
            .Select(Borvidek.CreateCSV)
            .ToDictionary(x => x.Id);
    }

    public IEnumerable<Borvidek> GetAll()
    {
        return _adat.Values;
    }

    public Borvidek? GetById(int id)
    {
        return _adat.GetValueOrDefault(id);
    }

    public bool AddNew(Borvidek borvidek)
    {
        return borvidek.Nev != "" && borvidek.Borregio != "" && _adat.TryAdd(borvidek.Id, borvidek);
    }
}
