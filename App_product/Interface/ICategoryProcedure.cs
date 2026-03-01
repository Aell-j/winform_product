using System;
using System.Collections.Generic;
using System.Text;

namespace App_product.Interface
{
    public interface ICategoryProcedure
    {
        public void add_category(string name, int parent_id);
    }
}
