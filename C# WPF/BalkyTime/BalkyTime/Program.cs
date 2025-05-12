using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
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

      // Tabelle erstellen
      var createTableCmd = connection.CreateCommand();
      createTableCmd.CommandText =
      @"
            CREATE TABLE IF NOT EXISTS personen (
                id INTEGER PRIMARY KEY ,
                name TEXT NOT NULL
            );
        ";
      createTableCmd.ExecuteNonQuery();

      // Daten einfügen
      var insertCmd = connection.CreateCommand();
      insertCmd.CommandText = "INSERT INTO personen (name) VALUES ($name)";
      insertCmd.Parameters.AddWithValue("$name", "Max Mustermann");
      insertCmd.ExecuteNonQuery();

      // Daten auslesen
      var selectCmd = connection.CreateCommand();
      selectCmd.CommandText = "SELECT id, name FROM personen";

      using var reader = selectCmd.ExecuteReader();
      while (reader.Read())
      {
        Console.WriteLine($"ID: {reader.GetInt32(0)}, Name: {reader.GetString(1)}");
      }
    }
  }
}
