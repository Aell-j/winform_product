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
    public partial class WarehouseById : Form
    {
        WarehouseRepository warehouseRepository  = new WarehouseRepository();
        public WarehouseById(WarehouseRepository warehouseRepository)
        {
            InitializeComponent();
            this.warehouseRepository = warehouseRepository;
        }

        private void btn_find_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txt_id_w.Text);
            var warehouse = warehouseRepository.getWarehouseById(id);
            if (warehouse !=  null)
            {
                ShowInfo ShowInfo = new ShowInfo(id, warehouseRepository);
                ShowInfo.Show();
            }
        }
    }
}
