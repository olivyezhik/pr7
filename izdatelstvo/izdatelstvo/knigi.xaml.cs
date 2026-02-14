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
using System.Windows.Shapes;
using System.Data.SqlClient;
using System.Data;

namespace izdatelstvo
{
    /// <summary>
    /// Логика взаимодействия для knigi.xaml
    /// </summary>
    public partial class knigi : Window
    {
        public knigi(string ConnectString)
        {
            InitializeComponent();
            this.ConnectString = ConnectString;
        }
        public String ConnectString;

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            DataTable dt = new DataTable();

            string queryString = @"SELECT k.ISBN as SSN, k.Id_kategorii as [ID_категории], kat.Name_kategorii as [Название_категории],
                k.nazvanie_knigi as [Название_книги], k.kolichestvo_stranic as [Кол_во_страниц],
                k.annotaciya as Аннотация, k.tirag as Тираж, k.cena_exemplyara as Цена, k.avtorskii_znak as [Авт_знак],
                k.izdanie as Издание FROM Knigi k LEFT JOIN Kategorii kat ON k.Id_kategorii=kat.Id_kategori ORDER BY k.ISBN";
            SqlConnection con = new SqlConnection(ConnectString);
            SqlCommand table = new SqlCommand(queryString, con);
            con.Open();

            SqlDataReader reader = table.ExecuteReader();
            dt.Load(reader);
            dgknigi.ItemsSource = dt.DefaultView;
            reader.Close();
            con.Close();

            queryString = @"select Name_kategorii FROM kategorii;";
            con=new SqlConnection(ConnectString);
            table = new SqlCommand(queryString, con);
            con.Open() ;
            reader=table.ExecuteReader();
            while (reader.Read())
            {
                kateg.Items.Add(reader[0]);
            }
            reader.Close();
            con.Close();

            queryString = @"select FIO_avtora FROM Avtori;";
            con=new SqlConnection(ConnectString);
            table = new SqlCommand(queryString, con);
            con.Open();
            reader=table.ExecuteReader();
            while (reader.Read())
            {
                avtor.Items.Add(reader[0]);
            }
            reader.Close();
            con.Close();
        }

        private void add_Click(object sender, RoutedEventArgs e)
        {
            string categoryQuery = @"select Id_kategori from Kategorii where Name_kategorii='" + kateg.Text + "'";
            SqlConnection con1=new SqlConnection(ConnectString);
            SqlCommand cmdCategory=new SqlCommand(categoryQuery,con1);
            con1.Open();
            SqlDataReader reader1=cmdCategory.ExecuteReader();
            reader1.Read();
            int categoryId=Convert.ToInt32(reader1[0]);
            reader1.Close();
            con1.Close();

            string authorQuery = @"select Id_avtora FROM Avtori Where FIO_avtora='" + avtor.Text + "'";
            SqlConnection con2=new SqlConnection(ConnectString);
            SqlCommand cmdAuthor = new SqlCommand(authorQuery, con2);
            con2.Open();
            SqlDataReader reader2=cmdAuthor.ExecuteReader();
            reader2.Read();
            int authorId=Convert.ToInt32(reader2[0]);
            reader2.Close();
            con2.Close();

            string insertBookQuery = @"insert into Knigi(Id_kategorii, nazvanie_knigi, kolichestvo_stranic, annotaciya,
                tirag, cena_exemplyara, avtorskii_znak, izdanie)
                values (" + categoryId + ",'" + nazvknigi.Text + "','" + kolvostr.Text + "','"
                + annotsc.Text + "','" + tiraj.Text + "','" + cenaekz.Text.Replace("'", ".") + "','"
                + avtorzn.Text + "','" + izdan.Text + "')";
            SqlConnection con3=new SqlConnection(ConnectString);
            SqlCommand cmdInsertBook = new SqlCommand(insertBookQuery, con3);
            con3.Open();
            cmdInsertBook.ExecuteNonQuery();
            con3.Close();

            string getISBNquery = @"select max(ISBN) from Knigi";
            SqlConnection con4=new SqlConnection(ConnectString);
            SqlCommand cmdGetISBN=new SqlCommand(getISBNquery, con4);
            con4.Open();
            SqlDataReader reader4=cmdGetISBN.ExecuteReader();
            reader4.Read();
            int newISBN=Convert.ToInt32(reader4[0]);
            reader4.Close();
            con4.Close();

            string insertAuthorBookQuery = @"insert into Avtor_knigi (Id_avtora, gonorar_avtora, poryadkovii_nomer, ISBN)
                                    values (" + authorId + "," + gonorar.Text.Replace(",", ".") + ",1," + newISBN + ")";
            SqlConnection con5=new SqlConnection(ConnectString);
            SqlCommand cmdInsertAuthorBook=new SqlCommand(insertAuthorBookQuery, con5);
            con5.Open();
            cmdInsertAuthorBook.ExecuteNonQuery();
            con5.Close();

            DataTable dt=new DataTable();
            string queryString = @"SELECT k.ISBN as SSN, k.Id_kategorii as [ID_категории], kat.Name_kategorii as [Название_категории],
                k.nazvanie_knigi as [Название_книги], k.kolichestvo_stranic as [Кол_во_страниц],
                k.annotaciya as Аннотация, k.tirag as Тираж, k.cena_exemplyara as Цена, k.avtorskii_znak as [Авт_знак],
                k.izdanie as Издание FROM Knigi k LEFT JOIN Kategorii kat ON k.Id_kategorii=kat.Id_kategori ORDER BY k.ISBN";
            SqlConnection con6=new SqlConnection(ConnectString);
            SqlCommand table=new SqlCommand(queryString, con6);
            con6.Open();
            SqlDataReader reader6=table.ExecuteReader();
            dt.Load(reader6);
            dgknigi.ItemsSource = dt.DefaultView;
            reader6.Close();
            con6.Close();

            kateg.SelectedIndex = -1;
            nazvknigi.Clear();
            kolvostr.Clear();
            tiraj.Clear();
            cenaekz.Clear();
            annotsc.Clear();
            avtorzn.Clear();
            izdan.Clear();
            avtor.SelectedIndex = -1;
            gonorar.Clear();
        }

