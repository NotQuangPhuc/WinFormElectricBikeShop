namespace DoAn1QuanLyCuaHangXeDapDien
{
    partial class frmDoanhThu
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpNgaybatdau = new System.Windows.Forms.DateTimePicker();
            this.dtpNgayketthuc = new System.Windows.Forms.DateTimePicker();
            this.dgvDoanhthu = new System.Windows.Forms.DataGridView();
            this.btnThongke = new System.Windows.Forms.Button();
            this.dgvTongthunhap = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhthu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTongthunhap)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(42, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ngày bắt đầu:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(538, 34);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(114, 19);
            this.label2.TabIndex = 1;
            this.label2.Text = "Ngày kết thúc:";
            // 
            // dtpNgaybatdau
            // 
            this.dtpNgaybatdau.CustomFormat = "yyyy/MM/dd";
            this.dtpNgaybatdau.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpNgaybatdau.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgaybatdau.Location = new System.Drawing.Point(160, 28);
            this.dtpNgaybatdau.Name = "dtpNgaybatdau";
            this.dtpNgaybatdau.Size = new System.Drawing.Size(200, 27);
            this.dtpNgaybatdau.TabIndex = 2;
            // 
            // dtpNgayketthuc
            // 
            this.dtpNgayketthuc.CustomFormat = "yyyy/MM/dd";
            this.dtpNgayketthuc.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpNgayketthuc.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayketthuc.Location = new System.Drawing.Point(669, 28);
            this.dtpNgayketthuc.Name = "dtpNgayketthuc";
            this.dtpNgayketthuc.Size = new System.Drawing.Size(200, 27);
            this.dtpNgayketthuc.TabIndex = 3;
            // 
            // dgvDoanhthu
            // 
            this.dgvDoanhthu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDoanhthu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDoanhthu.Location = new System.Drawing.Point(12, 151);
            this.dgvDoanhthu.Name = "dgvDoanhthu";
            this.dgvDoanhthu.RowHeadersWidth = 51;
            this.dgvDoanhthu.RowTemplate.Height = 24;
            this.dgvDoanhthu.Size = new System.Drawing.Size(977, 327);
            this.dgvDoanhthu.TabIndex = 4;
            // 
            // btnThongke
            // 
            this.btnThongke.Location = new System.Drawing.Point(400, 85);
            this.btnThongke.Name = "btnThongke";
            this.btnThongke.Size = new System.Drawing.Size(142, 48);
            this.btnThongke.TabIndex = 5;
            this.btnThongke.Text = "Thống kê";
            this.btnThongke.UseVisualStyleBackColor = true;
            this.btnThongke.Click += new System.EventHandler(this.btnThongke_Click_1);
            // 
            // dgvTongthunhap
            // 
            this.dgvTongthunhap.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTongthunhap.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTongthunhap.Location = new System.Drawing.Point(601, 484);
            this.dgvTongthunhap.Name = "dgvTongthunhap";
            this.dgvTongthunhap.RowHeadersWidth = 51;
            this.dgvTongthunhap.RowTemplate.Height = 24;
            this.dgvTongthunhap.Size = new System.Drawing.Size(388, 80);
            this.dgvTongthunhap.TabIndex = 6;
            this.dgvTongthunhap.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTongthunhap_CellContentClick);
            // 
            // frmDoanhThu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1001, 576);
            this.Controls.Add(this.dgvTongthunhap);
            this.Controls.Add(this.btnThongke);
            this.Controls.Add(this.dgvDoanhthu);
            this.Controls.Add(this.dtpNgayketthuc);
            this.Controls.Add(this.dtpNgaybatdau);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frmDoanhThu";
            this.Text = "Doanh thu cửa hàng";
            this.Load += new System.EventHandler(this.frmDoanhThu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhthu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTongthunhap)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpNgaybatdau;
        private System.Windows.Forms.DateTimePicker dtpNgayketthuc;
        private System.Windows.Forms.DataGridView dgvDoanhthu;
        private System.Windows.Forms.Button btnThongke;
        private System.Windows.Forms.DataGridView dgvTongthunhap;
    }
}