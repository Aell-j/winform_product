using System;
using System.Collections.Generic;
using System.Text;

namespace App_product.Models
{
    public class InventoryItem
    {
        public int code { get; set; }
        public string name { get; set; }
        public string sku { get; set; }
        public string category { get; set; }
        public string warehouse { get; set; }
        public int quantity { get; set; }   
        public int reserved { get; set; }    
        public int available { get; set; } 
        public decimal unit_price { get; set; }
        public decimal total_price { get; set; }
    }
}
