using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;


namespace BalkyTime
{
  public class Eintrag
  {
    string createEintrag = @"
            create table if not exists Eintrag (
                EintragId integer primary key autoincrement,
                Datum text not null,
                StartZeit text not null,
                EndZeit text not null,
                Inhalt text not null
            );";
  }
}
