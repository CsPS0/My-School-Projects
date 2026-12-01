namespace BorvidekLib;

public interface IBorvidekStore
{
    IEnumerable<Borvidek> GetAll();
    Borvidek? GetById(int id);
    bool AddNew(Borvidek borvidek);
}
