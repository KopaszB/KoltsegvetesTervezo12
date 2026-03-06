using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KoltsegvetesTervezo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Bevetel> bevetelek = new List<Bevetel>();
        List<Kiadas> kiadasok = new List<Kiadas>();
        static int teljesOsszeg = 0;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btn_bevHozzaad_Click(object sender, RoutedEventArgs e)
        {
            string leiras = tbx_bevForras.Text;
            int osszeg = int.Parse(tbx_bevOsszeg.Text);
            var ujBevetel = new Bevetel(leiras, osszeg);
            bevetelek.Add(ujBevetel);
            teljesOsszeg = teljesOsszeg + osszeg;
        }

        private void btn_kiadHozzaad_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
