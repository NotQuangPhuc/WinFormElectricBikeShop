namespace DoAn1QuanLyCuaHangXeDapDien
{
    partial class frmThongKe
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
            this.dgvThongke = new System.Windows.Forms.DataGridView();
            this.dgvSelecttop = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongke)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSelecttop)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvThongke
            // 
            this.dgvThongke.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvThongke.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvThongke.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvThongke.Location = new System.Drawing.Point(0, 0);
            this.dgvThongke.Name = "dgvThongke";
            this.dgvThongke.RowHeadersWidth = 51;
            this.dgvThongke.RowTemplate.Height = 24;
            this.dgvThongke.Size = new System.Drawing.Size(1001, 281);
            this.dgvThongke.TabIndex = 0;
            // 
            // dgvSelecttop
            // 
            this.dgvSelecttop.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSelecttop.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSelecttop.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvSelecttop.Location = new System.Drawing.Point(0, 287);
            this.dgvSelecttop.Name = "dgvSelecttop";
            this.dgvSelecttop.RowHeadersWidth = 51;
            this.dgvSelecttop.RowTemplate.Height = 24;
            this.dgvSelecttop.Size = new System.Drawing.Size(1001, 289);
            this.dgvSelecttop.TabIndex = 1;
            // 
            // frmThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1001, 576);
            this.Controls.Add(this.dgvSelecttop);
            this.Controls.Add(this.dgvThongke);
            this.Name = "frmThongKe";
            this.Text = "Thống kê cửa hàng";
            this.Load += new System.EventHandler(this.frmThongKe_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongke)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSelecttop)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvThongke;
        private System.Windows.Forms.DataGridView dgvSelecttop;
    }
}