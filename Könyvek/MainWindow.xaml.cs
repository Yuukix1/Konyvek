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
using System.IO;
using System.Text.Json;
using System.Text.Encodings.Web;
using System.Runtime.CompilerServices;

namespace Könyvek
{

    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Konyv> konyvek = new List<Konyv>();
        public MainWindow()
        {
            InitializeComponent();
            Load();
        }
        private void Load()
        {
            var konyvekString = File.ReadAllText("konyvek.json");
            var konyvtar = JsonSerializer.Deserialize<Konyvlista>(konyvekString);
            konyvek = konyvtar.konyvtar;
            dataGrid.ItemsSource = konyvek;
        }
        private void Hozzáadás_Click(object sender, RoutedEventArgs e)
        {
            Konyv uj = new Konyv(cimTextBox.Text, Szetvalaszt(szerzokTextBox.Text), new Kiado(kiadoNevTextBox.Text, int.Parse(kiadasEvTextBox.Text), kiadoOrszagTextBox.Text), int.Parse(oldalszamTextBox.Text), Szetvalaszt(kategoriakTextBox.Text), int.Parse(arTextBox.Text), elkeszultCheckBox.IsChecked == true);
            konyvek.Add(uj);
            dataGrid.Items.Refresh();
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fajlba = JsonSerializer.Serialize(new Konyvlista() { konyvtar = konyvek }, options);
            File.WriteAllText("konyvek.json", fajlba);
        }

        private void Módosítás_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Konyv)
            {
                var k = dataGrid.SelectedItem as Konyv;
                k.cim = cimTextBox.Text;
                k.szerzok = Szetvalaszt(szerzokTextBox.Text);
                k.kiado.nev = kiadoNevTextBox.Text;
                k.kiado.kiadas_ev = int.Parse(kiadasEvTextBox.Text);
                k.kiado.orszag = kiadoOrszagTextBox.Text;
                k.oldalszam = int.Parse(oldalszamTextBox.Text);
                k.kategoriak = Szetvalaszt(kategoriakTextBox.Text);
                k.ar = int.Parse(arTextBox.Text);
                k.elkeszult = elkeszultCheckBox.IsChecked == true;
                kiiras();
            }
        }
        private void Kivalasztas(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Konyv)
            {
                var k = dataGrid.SelectedItem as Konyv;
                cimTextBox.Text = k.cim;
                szerzokTextBox.Text = k.szerzok.ToString();
                kiadoNevTextBox.Text = k.kiado.nev;
                kiadasEvTextBox.Text = "" + k.kiado.kiadas_ev;
                kiadoOrszagTextBox.Text = k.kiado.orszag;
                oldalszamTextBox.Text = "" + k.oldalszam;
                kategoriakTextBox.Text = k.kategoriak.ToString();
                arTextBox.Text = "" + k.ar;
                elkeszultCheckBox.IsChecked = k.elkeszult;
            }
        }
        private void kiiras()
        {
            dataGrid.Items.Refresh();
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fajlba = JsonSerializer.Serialize(new Konyvlista() { konyvtar = konyvek }, options);
            File.WriteAllText("konyvek.json", fajlba);
        }
        private void Törlés_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Konyv)
            {
                var k = dataGrid.SelectedItem as Konyv;
                konyvek.Remove(k);
                kiiras();
            }

        }
        private Szoveglista Szetvalaszt(string szoveg)
        {
            Szoveglista lista = new Szoveglista();
            foreach (var elem in szoveg.Split(','))
            {
                if (elem.Trim() != "")
                {
                    lista.Add(elem.Trim());
                }
            }
            return lista;
        }
    }
}
