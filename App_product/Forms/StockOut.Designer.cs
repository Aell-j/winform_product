namespace App_product
{
    partial class StockOut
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
            txt_quan = new TextBox();
            txt_id_p = new TextBox();
            label1 = new Label();
            btn_stock = new Button();
            txt_id_w = new TextBox();
            SuspendLayout();
            // 
            // txt_quan
            // 
            txt_quan.Location = new Point(101, 189);
            txt_quan.Name = "txt_quan";
            txt_quan.PlaceholderText = "Количество";
            txt_quan.Size = new Size(282, 39);
            txt_quan.TabIndex = 50;
            // 
            // txt_id_p
            // 
            txt_id_p.Location = new Point(101, 144);
            txt_id_p.Name = "txt_id_p";
            txt_id_p.PlaceholderText = "Айди товара";
            txt_id_p.Size = new Size(282, 39);
            txt_id_p.TabIndex = 49;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(145, 47);
            label1.Name = "label1";
            label1.Size = new Size(170, 32);
            label1.TabIndex = 48;
            label1.Text = "Расход товара";
            // 
            // btn_stock
            // 
            btn_stock.Location = new Point(165, 446);
            btn_stock.Name = "btn_stock";
            btn_stock.Size = new Size(150, 46);
            btn_stock.TabIndex = 47;
            btn_stock.Text = "Применить";
            btn_stock.UseVisualStyleBackColor = true;
            btn_stock.Click += btn_stock_Click;
            // 
            // txt_id_w
            // 
            txt_id_w.Location = new Point(101, 99);
            txt_id_w.Name = "txt_id_w";
            txt_id_w.PlaceholderText = "Айди склада";
            txt_id_w.Size = new Size(282, 39);
            txt_id_w.TabIndex = 46;
            // 
            // StockOut
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 539);
            Controls.Add(txt_quan);
            Controls.Add(txt_id_p);
            Controls.Add(label1);
            Controls.Add(btn_stock);
            Controls.Add(txt_id_w);
            Name = "StockOut";
            Text = "StockOut";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_quan;
        private TextBox txt_id_p;
        private Label label1;
        private Button btn_stock;
        private TextBox txt_id_w;
    }
}