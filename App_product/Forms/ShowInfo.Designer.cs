namespace App_product
{
    partial class ShowInfo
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
            dgv_info = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgv_info).BeginInit();
            SuspendLayout();
            // 
            // dgv_info
            // 
            dgv_info.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_info.Location = new Point(0, -1);
            dgv_info.Name = "dgv_info";
            dgv_info.RowHeadersWidth = 82;
            dgv_info.Size = new Size(1099, 456);
            dgv_info.TabIndex = 0;
            // 
            // ShowInfo
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1095, 450);
            Controls.Add(dgv_info);
            Name = "ShowInfo";
            Text = "ShowInfo";
            ((System.ComponentModel.ISupportInitialize)dgv_info).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgv_info;
    }
}