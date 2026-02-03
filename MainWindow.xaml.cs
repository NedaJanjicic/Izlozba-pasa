using System.Text;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Globalization;
using Izlozba_pasa.Forme.NewFolder;
using Izlozba_pasa.Forme.NewFolder1;
using Izlozba_pasa.Forme.NewFolder2;
using Izlozba_pasa.Forme.NewFolder3;
using Izlozba_pasa.Forme.NewFolder4;
using Izlozba_pasa.Forme.NewFolder5;
using Izlozba_pasa.Forme.NewFolder7;
using Izlozba_pasa.Forme.NewFolder6;
using System.Windows.Xps.Serialization;
using System.Reflection;
using System.Windows.Controls.Primitives;

namespace Izlozba_pasa
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Konekcija kon = new Konekcija();
        SqlConnection konekcija = new SqlConnection();
        private string ucitanaTabela;
        private bool azuriraj;
        private DataRowView pomocniRed;
        
        #region Select Upiti
       private static string pasSelect = @"Select pasID as ID , imePsa as Ime ,polPsa as Pol , rasaPsa as Rasa,
        datumRodjenja as Datum, tblOcena.ocena as 'Ocena', tblRegistracija.brojRegistracije as 'Broj reg', tblNagrada.naziv as 'Nagrada', tblIzlozbaPasa.datumIzlozbe as 'Datum izlozbe' From tblPas JOIN tblOcena on tblPas.ocenaID = tblOcena.ocenaID
        JOIN tblRegistracija on tblPas.registracijaID = tblRegistracija.registracijaID
        JOIN tblNagrada on tblPas.nagradaID = tblNagrada.nagradaID
        JOIN tblIzlozbaPasa on tblPas.izlozbaID = tblIzlozbaPasa.izlozbaID";
        private static string ocenaSelect = @"Select ocenaID as ID , ocena as Ocena , komentar as Komentar, tblSudija.imeSudije as 'Ime sudije' From tblOcena
        JOIN tblSudija on tblOcena.sudijaID = tblSudija.sudijaID";
        private static string sudijaSelect = @"Select sudijaID as ID , imeSudije as Ime , prezimeSudije as Prezime , adresaSudije as Adresa,
         gradSudije as Grad , kontaktSudije as Kontakt , specijalizacijaSudije as Specijalizacija , jmbgSudije as JMBG From tblSudija";
        private static string nagradaSelect = @"Select nagradaID as ID , naziv as Naziv , opis as Opis , kategorija as Kategorija From tblNagrada";
        private static string registracijaSelect = @"Select registracijaID as ID , brojRegistracije as 'Broj Registracije' , identifikacionaOznaka as 'Identifikaciona Oznaka', tblIzloziteljPasa.imeIzlozitelja as 'Ime Izlozitelja'From tblRegistracija
        JOIN tblIzloziteljPasa  on tblRegistracija.izloziteljID = tblIzloziteljPasa.izloziteljID";
        private static string izloziteljSelect = @"Select izloziteljID as ID, imeIzlozitelja as Ime, prezimeIzlozitelja as Prezime, jmbgIzloziitelja as JMBG,adresaIzlozitelja as Adresa ,gradIzlozitelja as Grad ,kontaktIzlozitelja as Kontakt From tblIzloziteljPasa";
        private static  string organizatorSelect = @"Select organizatorID as ID , imeOrganizatora as Ime , prezimeOrganizatora as Prezime , adresaOrganizatora as Adresa, 
        gradOrganizatora as Grad , kontaktOrganizatora as Kontakt , jmbgOrganizatora as JMBG From tblOrganizatorIzlozbe";
        private static string izlozbaSelect = @"Select izlozbaID as ID, datumIzlozbe as Datume, adresaIzlozbe as Adresa, gradIzlozbe as Grad, vremeIzlozbe as Vreme From tblIzlozbaPasa";
        #endregion

        #region Select Upiti sa uslovima
        private static string selectUslovPas = @"Select * from tblPas Where pasID=";
        private static string selectUslovOcena = @"Select * from tblOcena Where ocenaID=";
        private static string selectUslovSudija = @"Select * from tblSudija Where sudijaID=";
        private static string selectUslovNagrada = @"Select * from tblNagrada Where nagradaID=";
        private static string selectUslovRegistracija = @"Select * from tblRegistracija Where registracijaID=";
        private static string selectUslovIzlozitelj = @"Select * from tblIzloziteljPasa Where izloziteljID=";
        private static string selectUslovIzlozba = @"Select * from tblIzlozbaPasa Where izlozbaID=";
        private static string selectUslovOrganizator = @"Select * from tblOrganizatorIzlozbe Where organizatorID=";
        #endregion

        #region Delete Upiti 
        private static string pasDelete = "@Delete from tblPas Where pasID=";
        private static string ocenaDelete = "@Delete from tblOcena Where ocenaID=";
        private static string sudijaDelete = "@Delete from tblSudija Where sudijaID=";
        private static string nagradaDelete = "@Delete from tblNagrada Where nagradaID=";
        private static string registracijaDelete = "@Delete from tblRegistracija Where registracijaID=";
        private static string izloziteljDelete = "@Delete from tblIzloziteljPasa Where izloziteljID=";
        private static string izlozbaDelete = "@Delete from tblIzlozbaPasa Where izlozbaID=";
        private static string organizatorDelete = "@Delete from tblOrganzatorIzlozbe Where organizatorID=";
        

        #endregion
        public MainWindow()
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            UcitajPodatke(pasSelect);
        }
        private void UcitajPodatke(string selectUpit)
        {
            try
            {
                konekcija.Open();
                SqlDataAdapter dataAdapter = new SqlDataAdapter(selectUpit, konekcija);
                DataTable dataTable = new DataTable();
                dataAdapter.Fill(dataTable);

                if (dataGridCentralni != null)
                {
                    dataGridCentralni.ItemsSource = dataTable.DefaultView;
                }

                ucitanaTabela = selectUpit;
                dataAdapter.Dispose();
                dataTable.Dispose();

            }
            catch (SqlException)
            {
                MessageBox.Show("Greska prilikom ucitavanja tabele!", "Greska!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                if (konekcija != null)
                {
                    konekcija.Close();
                }
            }
        }
        private void BtnPas_Click(object sender , RoutedEventArgs e)
        {
            UcitajPodatke(pasSelect);
        }
        private void BtnOcena_Click(object sender, RoutedEventArgs e)
        {
            UcitajPodatke(ocenaSelect);
        }
        private void BtnSudija_Click(object sender, RoutedEventArgs e)
        {
            UcitajPodatke(sudijaSelect);
        }
        private void BtnNagrada_Click(object sender, RoutedEventArgs e)
        {
            UcitajPodatke(nagradaSelect);
        }
        private void BtnRegistracija_Click(object sender, RoutedEventArgs e)
        {
            UcitajPodatke(registracijaSelect);
        }
        private void BtnIzlozitelj_Click(object sender, RoutedEventArgs e)
        {
            UcitajPodatke(izloziteljSelect);
        }
        private void BtnIzlozba_Click(object sender, RoutedEventArgs e)
        {
            UcitajPodatke(izlozbaSelect);
        }
        private void BtnOrganizator_Click(object sender, RoutedEventArgs e)
        {
            UcitajPodatke(organizatorSelect);
        }
        private void BtnDodaj_Click(object sender, RoutedEventArgs e)
        {
            Window prozor;
            if(ucitanaTabela.Equals(pasSelect))
            {
                prozor = new DodajPsa();
                prozor.ShowDialog();
                UcitajPodatke( pasSelect);
            }
            else if (ucitanaTabela.Equals(ocenaSelect))
            {
                prozor = new Ocena();
                prozor.ShowDialog();
                UcitajPodatke( ocenaSelect);
            }
            else if (ucitanaTabela.Equals(sudijaSelect))
            {
                prozor = new Sudija();
                prozor.ShowDialog();
                UcitajPodatke(sudijaSelect);
            }
            else if (ucitanaTabela.Equals(nagradaSelect))
            {
                prozor = new Nagrada();
                prozor.ShowDialog();
                UcitajPodatke(nagradaSelect);
            }
            else if (ucitanaTabela.Equals(registracijaSelect))
            {
                prozor = new Registracija();
                prozor.ShowDialog();
                UcitajPodatke(registracijaSelect);
            }
            else if (ucitanaTabela.Equals(izloziteljSelect))
            {
                prozor = new Izlozitelj();
                prozor.ShowDialog();
                UcitajPodatke(izloziteljSelect);
            }
            else if (ucitanaTabela.Equals(izlozbaSelect))
            {
                prozor = new Izlozba();
                prozor.ShowDialog();
                UcitajPodatke(izlozbaSelect);
            }
            else if (ucitanaTabela.Equals(organizatorSelect))
            {
                prozor = new Organizator();
                prozor.ShowDialog();
                UcitajPodatke(organizatorSelect);
            }
        }
        private void BtnObrisi_Click(object sender, RoutedEventArgs e)
        {
            if(ucitanaTabela.Equals(pasSelect))
            {
                ObrisiZapis(pasDelete);
                UcitajPodatke(pasSelect);
            }
            else if (ucitanaTabela.Equals(ocenaSelect))
            {
                ObrisiZapis(ocenaDelete);
                UcitajPodatke(ocenaSelect);
            }
            else if (ucitanaTabela.Equals(sudijaSelect))
            {
                ObrisiZapis( sudijaDelete);
                UcitajPodatke(sudijaSelect);
            }
            else if (ucitanaTabela.Equals(nagradaSelect))
            {
                ObrisiZapis( nagradaDelete);
                UcitajPodatke(nagradaSelect);
            }
            else  if (ucitanaTabela.Equals(registracijaSelect))
            {
                ObrisiZapis( registracijaDelete);
                UcitajPodatke(registracijaSelect);
            }
            else if (ucitanaTabela.Equals(izloziteljSelect))
            {
                ObrisiZapis( izloziteljDelete);
                UcitajPodatke(izloziteljSelect);
            }
            else if (ucitanaTabela.Equals(izlozbaSelect))
            {
                ObrisiZapis( izlozbaDelete);
                UcitajPodatke(izlozbaSelect);
            }
            else if (ucitanaTabela.Equals(organizatorSelect))
            {
                ObrisiZapis(organizatorDelete);
                UcitajPodatke(organizatorSelect);
            }
        }

        void ObrisiZapis(string deleteUpit)
        {
            try
            {
                konekcija.Open();
               DataRowView red = (DataRowView)dataGridCentralni.SelectedItems[0]; 
                MessageBoxResult rezlutat = MessageBox.Show("Da li ste sigurni?",
                    "Upozorenje", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if(rezlutat == MessageBoxResult.Yes)
                {
                    SqlCommand komanda = new SqlCommand
                    {
                        Connection = konekcija
                    };
                    komanda.Parameters.Add("@id", SqlDbType.Int).Value = red["ID"];
                    komanda.CommandText = deleteUpit + "@id";
                    komanda.ExecuteNonQuery();
                    komanda.Dispose();
                        
                }
            }
            catch (ArgumentOutOfRangeException)
            {
                MessageBox.Show("Niste selektovali red", "Obaveštenje",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (SqlException)
            {
                MessageBox.Show("Postoje povezani podaci u drugim tabelama", "Obaveštenje",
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
        void PopuniFormu(object selectUslov)
        {
            try
            {
                konekcija.Open();
                azuriraj = true;
                DataRowView red = (DataRowView)dataGridCentralni.SelectedItems[0];
                pomocniRed = red;
                SqlCommand komanda = new SqlCommand
                { Connection = konekcija };
                komanda.Parameters.Add("@id", SqlDbType.Int).Value = red["ID"];
                komanda.CommandText = selectUslov + "@id";
                SqlDataReader citac = komanda.ExecuteReader();
                komanda.Dispose();
                while(citac.Read())
                {
                    if (ucitanaTabela.Equals(pasSelect, StringComparison.Ordinal))
                    {
                        DodajPsa prozorPas = new DodajPsa(azuriraj, pomocniRed);
                        prozorPas.txtIme.Text = citac["imePsa"].ToString();
                        prozorPas.txtPol.Text = citac["polPsa"].ToString();
                        prozorPas.txtRasa.Text = citac["rasaPsa"].ToString();
                        prozorPas.datePicker.SelectedDate = DateTime.Parse(citac["datumRodjenja"].ToString());
                        prozorPas.ShowDialog();
                    }
                    else if (ucitanaTabela.Equals(ocenaSelect, StringComparison.Ordinal))
                    {
                        Ocena prozorOcena = new Ocena(azuriraj, pomocniRed);
                        prozorOcena.txtOcena.Text = citac["ocena"].ToString();
                        prozorOcena.txtKomentar.Text = citac["komentar"].ToString();
                        prozorOcena.ShowDialog();
                    }
                    else if (ucitanaTabela.Equals(sudijaSelect , StringComparison.Ordinal))
                    {
                        Sudija prozorSudija = new Sudija(azuriraj, pomocniRed);
                        prozorSudija.txtIme.Text = citac["imeSudije"].ToString();
                        prozorSudija.txtPrezime.Text = citac["prezimeSudije"].ToString();
                        prozorSudija.txtAdresa.Text = citac["adresaSudije"].ToString();
                        prozorSudija.txtGrad.Text = citac["gradSudije"].ToString();
                        prozorSudija.txtKontakt.Text = citac["kontaktSudije"].ToString();
                        prozorSudija.txtSpecijalizacija.Text = citac["specijalizacijaSudije"].ToString();
                        prozorSudija.txtJmbg.Text = citac["jmbgSudije"].ToString();
                        prozorSudija.ShowDialog();
                    }
                    else if (ucitanaTabela.Equals(nagradaSelect , StringComparison.Ordinal))
                    {
                        Nagrada prozorNagrada = new Nagrada(azuriraj, pomocniRed);
                        prozorNagrada.txtNagrada.Text = citac["nagrada"].ToString();
                        prozorNagrada.txtOpis.Text = citac["opis"].ToString();
                        prozorNagrada.txtKategorija.Text = citac["kategorija"].ToString();
                        prozorNagrada.ShowDialog();
                    }
                    else if (ucitanaTabela.Equals(registracijaSelect , StringComparison.Ordinal))
                    {
                        Registracija prozorRegistracija = new Registracija(azuriraj, pomocniRed);
                        prozorRegistracija.txtBrojreg.Text = citac["brojRegistracije"].ToString();
                        prozorRegistracija.txtOznaka.Text = citac["identifikacionaOznaka"].ToString();
                        prozorRegistracija.ShowDialog();
                    }
                    else if (ucitanaTabela.Equals(izloziteljSelect , StringComparison.Ordinal))
                    {
                        Izlozitelj prozorIzlozitelj = new Izlozitelj(azuriraj, pomocniRed);
                        prozorIzlozitelj.txtIme.Text = citac["imeIzlozitelja"].ToString();
                        prozorIzlozitelj.txtPrezime.Text = citac["prezimeIzlozitelja"].ToString();
                        prozorIzlozitelj.txtAdresa.Text = citac["adresaIzlozitelja"].ToString();
                        prozorIzlozitelj.txtGrad.Text = citac["gradIzlozitelja"].ToString();
                        prozorIzlozitelj.txtKontakt.Text = citac["kontaktIzlozitelja"].ToString();
                        prozorIzlozitelj.txtJmbg.Text = citac["jmbgIzlozitelja"].ToString();
                        prozorIzlozitelj.ShowDialog();
                    }
                    else if(ucitanaTabela.Equals(izlozbaSelect ,StringComparison.Ordinal))
                    {
                        Izlozba prozorIzlozba = new Izlozba(azuriraj, pomocniRed);
                        prozorIzlozba.txtAdresa.Text = citac["adresaIzlozbe"].ToString();
                        prozorIzlozba.datePicker.SelectedDate = DateTime.Parse(citac["datumRodjenja"].ToString());
                        prozorIzlozba.txtGrad.Text = citac["gradIzlozbe"].ToString();
                        prozorIzlozba.txtVreme.Text = citac["vremeIzlozbe"].ToString();
                        prozorIzlozba.ShowDialog();
                    }
                    else if (ucitanaTabela.Equals(organizatorSelect , StringComparison.Ordinal))
                    {
                        Organizator prozorOrganizator = new Organizator(azuriraj, pomocniRed);
                        prozorOrganizator.txtIme.Text = citac["imeOrganizatora"].ToString();
                        prozorOrganizator.txtPrezime.Text = citac["prezimeOrganizatora"].ToString();
                        prozorOrganizator.txtAdresa.Text = citac["adresaOrganizatora"].ToString();
                        prozorOrganizator.txtGrad.Text = citac["gradOrganizatora"].ToString();
                        prozorOrganizator.txtKontakt.Text = citac["kontaktOrganizatora"].ToString();
                        prozorOrganizator.txtJmbg.Text = citac["jmbgOrganizatora"].ToString();
                        prozorOrganizator.ShowDialog();
                    }
                }
                
            }
            catch(ArgumentOutOfRangeException)
            {
                MessageBox.Show("Niste selektovali red!", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                if(konekcija!=null)
                {
                    konekcija.Close();
                }
                azuriraj = false;
            }
        }

        private void BtnIzmeni_Click(object sender , RoutedEventArgs e)  
        {
            if(ucitanaTabela.Equals(pasSelect))
            {
                PopuniFormu( selectUslovPas);
                UcitajPodatke(pasSelect);

            }
            else if (ucitanaTabela.Equals(ocenaSelect))
            {
                PopuniFormu( selectUslovOcena);
                UcitajPodatke(ocenaSelect);
            }
            else if (ucitanaTabela.Equals(sudijaSelect))
            {
                PopuniFormu(selectUslovSudija);
                UcitajPodatke(sudijaSelect);
            }
            else if(ucitanaTabela.Equals(nagradaSelect))
            {
                PopuniFormu( selectUslovNagrada);
                UcitajPodatke(nagradaSelect);
            }
            else if (ucitanaTabela.Equals(registracijaSelect))
            {
                PopuniFormu( selectUslovRegistracija);
                UcitajPodatke(registracijaSelect);
            }
            else if(ucitanaTabela.Equals(izloziteljSelect))
            {
                PopuniFormu( selectUslovIzlozitelj);
                UcitajPodatke(izloziteljSelect);
            }
            else if (ucitanaTabela.Equals(izlozbaSelect))
            {
                PopuniFormu( selectUslovIzlozba);
                UcitajPodatke(izlozbaSelect);
            }
            else if(ucitanaTabela.Equals(organizatorSelect))
            {
                PopuniFormu( selectUslovOrganizator);
                UcitajPodatke(organizatorSelect);
            }
        }
    }
}