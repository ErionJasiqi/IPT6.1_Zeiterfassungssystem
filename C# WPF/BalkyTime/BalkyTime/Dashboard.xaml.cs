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

    }

    private void NeueEintrag_Click(object sender, RoutedEventArgs e)
    {

    }

    private void Bearbeiten_Click(object sender, RoutedEventArgs e)
    {

    }

  }
}