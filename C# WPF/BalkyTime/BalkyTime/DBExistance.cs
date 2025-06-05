using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace BalkyTime
{
  internal class DBExistance
  {
    internal bool FileExists(string fileName)
    {
      fileName = "BalkyTime.db";

      var workingDirectory = Environment.CurrentDirectory;
      var file = $"{workingDirectory}\\{fileName}";
      return File.Exists(file);
    }
  }
}
