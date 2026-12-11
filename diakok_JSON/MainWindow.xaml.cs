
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
using System.Text.Json;
using System.IO;
using System.Text.Encodings.Web;

namespace diakok_JSON
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Diak> diakok = new List<Diak>();

        public MainWindow()
        {
            InitializeComponent();
            Load();
        }

        private void Load()
        {
            string filePath = System.IO.Path.Combine(
                AppContext.BaseDirectory,
                "diakok.json");

            string diakokstring = File.ReadAllText(filePath);
            diakok = JsonSerializer.Deserialize<List<Diak>>(diakokstring)
                ?? new List<Diak>();

            dataGrid.ItemsSource = diakok;
        }
        private void kiiras()
        {
            dataGrid.Items.Refresh();
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string filePath = System.IO.Path.Combine(
                AppContext.BaseDirectory,
                "diakok.json");
            string fajlba = JsonSerializer.Serialize(diakok, options);
            File.WriteAllText(filePath, fajlba);
        }
        private void BetoltesButton_Click(object sender, RoutedEventArgs e)
        {
            string filePath = System.IO.Path.Combine(
                AppContext.BaseDirectory,
                "diakok.json");

            if (!File.Exists(filePath))
            {
                MessageBox.Show("Nem található a diakok.json fájl.");
                return;
            }

            Load();
            MessageBox.Show("Betöltve: diakok.json");
        }
        private void MentesButton_Click(object sender, RoutedEventArgs e)
        {
            kiiras();
            MessageBox.Show("Mentve: diakok.json");
        }
        private void HozzaadButton_Click(object sender, RoutedEventArgs e)
        {
            string vezeteknev = vezeteknevTextBox.Text;
            string keresztnev = keresztnevTextBox.Text;
            string telefonszam = telefonszamTextBox.Text;
            string emailcim = emailcimTextBox.Text;
            string telefonTipus = telefonTipusComboBox.SelectedItem.ToString();
            int zsebpénz = int.Parse(zsebpénzTextBox.Text);
            Nev nev = new Nev(vezeteknev, keresztnev);
            Diak ujDiak = new Diak(nev, telefonszam, emailcim, zsebpénz, telefonTipus);
            diakok.Add(ujDiak);
            kiiras();
        }
        private void ModositasButton_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Diak selectedDiak)
            {
                string vezeteknev = vezeteknevTextBox.Text;
                string keresztnev = keresztnevTextBox.Text;
                string telefonszam = telefonszamTextBox.Text;
                string emailcim = emailcimTextBox.Text;
                string telefonTipus = telefonTipusComboBox.SelectedItem.ToString();
                int zsebpénz = int.Parse(zsebpénzTextBox.Text);
                Nev nev = new Nev(vezeteknev, keresztnev);
                selectedDiak.név = nev;
                selectedDiak.telefonszám = telefonszam;
                selectedDiak.emailcím = emailcim;
                selectedDiak.zsebpénz = zsebpénz;
                selectedDiak.telefonTípus = telefonTipus;
                kiiras();
            }
        }

        private void dataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGrid.SelectedItem is Diak selectedDiak)
            {
                vezeteknevTextBox.Text = selectedDiak.név.vezeteknev;
                keresztnevTextBox.Text = selectedDiak.név.keresztnev;
                telefonszamTextBox.Text = selectedDiak.telefonszám;
                emailcimTextBox.Text = selectedDiak.emailcím;
                zsebpénzTextBox.Text = selectedDiak.zsebpénz.ToString();

                telefonTipusComboBox.SelectedItem = telefonTipusComboBox.Items
                    .OfType<ComboBoxItem>()
                    .FirstOrDefault(item => item.Content?.ToString() == selectedDiak.telefonTípus);
            }
        }

        private void TorlesButton_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Diak selectedDiak)
            {
                diakok.Remove(selectedDiak);
                kiiras();
                dataGrid.SelectedItem = null;
            }
        }
    }
}