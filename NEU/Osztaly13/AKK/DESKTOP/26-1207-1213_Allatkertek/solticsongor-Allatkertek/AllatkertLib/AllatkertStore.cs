namespace AllatkertLib;

public class AllatkertStore : IAllatkertStore
{
    Dictionary<int, Allatkert> _adat;

    public AllatkertStore()
    {
        _adat = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "allatkertek.csv"))
            .Skip(1)
            .Select(x => new Allatkert(x))
            .ToDictionary(x => x.Id);
    }

    public IEnumerable<Allatkert> GetAll()
    {
        return _adat.Values;
    }

    public Allatkert? GetById(int id)
    {
        return _adat.GetValueOrDefault(id);
    }

    public bool AddNew(Allatkert allatkert)
    {
        return allatkert.Ervenyes() && _adat.TryAdd(allatkert.Id, allatkert);
    }
}
