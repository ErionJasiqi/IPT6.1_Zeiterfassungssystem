namespace BalkyTime
{
    public class Benutzer
    {
        public string Vorname { get; set; } = "";
        public string Nachname { get; set; } = "";

        public override string ToString()
        {
            return $"{Vorname} {Nachname}";
        }
    }
}
