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
    /// Логика взаимодействия для avtori.xaml
    /// </summary>
    public partial class avtori : Window
    {
        public avtori(string ConnectString)
        {
            InitializeComponent();
            this.ConnectString = ConnectString;
        }
        public String ConnectString;

        private void add_Click(object sender, RoutedEventArgs e)
        {
            if(MessageBox.Show("Вы уверены, что хотите добавить нового автора?", "Добавление автора", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                if (FIOavtora.Text != "" || domtelephone.Text != "" || konyelephone.Text != "" || serianomerpasporta.Text != "" || datavidachi.Text != "" || kemvidan.Text != "" || gorod.Text != "" || address.Text != "" || inn.Text != "")
                {
                    String quertString = @"insert into Avtori (FIO_avtora, dom_tel_avt, kont_tel_avt, sn_pasp_avt, data_pasp_avt, mest_pasp_avt, gorod_avtora, adres_avtora, INN_avtora) 
                            values('" + FIOavtora.Text + "', '" + domtelephone.Text + "', '" + konyelephone.Text + "', '" + serianomerpasporta.Text + "', '" + datavidachi.Text + "', '" + kemvidan.Text + "', '" + gorod.Text + "', '" + address.Text + "', '" + inn.Text + "');";

                    SqlConnection con = new SqlConnection(ConnectString);
                    SqlCommand insert = new SqlCommand(quertString, con); con.Open();
                    insert.ExecuteNonQuery();
                    con.Close();

                    string queryString1 = @"select * from Avtori;";
                    SqlConnection con1 = new SqlConnection(ConnectString);
                    SqlCommand table = new SqlCommand(queryString1, con1);
                    con1.Open();
                    SqlDataReader reader = table.ExecuteReader();

                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    dgavtori.ItemsSource = dt.DefaultView;

                    reader.Close();
                    con1.Close();
                    FIOavtora.Clear();
                    domtelephone.Clear();
                    konyelephone.Clear();
                    serianomerpasporta.Clear();
                    datavidachi.Clear();
                    kemvidan.Clear();
                    gorod.Clear();
                    address.Clear();
                    inn.Clear();
                }
                else
                {
                    MessageBox.Show("Введите значения в поля", "Новай автор не введен", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Отмена");
            }
        }

        private void upd_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите изменить информацию автора?", "Изменение автора", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                if (FIOavtora.Text != "" || domtelephone.Text != "" || konyelephone.Text != "" || serianomerpasporta.Text != "" || datavidachi.Text != "" || kemvidan.Text != "" || gorod.Text != "" || address.Text != "" || inn.Text != "" || id.Text != "")
                {
                    string updateQuery = @"UPDATE Avtori
                        SET FIO_avtora='" + FIOavtora.Text + "',dom_tel_avt='" + domtelephone.Text + "',kont_tel_avt='" + konyelephone.Text + "',sn_pasp_avt='" + serianomerpasporta.Text +
                        "',data_pasp_avt='" + datavidachi.Text + "',mest_pasp_avt='" + kemvidan.Text + "',gorod_avtora='" + gorod.Text + "',adres_avtora='" + address.Text + "',INN_avtora='" + inn.Text + "'WHERE Id_avtora=" + id.Text + ";";
                    SqlConnection con = new SqlConnection(ConnectString);
                    SqlCommand update = new SqlCommand(updateQuery, con);
                    con.Open();
                    update.ExecuteNonQuery();
                    con.Close();
                    string queryString1 = @"select * from Avtori;";
                    SqlConnection con1 = new SqlConnection(ConnectString);
                    SqlCommand table = new SqlCommand(queryString1, con1);
                    con1.Open();
                    SqlDataReader reader = table.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dgavtori.ItemsSource = dt.DefaultView;
                    reader.Close();
                    con1.Close();
                    FIOavtora.Clear();
                    domtelephone.Clear();
                    konyelephone.Clear();
                    serianomerpasporta.Clear();
                    datavidachi.Clear();
                    kemvidan.Clear();
                    gorod.Clear();
                    address.Clear();
                    inn.Clear();
                    id.Clear();
                    dgavtori.SelectedItem = null;
                }
                else
                {
                    MessageBox.Show("Введите значения в поля", "Информация об авторе не введена", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Отмена");
            }
        }

        private void del_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите удалить автора?", "Удаление автора", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                if (id.Text != "")
                {
                    string deleteQuery = @"DELETE FROM Avtori WHERE Id_avtora=" + id.Text + ";";
                    SqlConnection con = new SqlConnection(ConnectString);
                    SqlCommand delete = new SqlCommand(deleteQuery, con);
                    con.Open();
                    delete.ExecuteNonQuery();
                    con.Close();
                    string queryString1 = @"select * from Avtori;";
                    SqlConnection con1 = new SqlConnection(ConnectString);
                    SqlCommand table = new SqlCommand(queryString1, con1);
                    con1.Open();
                    SqlDataReader reader = table.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dgavtori.ItemsSource = dt.DefaultView;
                    reader.Close();
                    con1.Close();
                    FIOavtora.Clear();
                    domtelephone.Clear();
                    konyelephone.Clear();
                    serianomerpasporta.Clear();
                    datavidachi.Clear();
                    kemvidan.Clear();
                    gorod.Clear();
                    address.Clear();
                    inn.Clear();
                    id.Clear();
                    dgavtori.SelectedItem = null;
                }
                else
                {
                    MessageBox.Show("Введите значение в поле", "ID автора не введен", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Отмена");
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            string queryString = @"select 
                Id_avtora as [ID автора],
                FIO_avtora as [ФИО автора],
                dom_tel_avt as [Домашний телефон],
                kont_tel_avt as [Контактный телефон],
                sn_pasp_avt as [Серия и номер паспорта],
                data_pasp_avt as [Дата выдачи паспорта],
                mest_pasp_avt as [Кем выдан],
                gorod_avtora as [Город],
                adres_avtora as [Адрес],
                INN_avtora as [ИНН]
            from Avtori;";
            SqlConnection con = new SqlConnection(ConnectString);
            SqlCommand table = new SqlCommand(queryString, con);
            con.Open();
            SqlDataReader reader = table.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reader);
            dgavtori.ItemsSource = dt.DefaultView;
            reader.Close();
            con.Close();
        }

        private void dgavtori_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgavtori.SelectedItem != null)
            {
                DataRowView row = (DataRowView)dgavtori.SelectedItem;
                id.Text = row["Id_avtora"].ToString();
                FIOavtora.Text = row["FIO_avtora"].ToString();
                domtelephone.Text = row["dom_tel_avt"].ToString();
                konyelephone.Text = row["kont_tel_avt"].ToString();
                serianomerpasporta.Text = row["sn_pasp_avt"].ToString();
                datavidachi.Text = row["data_pasp_avt"].ToString();
                kemvidan.Text = row["mest_pasp_avt"].ToString();
                gorod.Text = row["gorod_avtora"].ToString();
                address.Text = row["adres_avtora"].ToString();
                inn.Text = row["INN_avtora"].ToString();
            }
        }
    }
}
