using System.Windows;
using BorvidekLib;

namespace GUI;

public partial class MainWindow : Window
{
    RestApiHandler api = new();

    public MainWindow()
    {
        InitializeComponent();
        try
        {
            borregioCombo.ItemsSource = api.GetAll().Select(x => x.Borregio).Distinct().Order().ToList();
        }
        catch
        {
            MessageBox.Show("Nem sikerült elérni az API-t! Indítsd el előbb az API projektet.");
        }
    }

    private void Felvitel_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(idBox.Text) || string.IsNullOrWhiteSpace(nevBox.Text)
            || string.IsNullOrWhiteSpace(teljesBox.Text) || string.IsNullOrWhiteSpace(termoBox.Text)
            || borregioCombo.SelectedItem == null)
        {
            MessageBox.Show("Az első osztályú területen kívül minden mezőt ki kell tölteni!");
            return;
        }
        if (!int.TryParse(idBox.Text, out int id) || !int.TryParse(teljesBox.Text, out int teljes)
            || !int.TryParse(termoBox.Text, out int termo))
        {
            MessageBox.Show("Az ID, a teljes terület és a termőterület csak szám lehet!");
            return;
        }
        int? elsoOsztalyu = null;
        if (!string.IsNullOrWhiteSpace(elsoOsztalyuBox.Text))
        {
            if (!int.TryParse(elsoOsztalyuBox.Text, out int szam))
            {
                MessageBox.Show("Az első osztályú terület csak szám lehet!");
                return;
            }
            elsoOsztalyu = szam;
        }

        try
        {
            if (api.GetById(id) != null)
            {
                MessageBox.Show("Ilyen ID már szerepel az adatok között!");
                return;
            }
            bool siker = api.AddNew(new Borvidek()
            {
                Id = id,
                Nev = nevBox.Text,
                Borregio = (string)borregioCombo.SelectedItem,
                Teljes = teljes,
                ElsoOsztalyu = elsoOsztalyu,
                Termo = termo
            });
            MessageBox.Show(siker ? "Sikeres felvitel!" : "Nem sikerült a felvitel!");
        }
        catch
        {
            MessageBox.Show("Nem sikerült elérni az API-t!");
        }
    }
}
