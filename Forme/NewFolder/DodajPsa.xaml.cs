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

namespace Izlozba_pasa.Forme.NewFolder
{
    /// <summary>
    /// Interaction logic for DodajPsa.xaml
    /// </summary>
    public partial class DodajPsa : Window
    {
        SqlConnection konekcija = new SqlConnection();
        Konekcija kon = new Konekcija();
        private bool azuriraj;
        private DataRowView pomocniRed;
        public DodajPsa()
        {
            InitializeComponent();
            txtIme.Focus();
            konekcija = kon.KreirajKonekciju();
            PopuniPadajucuListu();
        }

        public DodajPsa(bool azuriraj, DataRowView pomocniRed)
        {
            InitializeComponent();
            txtIme.Focus();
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
                string izlozba = @"SELECT izlozbaID,datumIzlozbe FROM tblIzlozbaPasa";
                SqlDataAdapter adapter = new SqlDataAdapter(izlozba, konekcija);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                cbIzlozba.ItemsSource = dataTable.DefaultView;
                adapter.Dispose();
                dataTable.Dispose();

                string ocena = @"SELECT ocenaID,ocena FROM tblOcena";
                adapter = new SqlDataAdapter(ocena, konekcija);
                dataTable = new DataTable();
                adapter.Fill(dataTable);
                cbOcena.ItemsSource = dataTable.DefaultView;
                adapter.Dispose();
                dataTable.Dispose();

                string registracija = @"SELECT registracijaID, brojRegistracije FROM tblRegistracija";
                adapter = new SqlDataAdapter(registracija, konekcija);
                dataTable = new DataTable();
                adapter.Fill(dataTable);
                cbRegistracija.ItemsSource = dataTable.DefaultView;
                adapter.Dispose();
                dataTable.Dispose();

                string nagrada = @"SELECT nagradaID,naziv FROM tblNagrada";
                adapter = new SqlDataAdapter(nagrada, konekcija);
                dataTable = new DataTable();
                adapter.Fill(dataTable);
                cbNagrada.ItemsSource = dataTable.DefaultView;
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

                cmd.Parameters.Add("@imePsa", SqlDbType.NVarChar).Value = txtIme.Text;
                cmd.Parameters.Add("@polPsa", SqlDbType.NVarChar).Value = txtPol.Text;
                cmd.Parameters.Add("@rasaPsa", SqlDbType.NVarChar).Value = txtRasa.Text;
                cmd.Parameters.Add("@datumRodjenja", SqlDbType.Date).Value = datePicker.SelectedDate;
                cmd.Parameters.Add("@izlozbaID", SqlDbType.Int).Value = cbIzlozba.SelectedValue; 
                cmd.Parameters.Add("@ocenaID", SqlDbType.Int).Value = cbOcena.SelectedValue;
                cmd.Parameters.Add("@registracijaID", SqlDbType.Int).Value = cbRegistracija.SelectedValue;
                cmd.Parameters.Add("@nagradaID", SqlDbType.Int).Value = cbNagrada.SelectedValue;
                if (this.azuriraj)
                {
                    DataRowView red = this.pomocniRed;
                    cmd.Parameters.Add("@id", SqlDbType.NVarChar).Value = red["ID"];
                    cmd.CommandText = "@Update tblPas set imePsa=@imePsa , polPsa = @polPsa , rasaPsa=@rasaPsa,datumRodjenja = @datumRodjanja, izlozbaID=@izlozbaID,ocenaID=@ocenaID,registracijaID=@registracijaID,nagradaID=@nagradaID where pasID=@id"; 
                    this.pomocniRed = null;
                }
                else
                {
                    cmd.CommandText = @"insert into tblPas (imePsa , polPsa , rasaPsa , datumRodjenja,izlozbaID,ocenaID,registracijaID,nagradaID) 
                    values(@imePsa , @polPsa , @rasaPsa , @datumRodjanja,@izlozbaID,@ocenaID,@registracijaID,@nagradaID)";  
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
