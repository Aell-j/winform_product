namespace App_product
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btn_add_product = new Button();
            btn_add_category = new Button();
            btn_add_warehouse = new Button();
            btn_add_stocks = new Button();
            btn_deactivate_product = new Button();
            btn_deactivate_warehouse = new Button();
            btn_price = new Button();
            btn_stock_in = new Button();
            btn_stock_out = new Button();
            btn_warehouse_id = new Button();
            btn_delete = new Button();
            btn_info_inventary = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // btn_add_product
            // 
            btn_add_product.Location = new Point(22, 71);
            btn_add_product.Name = "btn_add_product";
            btn_add_product.Size = new Size(325, 50);
            btn_add_product.TabIndex = 0;
            btn_add_product.Text = "Добавить товар";
            btn_add_product.UseVisualStyleBackColor = true;
            btn_add_product.Click += btn_add_product_Click;
            // 
            // btn_add_category
            // 
            btn_add_category.Location = new Point(819, 71);
            btn_add_category.Name = "btn_add_category";
            btn_add_category.Size = new Size(325, 50);
            btn_add_category.TabIndex = 1;
            btn_add_category.Text = "Добавить категорию";
            btn_add_category.UseVisualStyleBackColor = true;
            btn_add_category.Click += btn_add_category_Click;
            // 
            // btn_add_warehouse
            // 
            btn_add_warehouse.Location = new Point(424, 71);
            btn_add_warehouse.Name = "btn_add_warehouse";
            btn_add_warehouse.Size = new Size(325, 50);
            btn_add_warehouse.TabIndex = 2;
            btn_add_warehouse.Text = "Добавить склад";
            btn_add_warehouse.UseVisualStyleBackColor = true;
            btn_add_warehouse.Click += btn_add_warehouse_Click;
            // 
            // btn_add_stocks
            // 
            btn_add_stocks.Location = new Point(424, 127);
            btn_add_stocks.Name = "btn_add_stocks";
            btn_add_stocks.Size = new Size(325, 50);
            btn_add_stocks.TabIndex = 3;
            btn_add_stocks.Text = "Добавить товар в склад";
            btn_add_stocks.UseVisualStyleBackColor = true;
            btn_add_stocks.Click += btn_add_stocks_Click;
            // 
            // btn_deactivate_product
            // 
            btn_deactivate_product.Location = new Point(22, 127);
            btn_deactivate_product.Name = "btn_deactivate_product";
            btn_deactivate_product.Size = new Size(325, 50);
            btn_deactivate_product.TabIndex = 4;
            btn_deactivate_product.Text = "Деактивировать товар";
            btn_deactivate_product.UseVisualStyleBackColor = true;
            btn_deactivate_product.Click += btn_deactivate_product_Click;
            // 
            // btn_deactivate_warehouse
            // 
            btn_deactivate_warehouse.Location = new Point(424, 183);
            btn_deactivate_warehouse.Name = "btn_deactivate_warehouse";
            btn_deactivate_warehouse.Size = new Size(325, 50);
            btn_deactivate_warehouse.TabIndex = 5;
            btn_deactivate_warehouse.Text = "Деактивировать склад";
            btn_deactivate_warehouse.UseVisualStyleBackColor = true;
            btn_deactivate_warehouse.Click += btn_deactivate_warehouse_Click;
            // 
            // btn_price
            // 
            btn_price.Location = new Point(22, 183);
            btn_price.Name = "btn_price";
            btn_price.Size = new Size(325, 50);
            btn_price.TabIndex = 6;
            btn_price.Text = "Изменить стоимость";
            btn_price.UseVisualStyleBackColor = true;
            btn_price.Click += btn_price_Click;
            // 
            // btn_stock_in
            // 
            btn_stock_in.Location = new Point(22, 239);
            btn_stock_in.Name = "btn_stock_in";
            btn_stock_in.Size = new Size(325, 50);
            btn_stock_in.TabIndex = 7;
            btn_stock_in.Text = "Приход товара";
            btn_stock_in.UseVisualStyleBackColor = true;
            btn_stock_in.Click += btn_stock_in_Click;
            // 
            // btn_stock_out
            // 
            btn_stock_out.Location = new Point(22, 295);
            btn_stock_out.Name = "btn_stock_out";
            btn_stock_out.Size = new Size(325, 50);
            btn_stock_out.TabIndex = 8;
            btn_stock_out.Text = "Расход товара";
            btn_stock_out.UseVisualStyleBackColor = true;
            btn_stock_out.Click += btn_stock_out_Click;
            // 
            // btn_warehouse_id
            // 
            btn_warehouse_id.Location = new Point(424, 239);
            btn_warehouse_id.Name = "btn_warehouse_id";
            btn_warehouse_id.Size = new Size(325, 50);
            btn_warehouse_id.TabIndex = 9;
            btn_warehouse_id.Text = "Найти склад по айди";
            btn_warehouse_id.UseVisualStyleBackColor = true;
            btn_warehouse_id.Click += btn_warehouse_id_Click;
            // 
            // btn_delete
            // 
            btn_delete.Location = new Point(12, 554);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(325, 50);
            btn_delete.TabIndex = 10;
            btn_delete.Text = "СНЕСТИ ВСЮ БАЗУ";
            btn_delete.UseVisualStyleBackColor = true;
            btn_delete.Click += btn_delete_Click;
            // 
            // btn_info_inventary
            // 
            btn_info_inventary.Location = new Point(839, 554);
            btn_info_inventary.Name = "btn_info_inventary";
            btn_info_inventary.Size = new Size(325, 50);
            btn_info_inventary.TabIndex = 11;
            btn_info_inventary.Text = "Отчет по инвентарю";
            btn_info_inventary.UseVisualStyleBackColor = true;
            btn_info_inventary.Click += btn_info_inventary_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(135, 25);
            label1.Name = "label1";
            label1.Size = new Size(80, 32);
            label1.TabIndex = 12;
            label1.Text = "Товар";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(536, 25);
            label2.Name = "label2";
            label2.Size = new Size(79, 32);
            label2.TabIndex = 13;
            label2.Text = "Склад";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(917, 25);
            label3.Name = "label3";
            label3.Size = new Size(126, 32);
            label3.TabIndex = 14;
            label3.Text = "Категория";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1176, 616);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btn_info_inventary);
            Controls.Add(btn_delete);
            Controls.Add(btn_warehouse_id);
            Controls.Add(btn_stock_out);
            Controls.Add(btn_stock_in);
            Controls.Add(btn_price);
            Controls.Add(btn_deactivate_warehouse);
            Controls.Add(btn_deactivate_product);
            Controls.Add(btn_add_stocks);
            Controls.Add(btn_add_warehouse);
            Controls.Add(btn_add_category);
            Controls.Add(btn_add_product);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_add_product;
        private Button btn_add_category;
        private Button btn_add_warehouse;
        private Button btn_add_stocks;
        private Button btn_deactivate_product;
        private Button btn_deactivate_warehouse;
        private Button btn_price;
        private Button btn_stock_in;
        private Button btn_stock_out;
        private Button btn_warehouse_id;
        private Button btn_delete;
        private Button btn_info_inventary;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
