namespace App_product
{
    partial class WarehouseById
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
            btn_find = new Button();
            txt_id_w = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(111, 47);
            label1.Name = "label1";
            label1.Size = new Size(257, 32);
            label1.TabIndex = 53;
            label1.Text = "Поиск склада по айди";
            // 
            // btn_find
            // 
            btn_find.Location = new Point(165, 446);
            btn_find.Name = "btn_find";
            btn_find.Size = new Size(150, 46);
            btn_find.TabIndex = 52;
            btn_find.Text = "Применить";
            btn_find.UseVisualStyleBackColor = true;
            btn_find.Click += btn_find_Click;
            // 
            // txt_id_w
            // 
            txt_id_w.Location = new Point(101, 99);
            txt_id_w.Name = "txt_id_w";
            txt_id_w.PlaceholderText = "Айди склада";
            txt_id_w.Size = new Size(282, 39);
            txt_id_w.TabIndex = 51;
            // 
            // WarehouseById
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 539);
            Controls.Add(label1);
            Controls.Add(btn_find);
            Controls.Add(txt_id_w);
            Name = "WarehouseById";
            Text = "WarehouseById";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btn_find;
        private TextBox txt_id_w;
    }
}