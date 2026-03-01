using App_product.Data;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace App_product.Repository
{
    public class AdminRepo
    {
        public void destroy_all_data()
        {
            using var conn = DataBase.getConn();
            conn.Open();

            using var cmd = new NpgsqlCommand("CALL destroy_all_data()", conn);
            cmd.ExecuteNonQuery();
        }
    }
}
