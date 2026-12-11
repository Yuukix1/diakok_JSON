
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
            dataGrid.Items.Refresh();
        }
    }
}