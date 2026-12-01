using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Bufe
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Termek> termekek = new List<Termek>();
        int vegosszeg = 0;
        double kedvezmeny = 0;


        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            lblArKeszlet.Content = "";

            LoadFromFile("termekek.txt");
            lblTermekekSzama.Content = $"A büfé kínálatában {termekek.Count} termék szerepel.";

            //HashSet<string> kategoriak = new HashSet<string>();
            //foreach (var termek in termekek)
            //{
            //    kategoriak.Add(termek.Kategoria);
            //}
            //cboKategoria.ItemsSource = kategoriak;

            foreach (var termek in termekek)
            {
                if (!cboKategoria.Items.Contains(termek.Kategoria))
                {
                    cboKategoria.Items.Add(termek.Kategoria);
                }
            }
        }

        private void LoadFromFile(string filename)
        {
            using StreamReader sr = new StreamReader(filename);
            sr.ReadLine();
            while (!sr.EndOfStream)
            {
                termekek.Add(new Termek(sr.ReadLine()));
            }
        }

        private void cboKategoria_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cboKategoria.SelectedItem == null) return;

            lbxTermekek.Items.Clear();

            string kivalasztottKategoria = cboKategoria.SelectedItem.ToString();

            foreach (var termek in termekek)
            {
                if (termek.Kategoria ==  kivalasztottKategoria)
                {
                    lbxTermekek.Items.Add(termek);
                }
            }
            lbxTermekek.DisplayMemberPath = "Nev";

        }

        private void lbxTermekek_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbxTermekek.SelectedIndex == -1)
            {
                lblArKeszlet.Content = "";
                return;
            }

            //Termek kivalasztottTermek = (Termek)lbxTermekek.SelectedItem;
            Termek kivalasztottTermek = lbxTermekek.SelectedItem as Termek;
            lblArKeszlet.Content = $"Ár: {kivalasztottTermek.Ar} Ft | Készlet: {kivalasztottTermek.Keszlet} db";

            sldMennyiseg.Maximum = kivalasztottTermek.Keszlet;
            sldMennyiseg.Value = 0;
        }

        private void sldMennyiseg_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            lblMennyiseg.Content = (int)Math.Round(sldMennyiseg.Value, 0);

        }

        private void btnKosarba_Click(object sender, RoutedEventArgs e)
        {
            if (lbxTermekek.SelectedIndex == -1 || sldMennyiseg.Value == 0)  
            {
                MessageBox.Show("Kérem válasszon terméket és adja meg a mennyiséget!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Termek kivalasztottTermek = (Termek)lbxTermekek.SelectedItem;

            //lbxKosar.Items.Add(new KosarTermek() { Darab = int.Parse(lblMennyiseg.Content.ToString()), Termek = (Termek)lbxTermekek.SelectedItem });

            KosarTermek kosarTermek = new KosarTermek();
            kosarTermek.Darab = (int)Math.Round(sldMennyiseg.Value);
            kosarTermek.Termek = kivalasztottTermek;
            lbxKosar.Items.Add(kosarTermek);
            KosarAdatokFrissties();

            kivalasztottTermek.Keszlet -= kosarTermek.Darab;
            sldMennyiseg.Maximum = kivalasztottTermek.Keszlet;
            lblArKeszlet.Content = $"Ár: {kivalasztottTermek.Ar} Ft | Készlet: {kivalasztottTermek.Keszlet} db";

        }

        private void btnTorles_Click(object sender, RoutedEventArgs e)
        {
            if (lbxKosar.SelectedItem == null) return;

            if (MessageBox.Show("Biztosan törölni szeretné a kosárból a kiválasztott terméket?",
                            "Törlés?",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                foreach (var termek in termekek)
                {
                    if ((lbxKosar.SelectedItem as KosarTermek).Termek.Nev == termek.Nev)
                    {
                        termek.Keszlet += (lbxKosar.SelectedItem as KosarTermek).Darab;
                        break;
                    }
                }

                lbxKosar.Items.RemoveAt(lbxKosar.SelectedIndex);
                KosarAdatokFrissties();
            }
        }

        private void KosarAdatokFrissties()
        {
            
            foreach (var item in lbxKosar.Items)
            {
                vegosszeg += (item as KosarTermek).Darab * (item as KosarTermek).Termek.Ar;
            }

            lblVegosszeg.Content = $"Végösszeg: {vegosszeg} Ft";
            lblKedvezmeny.Content = $"Kedvezmény: {kedvezmeny} Ft";
            lblFizetendo.Content = $"Fizetendő: {vegosszeg - kedvezmeny} Ft";
        }

        private void btnBevalt_Click(object sender, RoutedEventArgs e)
        {
            if (tbxKupon.Text.ToLower() == "jedlik10")
            {
                kedvezmeny = vegosszeg * 0.1;
                MessageBox.Show("Sikeres kupon beváltás.");
                //KosarAdatokFrissties();

                lblKedvezmeny.Content = $"Kedvezmény: {kedvezmeny} Ft";
                lblFizetendo.Content = $"Fizetendő: {vegosszeg - kedvezmeny} Ft";
            }
            else
            {
                MessageBox.Show("Ércénytelen kuponkód!");
            }
        }

        private void btnRendeles_Click(object sender, RoutedEventArgs e)
        {
            if (String.IsNullOrWhiteSpace(tbxNev.Text))
            {
                MessageBox.Show("Töltse ki a név mezőt!");
                return;
            }

            if (lbxKosar.Items.Count == 0)
            {
                MessageBox.Show("Nincs egyetlen tétel sem a kosárban!");
                return;
            }
            string uzenet = $"Köszönjük a rendelést, {tbxNev.Text}\nTételek száma: {lbxKosar.Items.Count}\nFizetendő: {vegosszeg - kedvezmeny} Ft";
            MessageBox.Show(uzenet, "Sikeres rendelés leadás", MessageBoxButton.OK, MessageBoxImage.Information);
            lbxKosar.Items.Clear();
            vegosszeg = 0;
            kedvezmeny = 0;
            tbxKupon.Text = "";
            tbxNev.Text = "";
            KosarAdatokFrissties();
        }
    }
}