namespace KonyvtarLib;

public interface IKonyvtarStore
{
    IEnumerable<Konyvtar> GetAll();
    Konyvtar? GetById(int id);
    bool AddNew(Konyvtar konyvtar);
}
