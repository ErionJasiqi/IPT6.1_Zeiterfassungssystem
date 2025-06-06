using System.Windows;
using System.Windows.Controls;
using BalkyTime;
using System.IO;
using Microsoft.Data.Sqlite;

namespace BalkyTime
{
  public partial class MainWindow : Window
  {


    internal bool FileExists(string fileName)
    {
      fileName = "BalkyTime.db";

      var workingDirectory = Environment.CurrentDirectory;
      var file = $"{workingDirectory}\\{fileName}";
      return File.Exists(file);
    }
    public MainWindow()
    {
      InitializeComponent();

      if (!FileExists("BalkyTime.db"))
      {
        CreateDB();
      }
    }

    internal void CreateDB()
    {
      
      MessageBox.Show("keine Datenbank vorhanden, wird erstellt");


      string dbPath = "BalkyTime.db";
      string connectionString = $"Data Source={dbPath}";

      using (var connection = new SqliteConnection(connectionString))
      {
        connection.Open();

        Eintrag.EnsureCreated(connection);
        Mitarbeiter.EnsureCreated(connection);
        Standort.EnsureCreated(connection);
      }

      MessageBox.Show("Datenbank wurde erfolgreich erstellt.");


    }

    private void ButtonWeiter_Click(object sender, RoutedEventArgs e)
    {
      string vorname = TextBoxVorname.Text.Trim();
      string nachname = TextBoxNachname.Text.Trim();
      string passwort = PasswortBox.Password;

      if (vorname == "admin" && nachname == "admin" && passwort == "admin")
      {
        Benutzer benutzer = new Benutzer
        {
          Vorname = vorname,
          Nachname = nachname
        };

        Dashboard dashboardFenster = new Dashboard(benutzer);
        dashboardFenster.Show();
        this.Close();
      }
      else
      {
        MessageBox.Show("Zugangsdaten sind falsch.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
      }
    }
    private void Logout_Click(object sender, RoutedEventArgs e) 
    {
            MainWindow loginWindow = new MainWindow();
            loginWindow.Show();
            this.Close();
        }

    public void NeueEintrag_Click(object sender, RoutedEventArgs e)
    {
            EintragDialog dialog = new EintragDialog();
            dialog.Owner = this;
            dialog.ShowDialog();

            if (dialog.Abgespeichert)
            {
                Zeiteintrag neuerEintrag = new Zeiteintrag
                {
                    Datum = dialog.Datum,
                    Startzeit = dialog.Startzeit,
                    Endzeit = dialog.Endzeit,
                    Eintrag = dialog.Eintrag,
                    Mitarbeiter = AktiverBenutzer.ToString()
                };

                var liste = (List<Zeiteintrag>)DatenTabelle.ItemsSource;
                liste.Add(neuerEintrag);

                DatenTabelle.ItemsSource = null;
                DatenTabelle.ItemsSource = liste;
            }
        }

    private void Bearbeiten_Click(object sender, RoutedEventArgs e)
    {
            var button = sender as FrameworkElement;
            var eintrag = button?.DataContext as Zeiteintrag;
            if (eintrag == null) return;

            var dialog = new EintragDialog(eintrag);
            dialog.Owner = this;
            dialog.ShowDialog();

            if (dialog.Abgespeichert)
            {
                eintrag.Datum = dialog.Datum;
                eintrag.Startzeit = dialog.Startzeit;
                eintrag.Endzeit = dialog.Endzeit;
                eintrag.Eintrag = dialog.Eintrag;

                DatenTabelle.ItemsSource = null;
                DatenTabelle.ItemsSource = (List<Zeiteintrag>)DatenTabelle.ItemsSource;
            }
        
    }

  }
}
