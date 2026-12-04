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
using ZakladInterface.Tridy;

namespace ZakladInterface
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        IZarizeni[] zarizeni =
        {
            new Lampa(),
            new Ventilator(),
            new Projektor()
        };

        string[] nazvyZarizeni =
        {
            "Lampa",
            "Ventilátor",
            "Projektor"
        };

        public MainWindow()
        {
            InitializeComponent();

            AktualizujStav();
        }

        // Zapnutí vybraného zařízení
        private void BtnZapnout_Click(
            object sender, RoutedEventArgs e)
        {
            zarizeni[cmbZarizeni.SelectedIndex].Zapni();

            AktualizujStav();
        }

        // Vypnutí vybraného zařízení
        private void BtnVypnout_Click(
            object sender, RoutedEventArgs e)
        {
            zarizeni[cmbZarizeni.SelectedIndex].Vypni();

            AktualizujStav();
        }

        // Změna vybraného zařízení
        private void CmbZarizeni_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            // Ochrana při inicializaci okna
            if (txtStav == null)
                return;

            AktualizujStav();
        }

        // Zobrazení aktuálního stavu
        private void AktualizujStav()
        {
            IZarizeni vybraneZarizeni = zarizeni[cmbZarizeni.SelectedIndex];
            string stav = vybraneZarizeni.JeZapnuto ? "zapnutý" : "vypnutý";
            if (cmbZarizeni.SelectedIndex == 0)
                stav = vybraneZarizeni.JeZapnuto ? "zapnutá" : "vypnutá";
            txtStav.Text = $"{nazvyZarizeni[cmbZarizeni.SelectedIndex]} je {stav}.";

            StringBuilder prehled = new StringBuilder();
            for (int i = 0; i < zarizeni.Length; i++)
            {
                string stavZarizeni = zarizeni[i].JeZapnuto ? "Zapnuto" : "Vypnuto";
                prehled.AppendLine($"{nazvyZarizeni[i]}: {stavZarizeni}");
            }

            txtPrehled.Text = prehled.ToString().TrimEnd();
        }
    }
}