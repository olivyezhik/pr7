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
using System.IO;

namespace izdatelstvo
{
    /// <summary>
    /// Логика взаимодействия для otchet.xaml
    /// </summary>
    public partial class otchet : Window
    {
        public otchet(string ConnectString)
        {
            InitializeComponent();
            this.ConnectString = ConnectString;
        }
        public String ConnectString;

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            string queryString = @"select
                    k.ISBN as 'ISBN',
                    k.nazvanie_knigi as 'Название книги',
                    kat.Name_kategorii as 'Категория',
                    k.kolichestvo_stranic as 'Страниц',
                    k.tirag as 'Тираж',
                    k.cena_exemplyara 'Цена',
                    (k.tirag * k.cena_exemplyara) as 'Стоимость тиража',
                    k.izdanie as 'Издание',
                    STRING_AGG(a.FIO_avtora, ', ') as 'Авторы'
                FROM Knigi k
                JOIN Kategorii kat ON k.Id_kategorii = kat.Id_kategori
                LEFT JOIN Avtor_knigi ak ON k.ISBN = ak.ISBN
                LEFT JOIN Avtori a ON ak.Id_avtora = a.Id_avtora
                GROUP BY k.ISBN, k.nazvanie_knigi, kat.Name_kategorii, k.kolichestvo_stranic,
                         k.tirag, k.cena_exemplyara, k.izdanie
                ORDER BY k.nazvanie_knigi";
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

        private void zagr_Click(object sender, RoutedEventArgs e)
        {
            DataTable dt = new DataTable();
            string queryString = @"select
                    k.ISBN as 'ISBN',
                    k.nazvanie_knigi as 'Название книги',
                    kat.Name_kategorii as 'Категория',
                    k.kolichestvo_stranic as 'Страниц',
                    k.tirag as 'Тираж',
                    k.cena_exemplyara 'Цена',
                    (k.tirag * k.cena_exemplyara) as 'Стоимость тиража',
                    k.izdanie as 'Издание',
                    STRING_AGG(a.FIO_avtora, ', ') as 'Авторы'
                FROM Knigi k
                JOIN Kategorii kat ON k.Id_kategorii = kat.Id_kategori
                LEFT JOIN Avtor_knigi ak ON k.ISBN = ak.ISBN
                LEFT JOIN Avtori a ON ak.Id_avtora = a.Id_avtora
                GROUP BY k.ISBN, k.nazvanie_knigi, kat.Name_kategorii, k.kolichestvo_stranic,
                         k.tirag, k.cena_exemplyara, k.izdanie
                ORDER BY k.nazvanie_knigi";
            SqlConnection con = new SqlConnection(ConnectString);
            SqlCommand cmd = new SqlCommand(queryString, con);
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            dt.Load(reader);
            reader.Close();
            con.Close();

            string FileName = "Отчет_книги_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";
            string FilePath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), FileName);

            using(StreamWriter sw=new StreamWriter(FilePath, false, System.Text.Encoding.UTF8))
            {
                for(int i = 0; i < dt.Columns.Count; i++)
                {
                    sw.Write(dt.Columns[i].ColumnName);
                    if(i< dt.Columns.Count - 1)
                    {
                        sw.Write(";");
                    }
                }
                sw.WriteLine();

                foreach(DataRow row in dt.Rows)
                {
                    for(int i = 0; i < dt.Columns.Count; i++)
                    {
                        sw.Write(row[i].ToString());
                        if(i<dt.Columns.Count - 1)
                        {
                            sw.Write(";");
                        }
                    }
                    sw.WriteLine();
                }
            }
            MessageBox.Show("Отчет сохранен: " + FilePath);
        }
    }
}
