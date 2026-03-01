using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using App_product.Repository;

namespace App_product
{
    public partial class AddProduct : Form
    {
        ProductRepository productRepository = new ProductRepository();
        public AddProduct(ProductRepository productRepository)
        {
            InitializeComponent();
            this.productRepository = productRepository;
        }

        private void btn_add_product_Click(object sender, EventArgs e)
        {
            string sku = txt_sku.Text;
            string name = txt_name.Text;
            string desc = txt_desc.Text;
            int id = int.Parse(txt_id_c.Text);
            var price = decimal.Parse(txt_price.Text);
            var weight = decimal.Parse(txt_weight.Text);
            string dim = txt_dim.Text;

            productRepository.add_product(sku,name,desc,id,price,weight,dim);
            MessageBox.Show("Товар добавлен");
        }
    }
}
