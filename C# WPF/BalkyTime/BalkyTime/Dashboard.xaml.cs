using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace BalkyTime
{
    public partial class Dashboard : Window
    {
        private Benutzer AktiverBenutzer;

        public Dashboard(Benutzer benutzer)
        {
            InitializeComponent();
            AktiverBenutzer = benutzer;
            BenutzerTextBlock.Text = benutzer.ToString();
            DatenTabelle.ItemsSource = BeispielDatenLaden();
        }

        private List<Zeiteintrag> BeispielDatenLaden()
        {
            return new List<Zeiteintrag>
      {
        new Zeiteintrag
        {
          Datum = "01.04.2025",
          Startzeit = "09:00",
          Endzeit = "17:00",
          Eintrag = "Projektarbeit",
          Mitarbeiter = AktiverBenutzer.ToString()
        }
      };
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            MainWindow loginWindow = new MainWindow();
            loginWindow.Show();
            this.Close();
        }

        private void NeueEintrag_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new EintragDialog(AktiverBenutzer.ToString());
            dialog.Owner = this;
            dialog.ShowDialog();

            if (dialog.Abgespeichert)
            {
                var neuerEintrag = new Zeiteintrag
                {
                    Datum = dialog.Datum,
                    Startzeit = dialog.Startzeit,
                    Endzeit = dialog.Endzeit,
                    Eintrag = dialog.Eintrag,
                    Mitarbeiter = AktiverBenutzer.ToString()
                };

                var liste = (List<Zeiteintrag>)DatenTabelle.ItemsSource ?? new List<Zeiteintrag>();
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

            var dialog = new EintragDialog(eintrag, AktiverBenutzer.ToString());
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