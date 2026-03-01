namespace App_product
{
    partial class AddStocks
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
            txt_quantity = new TextBox();
            label1 = new Label();
            txt_p_id = new TextBox();
            btn_add_product = new Button();
            txt_w_id = new TextBox();
            txt_reserve = new TextBox();
            SuspendLayout();
            // 
            // txt_quantity
            // 
            txt_quantity.Location = new Point(101, 192);
            txt_quantity.Name = "txt_quantity";
            txt_quantity.PlaceholderText = "Количество";
            txt_quantity.Size = new Size(282, 39);
            txt_quantity.TabIndex = 28;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(92, 47);
            label1.Name = "label1";
            label1.Size = new Size(291, 32);
            label1.TabIndex = 27;
            label1.Text = "Добавить товар на склад";
            // 
            // txt_p_id
            // 
            txt_p_id.Location = new Point(101, 147);
            txt_p_id.Name = "txt_p_id";
            txt_p_id.PlaceholderText = "Айди товара";
            txt_p_id.Size = new Size(282, 39);
            txt_p_id.TabIndex = 26;
            // 
            // btn_add_product
            // 
            btn_add_product.Location = new Point(165, 449);
            btn_add_product.Name = "btn_add_product";
            btn_add_product.Size = new Size(150, 46);
            btn_add_product.TabIndex = 25;
            btn_add_product.Text = "Применить";
            btn_add_product.UseVisualStyleBackColor = true;
            btn_add_product.Click += btn_add_product_Click;
            // 
            // txt_w_id
            // 
            txt_w_id.Location = new Point(101, 102);
            txt_w_id.Name = "txt_w_id";
            txt_w_id.PlaceholderText = "Айди склада";
            txt_w_id.Size = new Size(282, 39);
            txt_w_id.TabIndex = 24;
            // 
            // txt_reserve
            // 
            txt_reserve.Location = new Point(101, 237);
            txt_reserve.Name = "txt_reserve";
            txt_reserve.PlaceholderText = "Зарезервировано";
            txt_reserve.Size = new Size(282, 39);
            txt_reserve.TabIndex = 29;
            // 
            // AddStocks
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 539);
            Controls.Add(txt_reserve);
            Controls.Add(txt_quantity);
            Controls.Add(label1);
            Controls.Add(txt_p_id);
            Controls.Add(btn_add_product);
            Controls.Add(txt_w_id);
            Name = "AddStocks";
            Text = "AddStocks";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_quantity;
        private Label label1;
        private TextBox txt_p_id;
        private Button btn_add_product;
        private TextBox txt_w_id;
        private TextBox txt_reserve;
    }
}