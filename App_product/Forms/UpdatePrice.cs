using App_product.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace App_product
{
    public partial class UpdatePrice : Form
    {
        ProductRepository productRepository = new ProductRepository();
        public UpdatePrice(ProductRepository productRepository)
        {
            InitializeComponent();
            this.productRepository = productRepository;
        }

        private void btn_add_product_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txt_id.Text);
            var price = decimal.Parse(txt_price.Text);
            productRepository.update_product_price(id, price);
            MessageBox.Show("Стоимсоть изменена");
        }
    }
}
