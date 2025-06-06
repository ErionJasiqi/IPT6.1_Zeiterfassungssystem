using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using System.Data.SQLite;

namespace BalkyTime
{
  public class Mitarbeiter
  {
    private const string _createSql = @"
            create table if not exists Mitarbeiter (
                MitarbeiterId integer primary key autoincrement,
                Nachname text not null,
                Vorname text not null,
            );";

    public static void EnsureCreated(SqliteConnection conn)
    {
      using var cmd = conn.CreateCommand();
      cmd.CommandText = _createSql;
      cmd.ExecuteNonQuery();
    }
  }
}
