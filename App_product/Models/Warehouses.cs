using System;
using System.Collections.Generic;
using System.Text;

namespace App_product.Models
{
    public class Warehouses
    {
        public int id { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        public bool is_active { get; set; }
    }
}
