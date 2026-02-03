using Izlozba_pasa.Forme.NewFolder2;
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

namespace Izlozba_pasa.Forme.NewFolder4
{
    /// <summary>
    /// Interaction logic for Registracija.xaml
    /// </summary>
    public partial class Registracija : Window
    {
        SqlConnection konekcija = new SqlConnection();
        Konekcija kon = new Konekcija();
        private bool azuriraj;
        private DataRowView pomocniRed;
        public Registracija()
        {
            InitializeComponent();
            txtBrojreg.Focus();
            konekcija = kon.KreirajKonekciju();
            PopuniPadajucuListu();
        }
        public Registracija(bool azuriraj, DataRowView pomocniRed)
        {
            InitializeComponent();
            txtBrojreg.Focus();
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
                string izlozitelj = @"SELECT izloziteljID,imeIzlozitelja FROM tblIzloziteljPasa";
                SqlDataAdapter adapter = new SqlDataAdapter(izlozitelj, konekcija);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                cbIzlozitelj.ItemsSource = dataTable.DefaultView;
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

                cmd.Parameters.Add("@brojRegistracije", SqlDbType.Int).Value = txtBrojreg.Text;
                cmd.Parameters.Add("@identifikacionaOznaka", SqlDbType.NVarChar).Value = txtOznaka.Text;
                cmd.Parameters.Add("@izloziteljID", SqlDbType.Int).Value = cbIzlozitelj.SelectedValue;                
                if (this.azuriraj)
                {
                    DataRowView red = this.pomocniRed;
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = red["ID"];
                    cmd.CommandText = @"Update tblRegistracija set brojRegistracije=@brojRegistracije , identifikacionaOznaka=@identifikacionaOznaka , izloziteljID =@izloziteljID  Where registracijaID=@id";
                    this.pomocniRed = null;
                }
                else
                {
                    cmd.CommandText = @"insert into 
                    tblRegistracija(brojRegistracije,identifikacionaOznaka ,izloziteljID)
                    values(@brojRegistracije,@identifikacionaOznaka ,@izloziteljID);";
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
