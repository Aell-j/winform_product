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
    public partial class ShowInfo : Form
    {
        private WarehouseRepository warehouseRepository = new WarehouseRepository();
        private int warehouseId;
        private WarehouseStockRepository warehouseStockRepository = new WarehouseStockRepository();
        public ShowInfo(int id, WarehouseRepository warehouseRepository)
        {
            InitializeComponent();
            warehouseId = id;
            warehouseRepository = warehouseRepository;
            LoadData();
        }
        public ShowInfo()
        {
            InitializeComponent();
            LoadDataAll();
        }

        private void LoadData()
        {
            var warehouse = warehouseRepository.getWarehouseById(warehouseId);
            DataTable table = new DataTable();
            table.Columns.Add("Код", typeof(string));
            table.Columns.Add("Название", typeof(string));
            table.Columns.Add("Адрес", typeof(string));
            table.Columns.Add("Активен", typeof(string));

            table.Rows.Add(
                   warehouse.code,
                   warehouse.name,
                   warehouse.address,
                   warehouse.is_active ? "Да" : "Нет"
               );
            dgv_info.DataSource = table;
        }
        private void LoadDataAll()
        {
            var data = warehouseStockRepository.getInventory();
            DataTable table = new DataTable();
            table.Columns.Add("Код", typeof(int));
            table.Columns.Add("Наименование", typeof(string));
            table.Columns.Add("Артикул", typeof(string));
            table.Columns.Add("Категория", typeof(string));
            table.Columns.Add("Код склада", typeof(string));
            table.Columns.Add("Количество", typeof(int));
            table.Columns.Add("Зарезервировано", typeof(int));
            table.Columns.Add("Доступно", typeof(int));
            table.Columns.Add("Стоимость", typeof(decimal));
            table.Columns.Add("Сумма", typeof(decimal));

            foreach (var item in data) 
            {
                table.Rows.Add(
                    item.code,
                    item.name,
                    item.sku,
                    item.category,
                    item.warehouse,
                    item.quantity,
                    item.reserved,
                    item.available,
                    item.unit_price,
                    item.total_price
                );
            }

            dgv_info.DataSource = table;
        }


    }
}
