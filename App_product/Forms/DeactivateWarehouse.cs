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
    public partial class DeactivateWarehouse : Form
    {
        WarehouseRepository warehouseRepository = new WarehouseRepository();
        public DeactivateWarehouse(WarehouseRepository warehousePepository)
        {
            InitializeComponent();
            this.warehouseRepository = warehousePepository;
        }

        private void btn_add_product_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txt_id_warehouse.Text);
            MessageBox.Show("Склад удален");
        }
    }
}
