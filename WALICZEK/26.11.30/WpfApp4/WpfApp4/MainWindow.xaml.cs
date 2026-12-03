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

namespace WpfApp4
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

        private void ANALIZUJ(object sender, RoutedEventArgs e)
        {
            string tekst = Tekst.Text; 
            wiersze.Text = $"{LiczbaWierszy(tekst)}";
            spacje.Text = $"{LiczbaSpacji(tekst)}";
            samogloski.Text = $"{LiczbaSamoglosek(tekst)}";
            spolgloski.Text = $"{LiczbaSpolglosek(tekst)}";
            duzelitery.Text = $"{LiczbaDuzychLiter(tekst)}";
            malelitery.Text = $"{LiczbaMalychLiter(tekst)}";
            znakispecjalne.Text = $"{LiczbaZnakowSpecjalnych(tekst)}";
            frazy.Text = $"{Frazy(tekst)}";
        }

        public int LiczbaWierszy(string tekst)
        {
            int liczbawierszy;
            liczbawierszy = tekst.Split("\n").Length;
            return liczbawierszy;
        }
        public int LiczbaSpacji(string tekst)
        {
            int liczbaspacji;
            liczbaspacji = tekst.Count(c => c == ' ');
            return liczbaspacji;
        }
        public int LiczbaSamoglosek(string tekst)
        {
            return tekst.Count(c => "aeiouóyąę".Contains(char.ToLowerInvariant(c)));
        }
        public int LiczbaSpolglosek(string tekst)
        {
            return tekst.Count(c => "bcćdfghjklłmnńprsśtwzźż".Contains(char.ToLowerInvariant(c)));
        }
        public int LiczbaDuzychLiter(string tekst)
        {
            return tekst.Count(c => "AĄBCĆDEĘFGHIJKLŁMNŃOÓPRSŚTUWYZŹŻ".Contains(c));
        }
        public int LiczbaMalychLiter(string tekst)
        {
            return tekst.Count(c => "aąbcćdeęfghijklłmnńoóprsśtuwyzźż".Contains(c));
        }
        public int LiczbaZnakowSpecjalnych(string tekst)
        {
            return tekst.Count(c => "~`!@#$%^&*()_-+={[}]|\\:;\"'<,>.?/".Contains(c));
        }
        public string Frazy(string tekst)
        {
            tekst = tekst.Trim().ToLower();
            if (string.IsNullOrEmpty(tekst) || tekst.Length < 3) return "Tekst jest za krótki (minimum 3 znaki).";

            var licznikFraz = new Dictionary<string, int>();

            for (int i = 0; i <= tekst.Length - 3; i++)
            {
                string fraza = tekst.Substring(i, 3);

                if (!fraza.All(char.IsLetter))
                    continue;

                if (licznikFraz.ContainsKey(fraza))
                    licznikFraz[fraza]++;
                else
                    licznikFraz[fraza] = 1;
            }
            var powtorzenia = licznikFraz.Where(x => x.Value > 1).OrderByDescending(x => x.Value).Select(x => $"\"{x.Key}\" — {x.Value} razy");

            if (!powtorzenia.Any())
                return "Brak powtarzających się 3-literowych fraz.";

                    
            return string.Join("," , powtorzenia);

        }
    }
}