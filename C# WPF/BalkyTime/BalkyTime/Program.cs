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

      var connection = new SqliteConnection("Data Source=BalkyTime.db");
      connection.Open();


      string SQLQuery = "SELECT * FROM MITARBEITER";
      Console.WriteLine("Running query: " + SQLQuery);


      var command = connection.CreateCommand();
      command.CommandText = SQLQuery;

      
      using (var reader = command.ExecuteReader())
      {
        while (reader.Read())
        {
       
          for (int i = 0; i < reader.FieldCount; i++)
          {
            Console.Write(reader.GetName(i) + ": " + reader.GetValue(i) + "\t");
          }
          Console.WriteLine();
        }
      }

      connection.Close();
      Console.WriteLine("Fertig.");
      Console.ReadLine();
    }

  }
  }

