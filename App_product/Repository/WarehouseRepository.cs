using App_product.Data;
using App_product.Interface;
using App_product.Models;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Xml.Linq;

namespace App_product.Repository
{
    public class WarehouseRepository : IWarehouseProcedure
    {
        public void add_warehouse(string code, string name, string address)
        {
            using var conn = DataBase.getConn();
            conn.Open();

            using var cmd = new NpgsqlCommand("CALL add_warehouse(@code, @name, @address);", conn);
            cmd.Parameters.AddWithValue("@code", code);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@address", address);
            cmd.ExecuteNonQuery();
        }
        public void deactive_warehouse(int warehouse_id)
        {
            using var conn = DataBase.getConn();
            conn.Open();

            using var cmd = new NpgsqlCommand("CALL deactive_warehouse(@id);", conn);
            cmd.Parameters.AddWithValue("@id", warehouse_id);
            cmd.ExecuteNonQuery();
        }

        public Warehouses getWarehouseById(int id)
        {
            try
            {
                using var conn = DataBase.getConn();
                conn.Open();

                using var cmd = new NpgsqlCommand("SELECT * FROM data_warehouses_order_by_id(@id);", conn);
                cmd.Parameters.AddWithValue("@id", id);
                using var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Warehouses
                    {
                        code = reader.GetString(0),
                        name = reader.GetString(1),
                        address = reader.GetString(2)
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                return null;
            }
        }
}
}
