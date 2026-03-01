using App_product.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace App_product.Interface
{
    public interface IWarehouseProcedure
    {
        public void add_warehouse(string code, string name, string address);
        public void deactive_warehouse(int warehouse_id);

        Warehouses getWarehouseById(int id);
    }
}
