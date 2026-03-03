using System;
using System.Collections.Generic;
using System.Data;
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
using MySql.Data.MySqlClient;

namespace WpfApp2
{
    /// <summary>
    /// MainWindow.xaml etkileşim mantığı
    /// </summary>
    public partial class MainWindow : Window
    {

        MySqlConnection con = new MySqlConnection("Server=localhost;Database=ogretmenler;Uid=root;Pwd="); 
        MySqlCommand cmd;
        MySqlDataAdapter adapter;
        DataTable dt;










        public MainWindow()
        {
            InitializeComponent();
        }
    }
}
