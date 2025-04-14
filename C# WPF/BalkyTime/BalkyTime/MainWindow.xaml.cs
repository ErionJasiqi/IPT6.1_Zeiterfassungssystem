using System.Windows;

namespace BalkyTime
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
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
