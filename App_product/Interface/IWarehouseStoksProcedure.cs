using App_product.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace App_product.Interface
{
    public interface IWarehouseStoksProcedure
    {
        public void add_warehouse_stock(int warehouse_id, int product_id, int quantity, int reserved_quantity);
        public void stockIn(int warehouse_id, int product_id, int quantity);
        public void stockOut(int warehouse_id, int product_id, int quantity);
        public List<InventoryItem> getInventory();

    }
}
