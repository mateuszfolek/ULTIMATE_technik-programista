using System.Diagnostics.Metrics;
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

namespace WpfApp3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static Random rand = new Random();
        public MainWindow()
        {
            InitializeComponent();
        }
        private void GenerujHaslo(object sender, RoutedEventArgs e)
        {
            Lista.Items.Clear();
            string litery = "abcdefghijklmnopqrstuvwxyz";
            string dużelitery = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string alfanumeryczne = "1234567890";
            string znakispecjalne = "!@#$%^&*()_+";
            List<char> znakiwylosowane = new List<char>();
            List<char> wynik = new List<char>();
            int ilosc = 0;
            while(ilosc < 5)
            {
                while (znakiwylosowane.Count < 3)
                {
                    char litera = litery[rand.Next(litery.Length)];
                    if (!znakiwylosowane.Contains(litera)) znakiwylosowane.Add(litera);
                }
                while (znakiwylosowane.Count < 6)
                {
                    char litera = dużelitery[rand.Next(dużelitery.Length)];
                    if (!znakiwylosowane.Contains(litera)) znakiwylosowane.Add(litera);
                }
                while (znakiwylosowane.Count < 9)
                {
                    char litera = alfanumeryczne[rand.Next(alfanumeryczne.Length)];
                    if (!znakiwylosowane.Contains(litera)) znakiwylosowane.Add(litera);
                }
                while (znakiwylosowane.Count < 12)
                {
                    char litera = znakispecjalne[rand.Next(znakispecjalne.Length)];
                    if (!znakiwylosowane.Contains(litera)) znakiwylosowane.Add(litera);
                }

                while (wynik.Count < 12)
                {
                    char litera = znakiwylosowane[rand.Next(znakispecjalne.Count())];
                    if (!wynik.Contains(litera)) wynik.Add(litera);
                }

                Lista.Items.Add(string.Join("",wynik));
                wynik.Clear();
                znakiwylosowane.Clear();
                ilosc++;
            }
        }
    }
}