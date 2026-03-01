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
    public partial class AddCategory : Form
    {
        CategoryRepository categoryRepository = new CategoryRepository();
        public AddCategory(CategoryRepository categoryRepository)
        {
            InitializeComponent();
            this.categoryRepository = categoryRepository;
        }

        private void btn_add_product_Click(object sender, EventArgs e)
        {
            string name = txt_name_c.Text;
            int id = int.Parse(txt_id.Text);
            categoryRepository.add_category(name, id);
            MessageBox.Show("Категория добавлена");
        }
    }
}
