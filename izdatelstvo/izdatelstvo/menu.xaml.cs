using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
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
using System.Windows.Shapes;

namespace izdatelstvo
{
    /// <summary>
    /// Логика взаимодействия для menu.xaml
    /// </summary>
    public partial class menu : Window
    {
        public menu(string ConnectString)
        {
            InitializeComponent();
            this.ConnectString = ConnectString;
        }
        public string ConnectString;

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            string queryString = @"select ISBN,nazvanie_knigi from Knigi;";
            SqlConnection con=new SqlConnection(ConnectString);
            SqlCommand table=new SqlCommand(queryString, con);
            con.Open();
            SqlDataReader reader=table.ExecuteReader();
            DataTable dt=new DataTable();
            dt.Load(reader);
            dgMenu.ItemsSource = dt.DefaultView;
            reader.Close();
            con.Close();
        }

        private void kategir_Click(object sender, RoutedEventArgs e)
        {
            kategori kategori =new kategori(ConnectString); kategori.Show();
        }

        private void avt_Click(object sender, RoutedEventArgs e)
        {
            avtori avtori = new avtori(ConnectString); avtori.Show();
        }

        private void knig_Click(object sender, RoutedEventArgs e)
        {
            knigi knigi = new knigi(ConnectString); knigi.Show();
        }
        private void otchet_Click(object sender, RoutedEventArgs e)
        {
            otchet otchet = new otchet(ConnectString); otchet.Show();
        }
    }
}
