using System.Windows;
using KonyvtarLib;

namespace GUI;

public partial class MainWindow : Window
{
    RestApiHandler api = new();

    public MainWindow()
    {
        InitializeComponent();
        try
        {
            megyeCombo.ItemsSource = api.GetAll().Select(x => x.MegyeNev).Distinct().Order().ToList();
        }
        catch
        {
            MessageBox.Show("Nem sikerült elérni az API-t! Indítsd el előbb az API projektet.");
        }
    }

    private void Felvitel_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(idBox.Text, out int id))
        {
            MessageBox.Show("Az ID csak szám lehet!");
            return;
        }
        if (!Konyvtar.JoNev(nevBox.Text, 5))
        {
            MessageBox.Show("A könyvtár neve nagybetűvel kezdődjön, és legalább 5 karakter hosszú legyen!");
            return;
        }
        if (!int.TryParse(irszBox.Text, out int irsz) || !Konyvtar.JoIrsz(irsz))
        {
            MessageBox.Show("Az irányítószám 4 jegyű szám legyen!");
            return;
        }
        if (!Konyvtar.JoNev(telepulesBox.Text, 2))
        {
            MessageBox.Show("A település neve nagybetűvel kezdődjön, és legalább 2 karakter hosszú legyen!");
            return;
        }
        if (megyeCombo.SelectedItem == null)
        {
            MessageBox.Show("Válassz megyét!");
            return;
        }

        try
        {
            if (api.GetById(id) != null)
            {
                MessageBox.Show("Ilyen ID már szerepel az adatok között!");
                return;
            }
            bool siker = api.AddNew(new Konyvtar()
            {
                Id = id,
                KonyvtarNev = nevBox.Text,
                Irsz = irsz,
                TelepulesNev = telepulesBox.Text,
                MegyeNev = (string)megyeCombo.SelectedItem
            });
            MessageBox.Show(siker ? "Sikeres felvitel!" : "Nem sikerült a felvitel!");
        }
        catch
        {
            MessageBox.Show("Nem sikerült elérni az API-t!");
        }
    }
}
