using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Xceed.Wpf.Toolkit;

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

        public EintragDialog(Dashboard.Zeiteintrag bestehenderEintrag) : this()
        {
            if (DateTime.TryParse(bestehenderEintrag.Datum, out var parsedDatum))
                DatePickerDatum.SelectedDate = parsedDatum;

            MaskedStartzeit.Text = bestehenderEintrag.Startzeit;
            MaskedEndzeit.Text = bestehenderEintrag.Endzeit;
            TextBoxEintrag.Text = bestehenderEintrag.Eintrag;
        }

        private void Speichern_Click(object sender, RoutedEventArgs e)
        {
            if (DatePickerDatum.SelectedDate == null ||
                !IstGueltigeZeit(Startzeit) ||
                !IstGueltigeZeit(Endzeit))
            {
                System.Windows.MessageBox.Show("Bitte gültiges Datum und Uhrzeit im Format HH:mm eingeben.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Abgespeichert = true;
            this.Close();
        }

        private bool IstGueltigeZeit(string zeit)
        {
            return TimeSpan.TryParse(zeit, out var parsedZeit) &&
                   parsedZeit >= TimeSpan.Zero &&
                   parsedZeit < TimeSpan.FromDays(1);
        }

        private void DatePickerDatum_Loaded(object sender, RoutedEventArgs e)
        {
            if (DatePickerDatum.Template.FindName("PART_TextBox", DatePickerDatum) is DatePickerTextBox textBox)
            {
                textBox.IsReadOnly = true;
                textBox.Cursor = System.Windows.Input.Cursors.Arrow;
            }
        }
    }
}
