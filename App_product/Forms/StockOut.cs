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
    public partial class StockOut: Form
    {
        WarehouseStockRepository warehouseStockRepository = new WarehouseStockRepository();
        public StockOut(WarehouseStockRepository warehouseStockRepository)
        {
            InitializeComponent();
            this.warehouseStockRepository = warehouseStockRepository;
        }

        private void btn_stock_Click(object sender, EventArgs e)
        {
            int w_id = int.Parse(txt_id_w.Text);
            int p_id = int.Parse(txt_id_p.Text);
            int quan = int.Parse(txt_quan.Text);
            warehouseStockRepository.stockOut(p_id, w_id, quan);
            MessageBox.Show("Запись добавлена");
        }
    }
}
