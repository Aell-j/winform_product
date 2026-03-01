using App_product.Data;
using App_product.Interface;
using System;
using System.Collections.Generic;
using System.Text;
using Npgsql;

namespace App_product.Repository
{
    public class CategoryRepository: ICategoryProcedure
    {
        public void add_category(string name, int parent_id)
        {
            using var conn = DataBase.getConn();
            conn.Open();

            using var cmd = new NpgsqlCommand("CALL add_category(@name, @p_id);", conn);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@p_id", parent_id);
            cmd.ExecuteNonQuery();
        }
    }
}
