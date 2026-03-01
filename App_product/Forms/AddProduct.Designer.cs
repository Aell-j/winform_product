namespace App_product
{
    partial class AddProduct
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txt_sku = new TextBox();
            btn_add_product = new Button();
            txt_name = new TextBox();
            txt_desc = new TextBox();
            txt_id_c = new TextBox();
            txt_price = new TextBox();
            txt_weight = new TextBox();
            txt_dim = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // txt_sku
            // 
            txt_sku.Location = new Point(98, 108);
            txt_sku.Name = "txt_sku";
            txt_sku.PlaceholderText = "Артикул";
            txt_sku.Size = new Size(282, 39);
            txt_sku.TabIndex = 0;
            // 
            // btn_add_product
            // 
            btn_add_product.Location = new Point(162, 455);
            btn_add_product.Name = "btn_add_product";
            btn_add_product.Size = new Size(150, 46);
            btn_add_product.TabIndex = 2;
            btn_add_product.Text = "Применить";
            btn_add_product.UseVisualStyleBackColor = true;
            btn_add_product.Click += btn_add_product_Click;
            // 
            // txt_name
            // 
            txt_name.Location = new Point(98, 153);
            txt_name.Name = "txt_name";
            txt_name.PlaceholderText = "Наименование";
            txt_name.Size = new Size(282, 39);
            txt_name.TabIndex = 3;
            // 
            // txt_desc
            // 
            txt_desc.Location = new Point(98, 198);
            txt_desc.Name = "txt_desc";
            txt_desc.PlaceholderText = "Описание";
            txt_desc.Size = new Size(282, 39);
            txt_desc.TabIndex = 4;
            // 
            // txt_id_c
            // 
            txt_id_c.Location = new Point(98, 243);
            txt_id_c.Name = "txt_id_c";
            txt_id_c.PlaceholderText = "Айди категории";
            txt_id_c.Size = new Size(282, 39);
            txt_id_c.TabIndex = 5;
            // 
            // txt_price
            // 
            txt_price.Location = new Point(98, 288);
            txt_price.Name = "txt_price";
            txt_price.PlaceholderText = "Цена";
            txt_price.Size = new Size(282, 39);
            txt_price.TabIndex = 6;
            // 
            // txt_weight
            // 
            txt_weight.Location = new Point(98, 333);
            txt_weight.Name = "txt_weight";
            txt_weight.PlaceholderText = "Вес";
            txt_weight.Size = new Size(282, 39);
            txt_weight.TabIndex = 7;
            // 
            // txt_dim
            // 
            txt_dim.Location = new Point(98, 378);
            txt_dim.Name = "txt_dim";
            txt_dim.PlaceholderText = "Размер";
            txt_dim.Size = new Size(282, 39);
            txt_dim.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(134, 44);
            label1.Name = "label1";
            label1.Size = new Size(190, 32);
            label1.TabIndex = 9;
            label1.Text = "Добавить товар";
            // 
            // AddProduct
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 539);
            Controls.Add(label1);
            Controls.Add(txt_dim);
            Controls.Add(txt_weight);
            Controls.Add(txt_price);
            Controls.Add(txt_id_c);
            Controls.Add(txt_desc);
            Controls.Add(txt_name);
            Controls.Add(btn_add_product);
            Controls.Add(txt_sku);
            Name = "AddProduct";
            Text = "AddProduct";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_sku;
        private Button btn_add_product;
        private TextBox txt_name;
        private TextBox txt_desc;
        private TextBox txt_id_c;
        private TextBox txt_price;
        private TextBox txt_weight;
        private TextBox txt_dim;
        private Label label1;
    }
}