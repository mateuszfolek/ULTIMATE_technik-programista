using System.Net;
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

namespace Kalkulator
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

        private void Oblicz_Click(object sender, RoutedEventArgs e)
        {
            if (!decimal.TryParse(Liczba1.Text, out decimal a) || !decimal.TryParse(Liczba2.Text, out decimal b)){
                Wynik.Text = "PODAJ POPRAWNE LICZBY";
                return;
            }
            string operacja = ((Button)sender).Content.ToString();
            decimal wynik;
            try
            {
                switch (operacja)
                {
                    case "+":wynik = a + b;break;
                    case "-":wynik = a - b;break;
                    case "*":wynik = a * b;break;
                    case "/": if (b == 0) { Wynik.Text = "Nie dziel Szlachcicu przez Zero"; return; } wynik = a / b; break;
                    default: return;
                }
                Wynik.Text = $"Wynik: {wynik}";
            }
            
            catch (System.OverflowException)
            {
                Wynik.Text = "Wynik poza zakresem";
            }

        }
    }
}