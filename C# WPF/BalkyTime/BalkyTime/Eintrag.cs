using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using System.Data.SQLite;


namespace BalkyTime
{
  public class Eintrag
  {
        private const string _createSql = @"
    CREATE TABLE IF NOT EXISTS Eintrag (
        EintragId INTEGER PRIMARY KEY AUTOINCREMENT,
        Datum TEXT NOT NULL,
        StartZeit TEXT NOT NULL,
        EndZeit TEXT NOT NULL,
        Inhalt TEXT NOT NULL,
        MitarbeiterId INTEGER NOT NULL,
        FOREIGN KEY(MitarbeiterId) REFERENCES Mitarbeiter(MitarbeiterId)
    );";


        public static void EnsureCreated(SqliteConnection conn)
    {
      using var cmd = conn.CreateCommand();
      cmd.CommandText = _createSql;
      cmd.ExecuteNonQuery();
    }
  }
}
