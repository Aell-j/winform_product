using System;
using System.Collections.Generic;
using System.Text;

namespace App_product.Models
{
    public class Warehouse_stocks
    {
        public int id { get; set; }
        public int warehouse_id {  get; set; }
        public int product_id { get; set; }

        public int quantity { get; set; }
        public int reserved_quantity { get; set; }
        public DateTime last_restocked { get; set; }
    }
}
