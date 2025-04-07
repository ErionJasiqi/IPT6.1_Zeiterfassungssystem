using System.Windows;

namespace BalkyTime
{
    public partial class EintragDialog : Window
    {
        public string Datum => TextBoxDatum.Text;
        public string Startzeit => TextBoxStartzeit.Text;
        public string Endzeit => TextBoxEndzeit.Text;
        public string Eintrag => TextBoxEintrag.Text;

        public bool Abgespeichert { get; private set; } = false;

        public EintragDialog()
        {
            InitializeComponent();
        }

        private void Speichern_Click(object sender, RoutedEventArgs e)
        {
            Abgespeichert = true;
            this.Close();
        }
    }
}
