using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace Windforms_Toko_Roti.Database
{
    public class NYAMBUNG
    {
        private static readonly string connString =
            "Host=localhost;Port=5432;Database=cloudBaker;Username=postgres;Password=bakso66";

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(connString);
        }
    }
}
