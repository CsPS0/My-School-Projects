using GyogyfurdokLib;
using System.Collections.ObjectModel;

namespace GUI;

public class MainWindowViewModel
{
    public IFurdoStore api = new RestApiHandler();
    public List<Furdo> lista = [];

    public ObservableCollection<string> Megyek { get; } = [];

    public void Betolt()
    {
        lista = api.GetAll().ToList();
        Megyek.Clear();
        foreach (var m in lista.Select(x => x.Megye).Distinct().Order())
            Megyek.Add(m);
    }
}
