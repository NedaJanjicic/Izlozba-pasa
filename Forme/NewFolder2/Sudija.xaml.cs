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

namespace Izlozba_pasa.Forme.NewFolder2
{
    /// <summary>
    /// Interaction logic for Sudija.xaml
    /// </summary>
    public partial class Sudija : Window
    {
        SqlConnection konekcija = new SqlConnection();
        Konekcija kon = new Konekcija();
        private bool azuriraj;
        private DataRowView pomocniRed;
        public Sudija()
        {

            InitializeComponent();
            txtIme.Focus();
            konekcija = kon.KreirajKonekciju();
        }
        public Sudija(bool azuriraj, DataRowView pomocniRed)
        {
            InitializeComponent();
            txtIme.Focus();
            this.azuriraj = azuriraj;
            this.pomocniRed = pomocniRed;
            konekcija = kon.KreirajKonekciju();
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
                cmd.Parameters.Add("@imeSudije", SqlDbType.NVarChar).Value = txtIme.Text;
                cmd.Parameters.Add("@prezimeSudije", SqlDbType.NVarChar).Value = txtPrezime.Text;
                cmd.Parameters.Add("@adresaSudije", SqlDbType.NVarChar).Value = txtAdresa.Text;
                cmd.Parameters.Add("@gradSudije", SqlDbType.NVarChar).Value = txtGrad.Text;
                cmd.Parameters.Add("@kontaktSudije", SqlDbType.NVarChar).Value = txtKontakt.Text;
                cmd.Parameters.Add("@specijalizacijaSudije", SqlDbType.NVarChar).Value = txtSpecijalizacija.Text;
                cmd.Parameters.Add("@jmbgSudije", SqlDbType.NVarChar).Value = txtJmbg.Text;
                if (this.azuriraj)
                {
                    DataRowView red = this.pomocniRed;
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = red["ID"];
                    cmd.CommandText = @"Update tblSudija set imeSudije =@imeSudije , prezimeSudije = @prezimeSudije,jmbgSudije=@jmbgSudije , adresaSudije=@adresaSudije,gradSudije = @gradSudije,kontaktSudije=@kontaktSudije ,specijalizacijaSudije=@specijalizacijaSudije Where sudijaID =@id";
                    this.pomocniRed = null;
                }
                else
                {
                    cmd.CommandText = @"insert into 
                    tblSudija(imeSudije , prezimeSudije , jmbgSudije , adresaSudije , gradSudije , kontaktSudije , specijalizacijaSudije)
                    values(@imeSudije , @prezimeSudije , @jmbgSudije , @adresaSudije , @gradSudije,@kontaktSudije,@specijalizacijaSudije);";
                }
                cmd.ExecuteNonQuery(); cmd.Dispose(); this.Close();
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
