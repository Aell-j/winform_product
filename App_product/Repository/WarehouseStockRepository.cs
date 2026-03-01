using App_product.Data;
using App_product.Interface;
using App_product.Models;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace App_product.Repository
{
    public class WarehouseStockRepository : IWarehouseStoksProcedure
    {
        public void add_warehouse_stock(int warehouse_id, int product_id, int quantity, int reserved_quantity)
        {
            using var conn = DataBase.getConn();
            conn.Open();

            using var cmd = new NpgsqlCommand("CALL add_warehouse_stock(@id, @p_id, @quantity, @reserved);", conn);
            cmd.Parameters.AddWithValue("@id", warehouse_id);
            cmd.Parameters.AddWithValue("@p_id", product_id);
            cmd.Parameters.AddWithValue("@quantity", quantity);
            cmd.Parameters.AddWithValue("@reserved", reserved_quantity);
            cmd.ExecuteNonQuery();
        }
        public void stockIn(int warehouse_id, int product_id, int quantity)
        {
            using var conn = DataBase.getConn();
            conn.Open();

            using var cmd = new NpgsqlCommand("CALL stock_in(@w, @p, @q);", conn);
            cmd.Parameters.AddWithValue("@w", warehouse_id);
            cmd.Parameters.AddWithValue("@p", product_id);
            cmd.Parameters.AddWithValue("@q", quantity);
            cmd.ExecuteNonQuery();
        }
        public void stockOut(int warehouse_id, int product_id, int quantity)
        {
            using var conn = DataBase.getConn();
            conn.Open();

            using var cmd = new NpgsqlCommand("CALL stock_in(@w, @p, @q);", conn);
            cmd.Parameters.AddWithValue("@w", warehouse_id);
            cmd.Parameters.AddWithValue("@p", product_id);
            cmd.Parameters.AddWithValue("@q", quantity);
            cmd.ExecuteNonQuery();
        }
        public List<InventoryItem> getInventory()
        {
            var items = new List<InventoryItem>();

            using var conn = DataBase.getConn();
            conn.Open();

            using var cmd = new NpgsqlCommand("SELECT * FROM get_inventory_report();", conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                var item = new InventoryItem
                {
                    code = Convert.ToInt32(reader["p_code"]),
                    name = reader["p_name"].ToString(),
                    sku = reader["p_sku"].ToString(),
                    category = reader["c_name"].ToString(),
                    warehouse = reader["w_code"].ToString(),
                    quantity = Convert.ToInt32(reader["ws_quantity"]),
                    reserved = Convert.ToInt32(reader["ws_reserved_quantity"]),
                    available = Convert.ToInt32(reader["ws_access"]),
                    unit_price = Convert.ToDecimal(reader["p_unit_price"]),
                    total_price = Convert.ToDecimal(reader["pws_sum_price"])
                };

                items.Add(item);

                // Тут же можно и выводить, если хочешь
                Console.WriteLine($"{item.code} | {item.name} | {item.warehouse} | Доступно: {item.available}");
            }

            return items;
        }
    }
}