        private void upd_Click(object sender, RoutedEventArgs e)
        {
            if (dgknigi.SelectedItem == null) 
            {
                MessageBox.Show("Выберите книгу для изменения!");
                return;
            }

            DataRowView selectedRow = (DataRowView)dgknigi.SelectedItem;
            string isbn = selectedRow["SSN"].ToString();

            string categoryQuery = @"select Id_kategori from Kategorii where Name_kategorii='" + kateg.Text + "'";
            SqlConnection con1=new SqlConnection(ConnectString);
            SqlCommand cmdCategory=new SqlCommand(categoryQuery, con1);
            con1.Open();
            SqlDataReader reader1=cmdCategory.ExecuteReader();
            int categoryID = 0;
            if (reader1.Read())
            {
                categoryID = Convert.ToInt32(reader1[0]);
            }
            reader1.Close();
            con1.Close();

            string authorQuery = @"select Id_avtora from Avtori where FIO_avtora='" + avtor.Text + "'";
            SqlConnection con2 = new SqlConnection(ConnectString);
            SqlCommand cmdAuthor = new SqlCommand(authorQuery, con2);
            con2.Open();
            SqlDataReader reader2 = cmdAuthor.ExecuteReader();
            int authorID = 0;
            if (reader2.Read())
            {
                authorID = Convert.ToInt32(reader2[0]);
            }
            reader2.Close();
            con2.Close();

            string updateBookQuery = @"update Knigi set
            Id_kategorii=" + categoryID + ", nazvanie_knigi='" + nazvknigi.Text + "', kolichestvo_stranic =" + kolvostr.Text + "," +
            "annotaciya='" + annotsc.Text + "',tirag=" + tiraj.Text + ",cena_exemplyara=" + cenaekz.Text.Replace(",", ".") + "," +
            "avtorskii_znak='" + avtorzn.Text + "', izdanie=" + izdan.Text + " where ISBN=" + isbn;
            
            SqlConnection con3= new SqlConnection(ConnectString);
            SqlCommand cmdUpdateBook=new SqlCommand(updateBookQuery, con3);
            con3.Open();
            cmdUpdateBook.ExecuteNonQuery();
            con3.Close();

            string checkQuery = @"select count(*) from Avtor_knigi where ISBN=" + isbn + "and Id_avtora=" + authorID;
            SqlConnection con4= new SqlConnection(ConnectString);
            SqlCommand cmdCheck=new SqlCommand(checkQuery, con4);
            con4.Open();
            SqlDataReader reader4= cmdCheck.ExecuteReader();
            reader4.Read();
            int count=Convert.ToInt32(reader4[0]);
            reader4.Close();
            con4.Close();

            if (count > 0)
            {
                string updateHonorarQuery = @"update Avtor_knigi
                set gonorar_avtora=" + gonorar.Text.Replace(",", ".") + "where ISBN=" + isbn + "and Id_avtora=" + authorID;

                SqlConnection con7= new SqlConnection(ConnectString);
                SqlCommand cmdUpdateHonorarium = new SqlCommand(updateHonorarQuery, con7);
                con7.Open();
                int rowsUpdated = cmdUpdateHonorarium.ExecuteNonQuery();
                con7.Close();
            }
            else
            {
                string insertHonorarQuery = @"insert into Avtor_knigi (Id_avtora, gonorar_avtora, poryadkovii_nomer, ISBN)
                values (" + authorID + ", " + gonorar.Text.Replace(",", ".") + ", 1, " + isbn + ")";

                SqlConnection con6 = new SqlConnection(ConnectString);
                SqlCommand cmdInsertHonorarium = new SqlCommand(insertHonorarQuery, con6);
                con6.Open();
                cmdInsertHonorarium.ExecuteNonQuery();
                con6.Close();
                MessageBox.Show("Автор и гонорар добавлены к книге!");
            }

            DataTable dt = new DataTable();
            string queryString = @"SELECT k.ISBN as SSN, k.Id_kategorii as [ID_категории], kat.Name_kategorii as [Название_категории],
                k.nazvanie_knigi as [Название_книги], k.kolichestvo_stranic as [Кол_во_страниц],
                k.annotaciya as Аннотация, k.tirag as Тираж, k.cena_exemplyara as Цена, k.avtorskii_znak as [Авт_знак],
                k.izdanie as Издание FROM Knigi k LEFT JOIN Kategorii kat ON k.Id_kategorii=kat.Id_kategori ORDER BY k.ISBN";
            SqlConnection con5 = new SqlConnection(ConnectString);
            SqlCommand cmd5 = new SqlCommand(queryString, con5);
            con5.Open();
            SqlDataReader r5 = cmd5.ExecuteReader();
            dt.Load(r5);
            dgknigi.ItemsSource = dt.DefaultView;
            r5.Close();
            con5.Close();
        }

