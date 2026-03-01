using System;
using System.Collections.Generic;
using System.Text;

namespace App_product.Models
{
    public class Products
    {
        public int id { get; set; }
        public string sku {  get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public int category_id { get; set; }
        public decimal unit_price { get; set; }
        public decimal weight { get; set; }
        public string dimensions { get; set; }
    }
}
