using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Lejatszasilista
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Zene> zenek = new List<Zene>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            StreamReader sr = new StreamReader("zenek.txt");
            sr.ReadLine();
            while (!sr.EndOfStream)
            {
                zenek.Add(new Zene(sr.ReadLine()));
            }

            HashSet<string> mufajok = new HashSet<string>();
            foreach (var item in zenek)
            {
                mufajok.Add(item.Mufaj);
            }
            cboMufaj.ItemsSource = mufajok;
        }

        private void cboMufaj_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cboMufaj.SelectedItem == null)
            {
                return;
            }

            ZenetarFrissit();

        }

        private void ZenetarFrissit()
        {
            lbxZenetar.Items.Clear();
            foreach (var item in zenek)
            {
                if (item.Mufaj == cboMufaj.SelectedItem.ToString() && item.HosszMasodperc < sldMaxHossz.Value * 60)
                {
                    lbxZenetar.Items.Add(item);
                }
            }
            if (lbxZenetar.Items.Count > 0)
            {
                btnHozzaad.IsEnabled = true;
            }
            else
            {
                btnHozzaad.IsEnabled = false;
            }
        }

        private void sldMaxHossz_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            lblMaxHossz.Content = sldMaxHossz.Value.ToString();

            ZenetarFrissit();
        }

        private void btnHozzaad_Click(object sender, RoutedEventArgs e)
        {
            if (lbxZenetar.SelectedItem == null)
            {
                return;
            }
            if (!lbxLista.Items.Contains(lbxZenetar.SelectedItem))
            {
                lbxLista.Items.Add((Zene)lbxZenetar.SelectedItem);
            }

            ListaAdatokFrissit();
        }

        private void ListaAdatokFrissit()
        {
            int teljesHossz = 0;
            foreach (var item in lbxLista.Items)
            {
                teljesHossz += ((Zene)item).HosszMasodperc;
            }
            lblDarab.Content = $"Számok száma: {lbxLista.Items.Count} db";
            lblTeljesHossz.Content = $"Teljes hossz: {MasodpercString(teljesHossz)}";
        }

        private string MasodpercString(int masodperc)
        {
            int perc = masodperc / 60;
            masodperc -= perc * 60;

            return $"{perc:d2}:{masodperc:d2}";
        }

        private void btnEltavolit_Click(object sender, RoutedEventArgs e)
        {
            if (lbxLista.SelectedItem == null) { return; }

            lbxLista.Items.Remove(lbxLista.SelectedItem);
            ListaAdatokFrissit();
        }

        private void btnUrites_Click(object sender, RoutedEventArgs e)
        {
            lbxLista.Items.Clear();
            ListaAdatokFrissit();
        }

        private void btnMentes_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbxListaNev.Text))
            {
                MessageBox.Show("Kérem adja meg a lista nevét!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            string fajlnev = tbxListaNev.Text + ".txt";
            
            using StreamWriter sw = new StreamWriter(fajlnev);
            foreach (Zene item in lbxLista.Items)
            {

                sw.WriteLine($"{item.Eloado};{item.Cim};{item.Hossz}");
            }
            MessageBox.Show("A lista sikeres elmentve!", "Mentés", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void lbxZenetar_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (lbxZenetar.SelectedItem == null)
            {
                return;
            }
            if (!lbxLista.Items.Contains(lbxZenetar.SelectedItem))
            {
                lbxLista.Items.Add((Zene)lbxZenetar.SelectedItem);
            }

            ListaAdatokFrissit();
        }
    }
}
