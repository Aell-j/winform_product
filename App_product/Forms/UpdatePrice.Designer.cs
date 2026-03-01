namespace App_product
{
    partial class UpdatePrice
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
            txt_id = new TextBox();
            txt_price = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(110, 46);
            label1.Name = "label1";
            label1.Size = new Size(243, 32);
            label1.TabIndex = 39;
            label1.Text = "Изменить стоимость";
            // 
            // btn_add_product
            // 
            btn_add_product.Location = new Point(165, 446);
            btn_add_product.Name = "btn_add_product";
            btn_add_product.Size = new Size(150, 46);
            btn_add_product.TabIndex = 38;
            btn_add_product.Text = "Применить";
            btn_add_product.UseVisualStyleBackColor = true;
            btn_add_product.Click += btn_add_product_Click;
            // 
            // txt_id
            // 
            txt_id.Location = new Point(101, 99);
            txt_id.Name = "txt_id";
            txt_id.PlaceholderText = "Айди ";
            txt_id.Size = new Size(282, 39);
            txt_id.TabIndex = 37;
            // 
            // txt_price
            // 
            txt_price.Location = new Point(101, 144);
            txt_price.Name = "txt_price";
            txt_price.PlaceholderText = "Новая стоимость";
            txt_price.Size = new Size(282, 39);
            txt_price.TabIndex = 40;
            // 
            // UpdatePrice
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 539);
            Controls.Add(txt_price);
            Controls.Add(label1);
            Controls.Add(btn_add_product);
            Controls.Add(txt_id);
            Name = "UpdatePrice";
            Text = "UpdatePrice";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btn_add_product;
        private TextBox txt_id;
        private TextBox txt_price;
    }
}