namespace App_product
{
    partial class AddCategory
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
            txt_id = new TextBox();
            btn_add_product = new Button();
            txt_name_c = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(107, 40);
            label1.Name = "label1";
            label1.Size = new Size(245, 32);
            label1.TabIndex = 18;
            label1.Text = "Добавить категорию";
            // 
            // txt_id
            // 
            txt_id.Location = new Point(97, 146);
            txt_id.Name = "txt_id";
            txt_id.PlaceholderText = "Айди";
            txt_id.Size = new Size(282, 39);
            txt_id.TabIndex = 12;
            // 
            // btn_add_product
            // 
            btn_add_product.Location = new Point(164, 445);
            btn_add_product.Name = "btn_add_product";
            btn_add_product.Size = new Size(150, 46);
            btn_add_product.TabIndex = 11;
            btn_add_product.Text = "Применить";
            btn_add_product.UseVisualStyleBackColor = true;
            btn_add_product.Click += btn_add_product_Click;
            // 
            // txt_name_c
            // 
            txt_name_c.Location = new Point(97, 101);
            txt_name_c.Name = "txt_name_c";
            txt_name_c.PlaceholderText = "Наименование";
            txt_name_c.Size = new Size(282, 39);
            txt_name_c.TabIndex = 10;
            // 
            // AddCategory
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 539);
            Controls.Add(label1);
            Controls.Add(txt_id);
            Controls.Add(btn_add_product);
            Controls.Add(txt_name_c);
            Name = "AddCategory";
            Text = "AddCategory";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txt_id;
        private Button btn_add_product;
        private TextBox txt_name_c;
    }
}