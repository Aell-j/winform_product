using App_product.Repository;

namespace App_product
{
    public partial class Form1 : Form
    {
        private CategoryRepository categoryRepository = new CategoryRepository();
        private ProductRepository productRepository = new ProductRepository();
        private AdminRepo adminRepository = new AdminRepo();
        private WarehouseRepository warehouseRepository = new WarehouseRepository();
        private WarehouseStockRepository warehouseStockRepository = new WarehouseStockRepository();
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_add_product_Click(object sender, EventArgs e)
        {
            var NextForm = new AddProduct(productRepository);
            NextForm.Show();
        }

        private void btn_add_category_Click(object sender, EventArgs e)
        {
            var NextForm = new AddCategory(categoryRepository);
            NextForm.Show();
        }

        private void btn_add_warehouse_Click(object sender, EventArgs e)
        {
            var NextForm = new AddWarehouse(warehouseRepository);
            NextForm.Show();
        }

        private void btn_add_stocks_Click(object sender, EventArgs e)
        {
            var NextForm = new AddStocks(warehouseStockRepository);
            NextForm.Show();
        }

        private void btn_deactivate_product_Click(object sender, EventArgs e)
        {
            var NextForm = new DeactivateProduct(productRepository);
            NextForm.Show();
        }

        private void btn_deactivate_warehouse_Click(object sender, EventArgs e)
        {
            var NextForm = new DeactivateWarehouse(warehouseRepository);
            NextForm.Show();
        }

        private void btn_price_Click(object sender, EventArgs e)
        {
            var NextForm = new UpdatePrice(productRepository);
            NextForm.Show();
        }

        private void btn_stock_in_Click(object sender, EventArgs e)
        {
            var NextForm = new StockIn(warehouseStockRepository);
            NextForm.Show();
        }

        private void btn_stock_out_Click(object sender, EventArgs e)
        {
            var NextForm = new StockOut(warehouseStockRepository);
            NextForm.Show();
        }

        private void btn_warehouse_id_Click(object sender, EventArgs e)
        {
            var NextForm = new WarehouseById(warehouseRepository);
            NextForm.Show();
        }

        private void btn_info_inventary_Click(object sender, EventArgs e)
        {
            var NextForm = new ShowInfo();
            NextForm.Show();
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            adminRepository.destroy_all_data();
        }
    }
}
