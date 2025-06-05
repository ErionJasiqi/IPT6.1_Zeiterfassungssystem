using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    class DBConnection
    {
        private static DBConnection instanz;
        public SqliteConnection MyConnection;
        private string ConnectionString = "Data Source=BalkyTime.db";
        private DBConnection()
        {
            MyConnection = new SqliteConnection(ConnectionString);
        }
        public static DBConnection getinstanz()
        {
            if (instanz == null)
            {
                instanz = new DBConnection();
            }
            return instanz;
        }
    }
}
