using System.Windows;
using System.Windows.Controls;
using BalkyTime;
using System.IO;
using Microsoft.Data.Sqlite;

namespace BalkyTime
{
  public partial class MainWindow : Window
  {
    public MainWindow()
    {
      InitializeComponent();

      DBExistance dbCheck = new DBExistance();
      if (!dbCheck.FileExists("BalkyTime.db"))
      {
        CreateDB();
      }
    }

    private void CreateDB()
    {
      
      MessageBox.Show("keine Datenbank vorhanden, wird erstellt");


      string dbPath = "BalkyTime.db";
      string connectionString = $"Data Source={dbPath}";

      using (var connection = new SqliteConnection(connectionString))
      {
        connection.Open();

        string createUsersTable = @"
            CREATE TABLE IF NOT EXISTS users (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                vorname TEXT NOT NULL,
                nachname TEXT NOT NULL,
                passwort TEXT NOT NULL
            );";

        using (var command = new SqliteCommand(createUsersTable, connection))
        {
          command.ExecuteNonQuery();
        }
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
  }
}
