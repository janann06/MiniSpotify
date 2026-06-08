using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniSpotify
{
    public class DbHelper
    {
        public static MySqlConnection GetConnection()
        {
            string connStr = "server=localhost;user=root;password=123456;database=MiniSpotifyDB;";
            return new MySqlConnection(connStr);
        }
    }
}
