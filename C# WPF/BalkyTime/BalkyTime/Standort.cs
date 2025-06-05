using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BalkyTime
{
  public class Standort
  {
    string createStandort = @"
            create table if not exists Standort (
                StandortId integer primary key autoincrement,
                Bez text not null,
                PLZ integer not null,
                Kanton text not null
            );";
  }
}
