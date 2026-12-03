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

namespace WpfApp1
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

        private void Oblicz(object sender, RoutedEventArgs e)
        {
            double spalanie = 4.5;
            if (!double.TryParse(pd.Text, out double dystans) || !double.TryParse(cp.Text, out double CenaPaliwa)) {
                wynik.Text = "złe dane";
            }
            else
            {
                double sredniespalanie = (dystans * spalanie) / 100;

                wynik.Text = $"{((dystans * spalanie * CenaPaliwa) / 100)}";

            }



        }
    }
}