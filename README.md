# Izložba pasa

Desktop aplikacija razvijena koristeći **C# i WPF (.NET)**, namenjena za upravljanje podacima o izložbi pasa.

##  O projektu

Ovaj program je deo školskog/akademskog projekta i predstavlja **grafičku desktop aplikaciju** sa sledećim karakteristikama:

- Windows Presentation Foundation (WPF) GUI
- Više formi za rad sa podacima
- Povezivanje i rad sa bazom podataka putem klase `Konekcija.cs`
- Struktura organizovana kroz .NET projekt (`.csproj`)

##  Struktura fajlova

/Forme/ # Folder sa formama aplikacije
bin/ # Kompajlirani build fajlovi
obj/ # Privremeni objekti
App.xaml # Aplikaciona konfiguracija
App.xaml.cs # Logika inicijalizacije aplikacije
MainWindow.xaml # Glavni prozor UI
MainWindow.xaml.cs # Logika glavnog prozora aplikacije
Konekcija.cs # Konekcija sa bazom/servisom
Izlozba_pasa.csproj # .NET projektna datoteka


##  Tehnologije

- **Microsoft .NET** 
- **WPF (Windows Presentation Foundation)**
- **C#**
- GUI sa XAML dizajnom

##  Kako pokrenuti

1. Otvori ovaj projekat u **Visual Studio** 
2. Uveri se da imaš instaliran odgovarajući **.NET SDK**
3. Postavi `Izlozba_pasa` kao **Startup projekat**
4. Pokreni aplikaciju sa **F5 (Debug)** ili **Ctrl+F5 (Run bez debug)**

> Napomena: Aplikacija koristi lokalnu bazu  koju treba podesiti u kodu (u `Konekcija.cs`).

##  Funkcionalnosti 

- Prikaz liste pasa, učesnika i podataka vezanih za izložbu
- Forma/e za dodavanje, izmene i brisanje podataka
- Spajanje na bazu podataka


##  Autor

**Neda Janjičić**

