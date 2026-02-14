using System;
using System.Collections.Generic;
using System.ComponentModel;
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
    /// Логика взаимодействия для kategori.xaml
    /// </summary>
    public partial class kategori : Window
    {
        public kategori(string ConnectString)
        {
            InitializeComponent();
            this.ConnectString = ConnectString;
        }
        public String ConnectString;

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            string queryString = @"Select * from Kategorii;";
            SqlConnection con=new SqlConnection(ConnectString);
            SqlCommand table=new SqlCommand(queryString, con);
            con.Open();
            SqlDataReader reader=table.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reader);
            dgkategorii.ItemsSource = dt.DefaultView;
            reader.Close();
            con.Close();

            ID.Visibility = Visibility.Hidden;
        }

        private void add_Click(object sender, RoutedEventArgs e)
        {
            if (kateg.Text != "")
            {
                String quertString = @"insert into Kategorii (Name_kategorii) values('" + kateg.Text + "');";

                SqlConnection con = new SqlConnection(ConnectString);
                SqlCommand insert = new SqlCommand(quertString, con); con.Open();
                insert.ExecuteNonQuery();
                con.Close();

                string queryString1 = @"select * from Kategorii;";
                SqlConnection con1 = new SqlConnection(ConnectString);
                SqlCommand table = new SqlCommand(queryString1, con1);
                con1.Open();
                SqlDataReader reader = table.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(reader);

                dgkategorii.ItemsSource = dt.DefaultView;

                reader.Close();
                con1.Close();
                kateg.Clear();
            }
            else
            {
                MessageBox.Show("Введите значение в поле", "Новая категория не введена", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void dgkategorii_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(dgkategorii.SelectedItem!= null)
            {
                DataRowView row=(DataRowView)dgkategorii.SelectedItem;
                ID.Text= row["Id_kategori"].ToString();
                kateg.Text=row["Name_kategorii"].ToString();
            }
        }

        private void upd_Click(object sender, RoutedEventArgs e)
        {
            string updateQuery = @"UPDATE Kategorii
                        SET Name_kategorii='" + kateg.Text + "'WHERE Id_kategori=" + ID.Text + ";";
            SqlConnection con = new SqlConnection(ConnectString);
            SqlCommand update = new SqlCommand(updateQuery, con);
            con.Open();
            update.ExecuteNonQuery();
            con.Close();
            string queryString1 = @"select * from Kategorii;";
            SqlConnection con1 = new SqlConnection(ConnectString);
            SqlCommand table = new SqlCommand(queryString1, con1);
            con1.Open();
            SqlDataReader reader = table.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reader);
            dgkategorii.ItemsSource = dt.DefaultView;
            reader.Close();
            con1.Close();
            kateg.Clear();
            ID.Clear();
            dgkategorii.SelectedItem = null;
        }

        private void del_Click(object sender, RoutedEventArgs e)
        {
            string deleteQuery = @"DELETE FROM Kategorii WHERE Id_kategori=" + ID.Text + ";";
            SqlConnection con = new SqlConnection(ConnectString);
            SqlCommand delete = new SqlCommand(deleteQuery, con);
            con.Open();
            delete.ExecuteNonQuery();
            con.Close();
            string queryString1 = @"select * from Kategorii;";
            SqlConnection con1 = new SqlConnection(ConnectString);
            SqlCommand table = new SqlCommand(queryString1, con1);
            con1.Open();
            SqlDataReader reader = table.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reader);
            dgkategorii.ItemsSource = dt.DefaultView;
            reader.Close();
            con1.Close();
            kateg.Clear();
            ID.Clear();
            dgkategorii.SelectedItem = null;
        }
    }
}
