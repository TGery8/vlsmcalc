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

namespace vlsmcalc
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private int ipelso = 0;
        private int ipmasodik = 0;
        private int ipharmadik = 0;
        private int ipnegyedik = 0;
        private int szubnet = 0;
        private int host = 0;
        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(elso.Text, out int value))
            {
                if (value < 0 || value > 255)
                    MessageBox.Show("Az IP cím első elemének 0 és 255 közötti számnak kell lennie.");
                else
                    ipelso = value;
            }
            else
            {
                ipelso = 0;
            }
        }

        private void TextBox_TextChanged_1(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(masodik.Text, out int value))
            {
                if (value < 0 || value > 255)
                    MessageBox.Show("Az IP cím második elemének 0 és 255 közötti számnak kell lennie.");
                else
                    ipmasodik = value;
            }
            else
            {
                ipmasodik = 0;
            }
        }

        private void TextBox_TextChanged_2(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(harmadik.Text, out int value))
            {
                if (value < 0 || value > 255)
                    MessageBox.Show("Az IP cím harmadik elemének 0 és 255 közötti számnak kell lennie.");
                else
                    ipharmadik = value;
            }
            else
            {
                ipharmadik = 0;
            }
        }

        private void TextBox_TextChanged_3(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(negyedik.Text, out int value))
            {
                if (value < 0 || value > 255)
                    MessageBox.Show("Az IP cím negyedik elemének 0 és 255 közötti számnak kell lennie.");
                else
                    ipnegyedik = value;
            }
            else
            {
                ipnegyedik = 0;
            }
        }

        private void TextBox_TextChanged_4(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(otodik.Text, out int value))
            {
                if (value < 0 || value > 32)
                    MessageBox.Show("A prefixnek 0 és 32 közötti számnak kell lennie.");
                else
                    szubnet = value;
            }
            else
            {
                szubnet = 0;
            }
            host = 32 - szubnet;
        }

        private void szamolas_Click(object sender, RoutedEventArgs e)
        {
            if (ipelso == 0 && ipmasodik == 0 && ipharmadik == 0 && ipnegyedik == 0 && szubnet == 0)
            {
                MessageBox.Show("Kérem, adjon meg egy érvényes IP címet és prefixet.");
                return;
            }

            string elsoBinaris = Convert.ToString(ipelso, 2).PadLeft(8, '0');
            string masodikBinaris = Convert.ToString(ipmasodik, 2).PadLeft(8, '0');
            string harmadikBinaris = Convert.ToString(ipharmadik, 2).PadLeft(8, '0');
            string negyedikBinaris = Convert.ToString(ipnegyedik, 2).PadLeft(8, '0');

            MessageBox.Show($"IP cím decimális formátumban:\n{ipelso}.{ipmasodik}.{ipharmadik}.{ipnegyedik}");
            MessageBox.Show($"IP cím bináris formátumban:\n{elsoBinaris}.{masodikBinaris}.{harmadikBinaris}.{negyedikBinaris}");

            string szubnetDecim = string.Join(".", Enumerable.Range(0, 4).Select(i => (int)(Math.Pow(2, 8) - 1) << Math.Max(0, 8 - Math.Min(8, szubnet - i * 8)) & 255));

            MessageBox.Show($"Szubnet maszk:\n{szubnetDecim}");
        }

    }
}