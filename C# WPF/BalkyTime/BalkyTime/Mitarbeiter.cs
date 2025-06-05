using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BalkyTime
{
  public class Mitarbeiter
  {
    string createMitarbeiter= @"
            create table if not exists Mitarbeiter (
                MitarbeiterId integer primary key autoincrement,
                Nachname text not null,
                Vorname text not null,
            );";
  }
}
