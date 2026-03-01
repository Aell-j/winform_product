using System;
using System.Collections.Generic;
using System.Text;

namespace App_product.Models
{
    public class Categories
    {
        public int id { get; set; }
        public string name { get; set; }
        public int parent_id { get; set; }
    }
}
