namespace GyogyfurdokLib;

public interface IFurdoStore
{
    bool AddNew(Furdo uj);
    IEnumerable<Furdo> GetAll();
    Furdo? GetById(int id);
}
