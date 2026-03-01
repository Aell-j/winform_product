namespace App_product
{
    partial class AddWarehouse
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
            txt_name_w = new TextBox();
            btn_add_product = new Button();
            txt_code = new TextBox();
            txt_address = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(126, 41);
            label1.Name = "label1";
            label1.Size = new Size(188, 32);
            label1.TabIndex = 22;
            label1.Text = "Добавить склад";
            // 
            // txt_name_w
            // 
            txt_name_w.Location = new Point(91, 145);
            txt_name_w.Name = "txt_name_w";
            txt_name_w.PlaceholderText = "Наименование";
            txt_name_w.Size = new Size(282, 39);
            txt_name_w.TabIndex = 21;
            // 
            // btn_add_product
            // 
            btn_add_product.Location = new Point(155, 447);
            btn_add_product.Name = "btn_add_product";
            btn_add_product.Size = new Size(150, 46);
            btn_add_product.TabIndex = 20;
            btn_add_product.Text = "Применить";
            btn_add_product.UseVisualStyleBackColor = true;
            btn_add_product.Click += btn_add_product_Click;
            // 
            // txt_code
            // 
            txt_code.Location = new Point(91, 100);
            txt_code.Name = "txt_code";
            txt_code.PlaceholderText = "Код";
            txt_code.Size = new Size(282, 39);
            txt_code.TabIndex = 19;
            // 
            // txt_address
            // 
            txt_address.Location = new Point(91, 190);
            txt_address.Name = "txt_address";
            txt_address.PlaceholderText = "Адрес";
            txt_address.Size = new Size(282, 39);
            txt_address.TabIndex = 23;
            // 
            // AddWarehouse
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 539);
            Controls.Add(txt_address);
            Controls.Add(label1);
            Controls.Add(txt_name_w);
            Controls.Add(btn_add_product);
            Controls.Add(txt_code);
            Name = "AddWarehouse";
            Text = "AddWarehouse";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txt_name_w;
        private Button btn_add_product;
        private TextBox txt_code;
        private TextBox txt_address;
    }
}