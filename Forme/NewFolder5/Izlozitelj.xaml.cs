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


namespace Izlozba_pasa.Forme.NewFolder5
{
    /// <summary>
    /// Interaction logic for Izlozitelj.xaml
    /// </summary>
    public partial class Izlozitelj : Window
    {
        SqlConnection konekcija = new SqlConnection();
        Konekcija kon = new Konekcija();

        private bool azuriraj ;
        private DataRowView pomocniRed ;


        public Izlozitelj()
        {
            InitializeComponent();
            txtIme.Focus();
            konekcija = kon.KreirajKonekciju();
            



    }
    public Izlozitelj(bool azuriraj , DataRowView pomocniRed) 
        {
            InitializeComponent();
            txtIme.Focus();
            this.azuriraj = azuriraj;
            this.pomocniRed = pomocniRed;
            konekcija = kon.KreirajKonekciju();
        }
        private void BtnSacuvaj_Click(object sender,RoutedEventArgs e)
        {
            try
            {
                konekcija.Open();
                SqlCommand cmd = new SqlCommand
                {
                    Connection = konekcija
                };
                cmd.Parameters.Add("@imeIzlozitelja", SqlDbType.NVarChar).Value = txtIme.Text;
                cmd.Parameters.Add("@prezimeIzlozitelja", SqlDbType.NVarChar).Value = txtPrezime.Text;
                cmd.Parameters.Add("@adresaIzlozitelja", SqlDbType.NVarChar).Value = txtAdresa.Text;
                cmd.Parameters.Add("@gradIzlozitelja", SqlDbType.NVarChar).Value = txtGrad.Text;
                cmd.Parameters.Add("@kontaktIzlozitelja", SqlDbType.NVarChar).Value = txtKontakt.Text;
                cmd.Parameters.Add("@jmbgIzlozitelja", SqlDbType.NVarChar).Value = txtJmbg.Text;
                if(this.azuriraj)
                {
                    DataRowView red = this.pomocniRed;
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = red["ID"];
                    cmd.CommandText = @"Update tblIzlozitelj set imeIzlozitelja =@imeIzlozitelja , prezimeIzlozitelja = @prezimeIzlozitelja,jmbgIzlozitelja=@jmbgIzlozitelja , adresaIzlozitelja=@adresaIzlozitelja,gradIzlozitelja = @gradIzlozitelja,kontaktIzlozitelja=@kontaktIzlozitelja Where izloziteljID =@id";
                    this.pomocniRed = null;
                } 
                else
                {
                    cmd.CommandText = @"insert into 
                    tblIzloziteljPasas(imeIzlozitelja , prezimeIzlozitelja , jmbgIzlozitelja , adresaIzlozitelja , gradIzlozitelja , kontaktIzlozitelja)
                    values(@imeIzlozitelja, @prezimeIzlozitelja , @jmbgIzlozitelja , @ adresaIzlozitelja , @gradIzlozitelja,@kontaktIzlozitelja);";
                }
                cmd.ExecuteNonQuery();cmd.Dispose();this.Close();
            }
            catch(SqlException)
            {
                MessageBox.Show("Unos podataka odredjene vrednosti nije validan !", "Greška",
                    MessageBoxButton.OK,MessageBoxImage.Error);

            }

            finally
            {
                if(konekcija!=null)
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
