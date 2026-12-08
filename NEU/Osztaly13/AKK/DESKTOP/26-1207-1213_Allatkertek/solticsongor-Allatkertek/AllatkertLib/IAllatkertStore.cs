namespace AllatkertLib;

public interface IAllatkertStore
{
    IEnumerable<Allatkert> GetAll();
    Allatkert? GetById(int id);
    bool AddNew(Allatkert allatkert);
}
