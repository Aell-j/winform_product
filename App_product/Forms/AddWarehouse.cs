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
    public partial class AddWarehouse : Form
    {
        WarehouseRepository warehouseRepository = new WarehouseRepository();
        public AddWarehouse(WarehouseRepository warehouseRepository)
        {
            InitializeComponent();
            this.warehouseRepository = warehouseRepository;
        }

        private void btn_add_product_Click(object sender, EventArgs e)
        {
            string code = txt_code.Text;
            string name = txt_name_w.Text;
            string address = txt_address.Text;
            warehouseRepository.add_warehouse(code, name, address);
            MessageBox.Show("Склад добавлен");
        }
    }
}
