using System;
using System.Collections.Generic;
using System.Text;

namespace App_product.Interface
{
    public interface IProductProcedure
    {
        public void add_product(string sku, string name, string description, int category_id, decimal price, decimal weight,string dimensions);
        public void deactive_product(int product_id);
        public void update_product_price(int product_id, decimal new_price);

    }
}
