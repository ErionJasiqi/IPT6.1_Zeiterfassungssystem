using System.Windows;
using Microsoft.Data.Sqlite;
using System.Data.SQLite;

namespace BalkyTime
{
  public partial class EintragDialog : Window
  {
    public string Datum => DatePickerDatum.SelectedDate?.ToString("dd.MM.yyyy") ?? "";
    public string Startzeit => MaskedStartzeit.Text;
    public string Endzeit => MaskedEndzeit.Text;
    public string Eintrag => TextBoxEintrag.Text;

    public bool Abgespeichert { get; private set; } = false;

    public EintragDialog()
    {
      InitializeComponent();
    }

    private void Speichern_Click(object sender, RoutedEventArgs e)
    {
      if (DatePickerDatum.SelectedDate == null ||
          !IstGueltigeZeit(Startzeit) ||
          !IstGueltigeZeit(Endzeit))
      {
        MessageBox.Show("Bitte gültiges Datum und Uhrzeit im Format HH:mm eingeben.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
        return;
      }

      // Convert to SQLite-friendly date format
      string datumSql = DatePickerDatum.SelectedDate?.ToString("yyyy-MM-dd") ?? "";

      // Insert into SQLite
      string connectionString = "Data Source=mydb.db;Version=3;";
      try
      {
        using (SQLiteConnection conn = new SQLiteConnection(connectionString))
        {
          conn.Open();

          string query = @"INSERT INTO Eintraege (Datum, Startzeit, Endzeit, Eintrag)
                                     VALUES (@Datum, @StartZeit, @EndZeit, @Inhalt)";

          using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
          {
            cmd.Parameters.AddWithValue("@Datum", datumSql);
            cmd.Parameters.AddWithValue("@Startzeit", Startzeit);
            cmd.Parameters.AddWithValue("@Endzeit", Endzeit);
            cmd.Parameters.AddWithValue("@Eintrag", Eintrag);

            cmd.ExecuteNonQuery();
          }
        }

        MessageBox.Show("Eintrag erfolgreich gespeichert.", "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);
        Abgespeichert = true;
        this.Close();
      }
      catch (Exception ex)
      {
        MessageBox.Show("Fehler beim Speichern in die Datenbank: " + ex.Message, "Datenbankfehler", MessageBoxButton.OK, MessageBoxImage.Error);
      }

    }

    private bool IstGueltigeZeit(string zeit)
    {
      return TimeSpan.TryParse(zeit, out _);
    }

    private void DatePickerDatum_Loaded(object sender, RoutedEventArgs e) 
    {
      DatePickerDatum.SelectedDate = DateTime.Today;
    }

  }
}
