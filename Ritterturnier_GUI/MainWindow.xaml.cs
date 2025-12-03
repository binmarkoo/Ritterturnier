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
using Ritterturnier;

namespace Ritterturnier_GUI
{
    public partial class MainWindow : Window
    {
        Teilnehmerliste Turnier = new Teilnehmerliste();

        Filehandling Filehandling = new Filehandling();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(NameInput.Text) || string.IsNullOrWhiteSpace(TelefonnummerInput.Text) || string.IsNullOrWhiteSpace(RufnameInput.Text) || string.IsNullOrWhiteSpace(WaffeInput.Text))
            {
                MessageBox.Show("Bitte füllen Sie alle leeren Felder aus!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                string name = NameInput.Text;
                string telefonnummer = TelefonnummerInput.Text;
                string rufname = RufnameInput.Text;

                Ritter ritter = new Ritter(name, telefonnummer, rufname);

                if (KnappeCheckBox.IsChecked == true && !string.IsNullOrWhiteSpace(KnappeNameInput.Text) && !string.IsNullOrWhiteSpace(KnappePhoneInput.Text))
                {
                    int ausbildungsgrad = (int)KnappeSlider.Value;
                    Knappe knappe = new Knappe(KnappeNameInput.Text, telefonnummer, ausbildungsgrad);
                    ritter.addKnappe(knappe);
                }

                else if(KnappeCheckBox.IsChecked == true && (string.IsNullOrWhiteSpace(KnappeNameInput.Text) || string.IsNullOrWhiteSpace(KnappePhoneInput.Text)))
                {
                    MessageBox.Show("Bitte füllen Sie alle leeren Felder aus!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }

                if (Waffenart.Text == "Keule")
                {
                    Waffe waffe = new Keule(WaffeInput.Text);
                    ritter.addWaffe(waffe);
                }

                else if (Waffenart.Text == "Lanze")
                {
                    Waffe waffe = new Lanze(WaffeInput.Text);
                    ritter.addWaffe(waffe);
                }

                else if (Waffenart.Text == "Schwert")
                {
                    Waffe waffe = new Schwert(WaffeInput.Text);
                    ritter.addWaffe(waffe);
                }

                Turnier.addTeilnehmer(ritter);
                ResultTextBlock.Text = Turnier.listeAlleTeilnehmer();

                ClearAll();
            }
        }

        private void Save_File(object sender, RoutedEventArgs e)
        {
            Filehandling.writeToFile(Turnier);
            Teilnehmer teilnehmer = new Teilnehmer();
        }

        private void Load_File(object sender, RoutedEventArgs e)
        {
            if (Filehandling.readFromFile() == null)
            {
                MessageBox.Show("File nicht vorhanden", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                Turnier = Filehandling.readFromFile();
                ResultTextBlock.Text = Turnier.listeAlleTeilnehmer();
            }
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            KnappeNameLabel.IsEnabled = true;
            KnappePhoneLabel.IsEnabled = true;
            KnappeGradLabel.IsEnabled = true;
            KnappeNameInput.IsEnabled = true;
            KnappePhoneInput.IsEnabled = true;
            KnappeSlider.IsEnabled = true;
        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            KnappeNameLabel.IsEnabled = false;
            KnappePhoneLabel.IsEnabled = false;
            KnappeGradLabel.IsEnabled = false;
            KnappeNameInput.IsEnabled = false;
            KnappePhoneInput.IsEnabled = false;
            KnappeSlider.IsEnabled = false;
        }

        private void ClearAll()
        {
            NameInput.Clear();
            TelefonnummerInput.Clear();
            RufnameInput.Clear();
            WaffeInput.Clear();
            Waffenart.SelectedIndex = 0;
            KnappeNameInput.Clear();
            KnappePhoneInput.Clear();
            KnappeSlider.Value = 0;
            KnappeCheckBox.IsChecked = false;
        }
    }
}