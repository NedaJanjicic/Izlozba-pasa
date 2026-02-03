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

namespace Izlozba_pasa.Forme.NewFolder1
{
    /// <summary>
    /// Interaction logic for Ocena.xaml
    /// </summary>
    public partial class Ocena : Window
    {

        SqlConnection konekcija = new SqlConnection();
        Konekcija kon = new Konekcija();
        private bool azuriraj;
        private DataRowView pomocniRed;
        public Ocena()
        {
            InitializeComponent();
            txtOcena.Focus();
            konekcija = kon.KreirajKonekciju();
            PopuniPadajucuListu();
        }
        public Ocena(bool azuriraj, DataRowView pomocniRed)
        {
            InitializeComponent();
            txtOcena.Focus();
            this.azuriraj = azuriraj;
            this.pomocniRed = pomocniRed;
            konekcija = kon.KreirajKonekciju();
            PopuniPadajucuListu();
        }
        private void PopuniPadajucuListu()
        {
            try
            {
                konekcija.Open();
                string sudija = @"SELECT sudijaID,imeSudije FROM tblSudija";
                SqlDataAdapter adapter = new SqlDataAdapter(sudija, konekcija);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                cbSudija.ItemsSource = dataTable.DefaultView;
                adapter.Dispose();
                dataTable.Dispose();               
            }
            catch (SqlException)
            {
                MessageBox.Show("Neuspesno upisivanje vrednosti u ComboBox", "ERROR", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                if (konekcija != null)
                {
                    konekcija.Close();
                }
            }
        }

        private void BtnSacuvaj_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                konekcija.Open();
                SqlCommand cmd = new SqlCommand
                {
                    Connection = konekcija
                };

                cmd.Parameters.Add("@ocena", SqlDbType.Int).Value = int.Parse(txtOcena.Text);
                cmd.Parameters.Add("@komentar", SqlDbType.VarChar).Value = txtKomentar.Text;
                cmd.Parameters.Add("@sudijaID", SqlDbType.Int).Value = cbSudija.SelectedValue;
                if(this.azuriraj)
                {
                    DataRowView red = this.pomocniRed;
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = Convert.ToInt32(red["ID"]);
                    cmd.CommandText = "@Update tblOcena set ocena=@ocena , komentar=@komentar , sudijaID=@sudijaID where ocenaID=@id";
                    this.pomocniRed = null;
                }
                else
                {
                    cmd.CommandText = @"insert into tblOcena (ocena , komentar,sudijaID)
                    values(@ocena , @komentar, @sudijaID)";
                }
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                this.Close();
            }
            catch (SqlException)
            {
                MessageBox.Show("Unos podataka odredjene vrednosti nije validan !", "Greška",
                    MessageBoxButton.OK, MessageBoxImage.Error);

            }

            finally
            {
                if (konekcija != null)
                {
                    konekcija.Close();
                }
            }
        }
        private void BtnOtkazi_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

   
    }
}
