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

namespace Izlozba_pasa.Forme.NewFolder7
{
    /// <summary>
    /// Interaction logic for Izlozba.xaml
    /// </summary>
    public partial class Izlozba : Window
    {
        SqlConnection konekcija = new SqlConnection();
        Konekcija kon = new Konekcija();
        private bool azuriraj;
        private DataRowView pomocniRed;
        public Izlozba()
        {
            InitializeComponent();
            txtAdresa.Focus();
            konekcija = kon.KreirajKonekciju();
        }
        public Izlozba(bool azuriraj, DataRowView pomocniRed)
        {
            InitializeComponent();
            txtAdresa.Focus();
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
                cmd.Parameters.Add("@datumIzlozbe", SqlDbType.Date).Value = datePicker.SelectedDate;
                cmd.Parameters.Add("@adresaIzlozbe", SqlDbType.NVarChar).Value = txtAdresa.Text;
                cmd.Parameters.Add("@gradIzlozbe", SqlDbType.NVarChar).Value = txtGrad.Text;
                cmd.Parameters.Add("@vremeIzlozbe", SqlDbType.Time).Value = txtVreme.Text;

                if (this.azuriraj)
                {
                    DataRowView red = this.pomocniRed;
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = red["ID"];
                    cmd.CommandText = @"Update tblIzlozbaPasa set datumeIzlozbe = @datumIzlozbe , adresaIzlozbe =@adresaIzlozbe , gradIzlozbe = @gradIzlozbe ,vremeIzlozbe = @vremeIzlozbe Where izlozbaID =@id";
                    this.pomocniRed = null;
                }
                else
                {
                    cmd.CommandText = @"insert into 
                    tblIzlozbaPasa(datumIzlozbe , adresaIzlozbe , gradIzlozbe , vremeIzlozbe)
                    values(@datumIzlozbe , @adresaIzlozbe , @gradIzlozbe ,@vremeIzlozbe);";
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
    

