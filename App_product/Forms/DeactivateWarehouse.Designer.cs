namespace App_product
{
    partial class DeactivateWarehouse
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
            label1 = new Label();
            btn_add_product = new Button();
            txt_id_warehouse = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(110, 46);
            label1.Name = "label1";
            label1.Size = new Size(262, 32);
            label1.TabIndex = 36;
            label1.Text = "Деактивировать склад";
            // 
            // btn_add_product
            // 
            btn_add_product.Location = new Point(165, 446);
            btn_add_product.Name = "btn_add_product";
            btn_add_product.Size = new Size(150, 46);
            btn_add_product.TabIndex = 35;
            btn_add_product.Text = "Применить";
            btn_add_product.UseVisualStyleBackColor = true;
            btn_add_product.Click += btn_add_product_Click;
            // 
            // txt_id_warehouse
            // 
            txt_id_warehouse.Location = new Point(101, 99);
            txt_id_warehouse.Name = "txt_id_warehouse";
            txt_id_warehouse.PlaceholderText = "Айди склада";
            txt_id_warehouse.Size = new Size(282, 39);
            txt_id_warehouse.TabIndex = 34;
            // 
            // DeactivateWarehouse
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 539);
            Controls.Add(label1);
            Controls.Add(btn_add_product);
            Controls.Add(txt_id_warehouse);
            Name = "DeactivateWarehouse";
            Text = "DeactivateWarehouse";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btn_add_product;
        private TextBox txt_id_warehouse;
    }
}