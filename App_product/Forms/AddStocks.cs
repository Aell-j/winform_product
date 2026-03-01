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
    public partial class AddStocks : Form
    {
        WarehouseStockRepository warehouseStockRepository = new WarehouseStockRepository();
        public AddStocks(WarehouseStockRepository warehouseStockRepository)
        {
            InitializeComponent();
            this.warehouseStockRepository = warehouseStockRepository;
        }

        private void btn_add_product_Click(object sender, EventArgs e)
        {
            int w_id = int.Parse(txt_w_id.Text);
            int p_id = int.Parse(txt_p_id.Text);
            int qua = int.Parse(txt_quantity.Text);
            int reserve = int.Parse(txt_reserve.Text);
            warehouseStockRepository.add_warehouse_stock(w_id, p_id, qua, reserve);
            MessageBox.Show("Запись добавлена");
        }
    }
}