        private void del_Click(object sender, RoutedEventArgs e)
        {
            if (dgknigi.SelectedItem == null) return;
            DataRowView row = (DataRowView)dgknigi.SelectedItem;
            string isbn = row["SSN"].ToString();

            string deleteAuth = @"delete from Avtor_knigi where ISBN=" + isbn;
            SqlConnection con1=new SqlConnection(ConnectString);
            SqlCommand cmd1=new SqlCommand(deleteAuth, con1);
            con1.Open();
            cmd1.ExecuteNonQuery();
            con1.Close();

            string deleteBook = @"delete from Knigi where ISBN=" + isbn;
            SqlConnection con2=new SqlConnection(ConnectString);
            SqlCommand cmd2=new SqlCommand(deleteBook, con2);
            con2.Open();
            cmd2.ExecuteNonQuery();
            con2.Close();

            DataTable dt = new DataTable();
            string queryString = @"SELECT k.ISBN as SSN, k.Id_kategorii as [ID_категории], kat.Name_kategorii as [Название_категории],
                k.nazvanie_knigi as [Название_книги], k.kolichestvo_stranic as [Кол_во_страниц],
                k.annotaciya as Аннотация, k.tirag as Тираж, k.cena_exemplyara as Цена, k.avtorskii_znak as [Авт_знак],
                k.izdanie as Издание FROM Knigi k LEFT JOIN Kategorii kat ON k.Id_kategorii=kat.Id_kategori ORDER BY k.ISBN";
            SqlConnection con5 = new SqlConnection(ConnectString);
            SqlCommand cmd5 = new SqlCommand(queryString, con5);
            con5.Open();
            SqlDataReader r5 = cmd5.ExecuteReader();
            dt.Load(r5);
            dgknigi.ItemsSource = dt.DefaultView;
            r5.Close();
            con5.Close();

            kateg.SelectedIndex = -1;
            nazvknigi.Clear();
            kolvostr.Clear();
            tiraj.Clear();
            cenaekz.Clear();
            annotsc.Clear();
            avtorzn.Clear();
            izdan.Clear();
            avtor.SelectedIndex = -1;
            gonorar.Clear();
        }

        private void dgknigi_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgknigi.SelectedItem == null) return;

            DataRowView row=(DataRowView)dgknigi.SelectedItem;

            kateg.SelectedItem = row["Название_категории"].ToString();
            nazvknigi.Text = row["Название_книги"].ToString();
            kolvostr.Text = row["Кол_во_страниц"].ToString();
            annotsc.Text = row["Аннотация"].ToString();
            tiraj.Text = row["Тираж"].ToString();
            cenaekz.Text = row["Цена"].ToString();
            avtorzn.Text = row["Авт_знак"].ToString();
            izdan.Text = row["Издание"].ToString();

            string isbn = row["SSN"].ToString();
            gonorar.Clear();
            string query = @"select Avtori.FIO_avtora, Avtor_knigi.gonorar_avtora
                from Avtori, Avtor_knigi
                where Avtor_knigi.Id_avtora=Avtori.Id_avtora
                and Avtor_knigi.ISBN=" + isbn;
            SqlConnection con=new SqlConnection(ConnectString);
            SqlCommand cmd= new SqlCommand(query, con);
            con.Open();
            SqlDataReader reader=cmd.ExecuteReader();

            if (reader.Read())
            {
                string bookAuthor = reader[0].ToString();
                if (avtor.Items.Contains(bookAuthor))
                {
                    avtor.SelectedItem=bookAuthor;
                }
                gonorar.Text = reader[1].ToString();
            }
            else
            {
                avtor.SelectedIndex = -1;
            }
            reader.Close();
            con.Close();
        }
    }
}
