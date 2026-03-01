using System;
using System.Collections.Generic;
using System.Text;
using Npgsql;

namespace App_product.Data
{
    public class DataBase
    {
        private static string connectionString = "Host=46.191.235.28;Port=5432;Username=aelina;Password=Cneltyn;Database=study_db";
        public static NpgsqlConnection getConn()
        {
            return new NpgsqlConnection(connectionString);
        }
    }
}
