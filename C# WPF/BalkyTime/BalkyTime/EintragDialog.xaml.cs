using System;
using System.Windows;
using Microsoft.Data.Sqlite;

namespace BalkyTime
{
    public partial class EintragDialog : Window
    {
        private readonly string mitarbeiter;

        public string Datum => DatePickerDatum.SelectedDate?.ToString("dd.MM.yyyy") ?? "";
        public string Startzeit => MaskedStartzeit.Text;
        public string Endzeit => MaskedEndzeit.Text;
        public string Eintrag => TextBoxEintrag.Text;

        public bool Abgespeichert { get; private set; } = false;

        public EintragDialog(string mitarbeiterName)
        {
            InitializeComponent();
            mitarbeiter = mitarbeiterName;
        }

        public EintragDialog(Zeiteintrag eintrag, string mitarbeiterName) : this(mitarbeiterName)
        {
            if (DateTime.TryParseExact(eintrag.Datum, "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out var parsedDate))
                DatePickerDatum.SelectedDate = parsedDate;

            MaskedStartzeit.Text = eintrag.Startzeit;
            MaskedEndzeit.Text = eintrag.Endzeit;
            TextBoxEintrag.Text = eintrag.Eintrag;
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

            string datumSql = DatePickerDatum.SelectedDate?.ToString("yyyy-MM-dd") ?? "";

            try
            {
                using (var conn = new SqliteConnection("Data Source=\"C:\\Users\\kayna\\OneDrive\\Belgeler\\IPT_6.1\\KORREKTE_GIT_REPO\\ipt6.1_projekt_zeiterfassungssystem\\C# WPF\\BalkyTime\\BalkyTime\\BalkyTime.db\""))
                {
                    conn.Open();

                    string query = @"INSERT INTO Eintrag (Datum, StartZeit, EndZeit, Inhalt)
                     VALUES (@Datum, @Startzeit, @Endzeit, @Inhalt)";

                    using (var cmd = new SqliteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Datum", datumSql);
                        cmd.Parameters.AddWithValue("@Startzeit", Startzeit);
                        cmd.Parameters.AddWithValue("@Endzeit", Endzeit);
                        cmd.Parameters.AddWithValue("@Inhalt", Eintrag);       // wichtig!
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Eintrag gespeichert.", "OK", MessageBoxButton.OK, MessageBoxImage.Information);
                Abgespeichert = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler beim Speichern: " + ex.Message, "DB-Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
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