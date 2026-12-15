using GyogyfurdokLib;

namespace API;

public class FurdoStore : IFurdoStore
{
    Dictionary<int, Furdo> _adat;
    public FurdoStore()
    {
        string fajl = Path.Combine(AppContext.BaseDirectory, "gyogyfurdok.csv");
        _adat = File.ReadLines(fajl).Skip(1)
        .Select(Furdo.Beolvas).ToDictionary(x => x.ID);
    }

    public IEnumerable<Furdo> GetAll() => _adat.Values;
    public Furdo? GetById(int id) => _adat.GetValueOrDefault(id);

    public bool AddNew(Furdo uj)
    {
        if (uj.ID <= 0 || string.IsNullOrEmpty(uj.Nev) || string.IsNullOrEmpty(uj.Telepules) || uj.Irsz <= 0 ||string.IsNullOrEmpty(uj.Megye))
        {
            return false;
        } return _adat.TryAdd(uj.ID, uj);
    }
}
