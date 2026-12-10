using System.Windows;
using AllatkertLib;

namespace GUI;

public partial class MainWindow : Window
{
    RestApiHandler api = new();

    public MainWindow()
    {
        InitializeComponent();
        try
        {
            regioCombo.ItemsSource = api.GetAll().Select(x => x.Regio).Distinct().Order().ToList();
        }
        catch
        {
            MessageBox.Show("Nem sikerült elérni az API-t! Indítsd el előbb az API projektet.");
        }
    }

    private void Felvitel_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(idBox.Text) || string.IsNullOrWhiteSpace(nevBox.Text)
            || string.IsNullOrWhiteSpace(teruletBox.Text) || string.IsNullOrWhiteSpace(allatokBox.Text)
            || regioCombo.SelectedItem == null)
        {
            MessageBox.Show("A védett fajok számán kívül minden mezőt ki kell tölteni!");
            return;
        }
        if (!int.TryParse(idBox.Text, out int id) || !int.TryParse(teruletBox.Text, out int terulet)
            || !int.TryParse(allatokBox.Text, out int allatok))
        {
            MessageBox.Show("Az ID, a teljes terület és az állatok száma csak szám lehet!");
            return;
        }
        int? vedett = null;
        if (!string.IsNullOrWhiteSpace(vedettBox.Text))
        {
            if (!int.TryParse(vedettBox.Text, out int szam))
            {
                MessageBox.Show("A védett fajok száma csak szám lehet!");
                return;
            }
            vedett = szam;
        }

        try
        {
            if (api.GetById(id) != null)
            {
                MessageBox.Show("Ilyen ID már szerepel az adatok között!");
                return;
            }
            bool siker = api.AddNew(new Allatkert()
            {
                Id = id,
                AllatkertNev = nevBox.Text,
                Regio = (string)regioCombo.SelectedItem,
                TeljesTerulet = terulet,
                AllatokSzama = allatok,
                VedettFajok = vedett
            });
            MessageBox.Show(siker ? "Sikeres felvitel!" : "Nem sikerült a felvitel!");
        }
        catch
        {
            MessageBox.Show("Nem sikerült elérni az API-t!");
        }
    }
}
