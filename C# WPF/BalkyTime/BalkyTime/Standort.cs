using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using System.Data.SQLite;

namespace BalkyTime
{
  public class Standort
  {
    private const string _createSql = @"
            create table if not exists Standort (
                StandortId integer primary key autoincrement,
                Bez text not null,
                PLZ integer not null,
                Kanton text not null
            );";
    public static void EnsureCreated(SqliteConnection conn)
    {
      using var cmd = conn.CreateCommand();
      cmd.CommandText = _createSql;
      cmd.ExecuteNonQuery();
    }
  }
}
