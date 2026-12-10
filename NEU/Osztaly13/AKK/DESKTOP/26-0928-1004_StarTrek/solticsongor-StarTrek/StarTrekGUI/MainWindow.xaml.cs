using System.Windows;
using System.Windows.Controls;
using starTrekLib;

namespace StarTrekGUI
{
    public partial class MainWindow : Window
    {
        private readonly Tablak tablak = DataStore.Betolt();

        public MainWindow()
        {
            InitializeComponent();

            // 8. feladat
            cbSzerep.ItemsSource = tablak.SzerepekRendezve();
        }

        // 9. feladat
        private void CbSzerep_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AdatokElrejtese();

            if (cbSzerep.SelectedValue is int szerepId)
            {
                cbUrhajo.ItemsSource = tablak.UrhajokSzerepSzerint(szerepId);
                cbUrhajo.IsEnabled = true;
            }
        }

        // 10. feladat
        private void CbUrhajo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbUrhajo.SelectedItem is Urhajo urhajo)
            {
                txtOsztaly.Text = urhajo.Osztaly?.OsztalyNev ?? "";
                txtFaj.Text = urhajo.Faj?.FajNev ?? "";
                Lathatosag(Visibility.Visible);
            }
            else
            {
                AdatokElrejtese();
            }
        }

        private void AdatokElrejtese()
        {
            txtOsztaly.Text = "";
            txtFaj.Text = "";
            Lathatosag(Visibility.Hidden);
        }

        private void Lathatosag(Visibility lathato)
        {
            lblOsztaly.Visibility = lathato;
            txtOsztaly.Visibility = lathato;
            lblFaj.Visibility = lathato;
            txtFaj.Visibility = lathato;
        }
    }
}
