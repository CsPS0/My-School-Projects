using GyogyfurdokLib;
using System.Windows;

namespace GUI
{
    public partial class MainWindow : Window
    {
        MainWindowViewModel vm = new();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = vm;
            try { vm.Betolt(); }
            catch { MessageBox.Show("Nem érhető el az API!"); }
        }

        private void Felvitel_Click(object sender, RoutedEventArgs e)
        {
            string nev = nevBox.Text.Trim();
            string telepules = telepulesBox.Text.Trim();

            if (nev.Length < 5 || !char.IsUpper(nev[0]))
            { MessageBox.Show("A fürdő neve nagybetűvel kezdődjön, és legalább 5 karakter legyen!"); return; }

            if (telepules.Length < 2 || !char.IsUpper(telepules[0]))
            { MessageBox.Show("A település neve nagybetűvel kezdődjön, és legalább 2 karakter legyen!"); return; }

            if (!int.TryParse(irszBox.Text, out int irsz) || irsz < 1000 || irsz > 9999)
            { MessageBox.Show("Az irányítószám 4 jegyű szám legyen!"); return; }

            if (!int.TryParse(idBox.Text, out int id))
            { MessageBox.Show("Az ID csak szám lehet!"); return; }

            if (megyeCombo.SelectedItem == null)
            { MessageBox.Show("Válassz megyét!"); return; }

            try
            {
                if (vm.api.GetById(id) != null)
                { MessageBox.Show("Ilyen ID már van!"); return; }

                var uj = new Furdo { ID = id, Nev = nev, Telepules = telepules, Irsz = irsz, Megye = (string)megyeCombo.SelectedItem };
                MessageBox.Show(vm.api.AddNew(uj) ? "Sikeres felvitel!" : "Hiba!");
                vm.Betolt();
            }
            catch { MessageBox.Show("Nem érhető el az API!"); }
        }
    }
}
