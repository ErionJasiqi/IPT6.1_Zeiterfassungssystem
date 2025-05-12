using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BalkyTime
{
  internal class Program
  {
    static void Main()
    {
      // Verbindung zur (neuen oder bestehenden) Datenbank
      var connection = new SqliteConnection("Data Source=BalkyTime.db");
      connection.Open();

      String SQLQuery = "SELECT * FROM MITARBEITER";

      Console.WriteLine(SQLQuery);
      Console.ReadLine();

      
    }
  }
}
