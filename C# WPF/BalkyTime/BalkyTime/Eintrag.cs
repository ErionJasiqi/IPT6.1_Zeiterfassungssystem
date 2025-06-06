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
            create table if not exists Eintrag (
                EintragId integer primary key autoincrement,
                Datum text not null,
                StartZeit text not null,
                EndZeit text not null,
                Inhalt text not null
            );";

    public static void EnsureCreated(SqliteConnection conn)
    {
      using var cmd = conn.CreateCommand();
      cmd.CommandText = _createSql;
      cmd.ExecuteNonQuery();
    }
  }
}
