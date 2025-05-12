public string Datum => DatePickerDatum.SelectedDate?.ToString("dd.MM.yyyy") ?? "";
public string Startzeit => MaskedStartzeit.Text;
public string Endzeit => MaskedEndzeit.Text;
public string Eintrag => TextBoxEintrag.Text;

public bool Abgespeichert { get; private set; } = false;

private void Speichern_Click(object sender, RoutedEventArgs e)
{
    if (DatePickerDatum.SelectedDate == null ||
        !IstGueltigeZeit(Startzeit) ||
        !IstGueltigeZeit(Endzeit))
    {
        MessageBox.Show("Bitte gültiges Datum und Uhrzeit im Format HH:mm eingeben.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
        return;
    }

    Abgespeichert = true;
    this.Close();
}
