using App_product.Data;
using App_product.Interface;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace App_product.Repository
{
    public class ProductRepository : IProductProcedure
    {
        public void add_product(string sku, string name, string description, int category_id, decimal price, decimal weight, string dimensions)
        {
            using var conn = DataBase.getConn();
            conn.Open();

            using var cmd = new NpgsqlCommand("CALL add_product(@sku, @name, @desc, @catid, @price, @weight, @dim);", conn);
            cmd.Parameters.AddWithValue("@sku", sku);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@desc", description);
            cmd.Parameters.AddWithValue ("@catid", category_id);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.Parameters.AddWithValue("@weight", weight);
            cmd.Parameters.AddWithValue("@dim", dimensions);

            cmd.ExecuteNonQuery();
        }

        public void deactive_product(int product_id)
        {
            using var conn = DataBase.getConn();
            conn.Open();

            using var cmd = new NpgsqlCommand("CALL deactive_product(@id);", conn);
            cmd.Parameters.AddWithValue("@id", product_id);
            cmd.ExecuteNonQuery();
        }

        public void update_product_price(int product_id, decimal new_price)
        {
            using var conn = DataBase.getConn();
            conn.Open();
            using var cmd = new NpgsqlCommand("CALL update_product_unit_price(@id,@price);", conn);
            cmd.Parameters.AddWithValue("@id", product_id);
            cmd.Parameters.AddWithValue("@price", new_price);
            cmd.ExecuteNonQuery();
        }
    }
}
