namespace Windforms_Toko_Roti.Views
{
    partial class StokOwner
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblPageSubtitle = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();

            this.pnlTambahCard = new System.Windows.Forms.Panel();
            this.lblJudulTambah = new System.Windows.Forms.Label();
            this.lblNamaBahan = new System.Windows.Forms.Label();
            this.txtNamaBahanBaru = new System.Windows.Forms.TextBox();
            this.lblSatuan = new System.Windows.Forms.Label();
            this.cmbSatuan = new System.Windows.Forms.ComboBox();
            this.lblStokAwal = new System.Windows.Forms.Label();
            this.numStokAwal = new System.Windows.Forms.NumericUpDown();
            this.btnTambahBahan = new System.Windows.Forms.Button();

            this.pnlStokCard = new System.Windows.Forms.Panel();
            this.lblJudulStok = new System.Windows.Forms.Label();
            this.txtCariBahan = new System.Windows.Forms.TextBox();
            this.dgvStokBahan = new System.Windows.Forms.DataGridView();

            this.pnlTambahCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numStokAwal)).BeginInit();
            this.pnlStokCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStokBahan)).BeginInit();
            this.SuspendLayout();

            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(65, 55, 60);
            this.lblPageTitle.Location = new System.Drawing.Point(24, 14);
            this.lblPageTitle.Text = "Stok Bahan Baku";

            this.lblPageSubtitle.AutoSize = true;
            this.lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPageSubtitle.ForeColor = System.Drawing.Color.FromArgb(130, 120, 125);
            this.lblPageSubtitle.Location = new System.Drawing.Point(26, 52);
            this.lblPageSubtitle.Text = "Pantau ketersediaan stok dapur dan daftarkan jenis bahan baku baru";

            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(225, 145, 171);
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(740, 22);
            this.btnRefresh.Size = new System.Drawing.Size(106, 36);
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;

            this.pnlTambahCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTambahCard.BackColor = System.Drawing.Color.White;
            this.pnlTambahCard.Controls.Add(this.btnTambahBahan);
            this.pnlTambahCard.Controls.Add(this.numStokAwal);
            this.pnlTambahCard.Controls.Add(this.lblStokAwal);
            this.pnlTambahCard.Controls.Add(this.cmbSatuan);
            this.pnlTambahCard.Controls.Add(this.lblSatuan);
            this.pnlTambahCard.Controls.Add(this.txtNamaBahanBaru);
            this.pnlTambahCard.Controls.Add(this.lblNamaBahan);
            this.pnlTambahCard.Controls.Add(this.lblJudulTambah);
            this.pnlTambahCard.Location = new System.Drawing.Point(24, 86);
            this.pnlTambahCard.Size = new System.Drawing.Size(822, 106);

            this.lblJudulTambah.AutoSize = true;
            this.lblJudulTambah.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblJudulTambah.ForeColor = System.Drawing.Color.FromArgb(185, 88, 122);
            this.lblJudulTambah.Location = new System.Drawing.Point(16, 12);
            this.lblJudulTambah.Text = "Tambah Jenis Bahan Baku Baru";

            this.lblNamaBahan.AutoSize = true;
            this.lblNamaBahan.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblNamaBahan.Location = new System.Drawing.Point(16, 40);
            this.lblNamaBahan.Text = "Nama Bahan Baku Baru";

            this.txtNamaBahanBaru.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtNamaBahanBaru.Location = new System.Drawing.Point(16, 60);
            this.txtNamaBahanBaru.Size = new System.Drawing.Size(280, 29);

            this.lblSatuan.AutoSize = true;
            this.lblSatuan.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSatuan.Location = new System.Drawing.Point(312, 40);
            this.lblSatuan.Text = "Satuan";

            this.cmbSatuan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSatuan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbSatuan.Location = new System.Drawing.Point(312, 60);
            this.cmbSatuan.Size = new System.Drawing.Size(150, 29);

            this.lblStokAwal.AutoSize = true;
            this.lblStokAwal.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblStokAwal.Location = new System.Drawing.Point(478, 40);
            this.lblStokAwal.Text = "Stok Awal";

            this.numStokAwal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numStokAwal.Location = new System.Drawing.Point(478, 60);
            this.numStokAwal.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numStokAwal.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.numStokAwal.Size = new System.Drawing.Size(120, 29);

            this.btnTambahBahan.BackColor = System.Drawing.Color.FromArgb(92, 175, 130);
            this.btnTambahBahan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTambahBahan.FlatAppearance.BorderSize = 0;
            this.btnTambahBahan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTambahBahan.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnTambahBahan.ForeColor = System.Drawing.Color.White;
            this.btnTambahBahan.Location = new System.Drawing.Point(616, 58);
            this.btnTambahBahan.Size = new System.Drawing.Size(188, 32);
            this.btnTambahBahan.Text = "+ Simpan Bahan Baru";
            this.btnTambahBahan.UseVisualStyleBackColor = false;

            this.pnlStokCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlStokCard.BackColor = System.Drawing.Color.White;
            this.pnlStokCard.Controls.Add(this.dgvStokBahan);
            this.pnlStokCard.Controls.Add(this.txtCariBahan);
            this.pnlStokCard.Controls.Add(this.lblJudulStok);
            this.pnlStokCard.Location = new System.Drawing.Point(24, 206);
            this.pnlStokCard.Size = new System.Drawing.Size(822, 414);

            this.lblJudulStok.AutoSize = true;
            this.lblJudulStok.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblJudulStok.ForeColor = System.Drawing.Color.FromArgb(185, 88, 122);
            this.lblJudulStok.Location = new System.Drawing.Point(16, 14);
            this.lblJudulStok.Text = "Daftar Stok Bahan Baku Saat Ini";

            this.txtCariBahan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCariBahan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCariBahan.Location = new System.Drawing.Point(566, 12);
            this.txtCariBahan.Size = new System.Drawing.Size(238, 27);

            this.dgvStokBahan.AllowUserToAddRows = false;
            this.dgvStokBahan.AllowUserToDeleteRows = false;
            this.dgvStokBahan.AllowUserToResizeRows = false;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(253, 246, 249);
            this.dgvStokBahan.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvStokBahan.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvStokBahan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStokBahan.BackgroundColor = System.Drawing.Color.White;
            this.dgvStokBahan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvStokBahan.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvStokBahan.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(225, 145, 171);
            headerStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.dgvStokBahan.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvStokBahan.ColumnHeadersHeight = 32;
            this.dgvStokBahan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(65, 55, 60);
            cellStyle.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(248, 224, 232);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(65, 55, 60);
            this.dgvStokBahan.DefaultCellStyle = cellStyle;
            this.dgvStokBahan.EnableHeadersVisualStyles = false;
            this.dgvStokBahan.GridColor = System.Drawing.Color.FromArgb(242, 234, 238);
            this.dgvStokBahan.Location = new System.Drawing.Point(16, 48);
            this.dgvStokBahan.ReadOnly = true;
            this.dgvStokBahan.RowHeadersVisible = false;
            this.dgvStokBahan.RowTemplate.Height = 29;
            this.dgvStokBahan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStokBahan.Size = new System.Drawing.Size(788, 350);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(250, 247, 248);
            this.ClientSize = new System.Drawing.Size(870, 640);
            this.Controls.Add(this.pnlStokCard);
            this.Controls.Add(this.pnlTambahCard);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.lblPageSubtitle);
            this.Controls.Add(this.lblPageTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "StokOwner";
            this.Text = "Stok Bahan Baku";

            this.pnlTambahCard.ResumeLayout(false);
            this.pnlTambahCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numStokAwal)).EndInit();
            this.pnlStokCard.ResumeLayout(false);
            this.pnlStokCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStokBahan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageSubtitle;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel pnlTambahCard;
        private System.Windows.Forms.Label lblJudulTambah;
        private System.Windows.Forms.Label lblNamaBahan;
        private System.Windows.Forms.TextBox txtNamaBahanBaru;
        private System.Windows.Forms.Label lblSatuan;
        private System.Windows.Forms.ComboBox cmbSatuan;
        private System.Windows.Forms.Label lblStokAwal;
        private System.Windows.Forms.NumericUpDown numStokAwal;
        private System.Windows.Forms.Button btnTambahBahan;
        private System.Windows.Forms.Panel pnlStokCard;
        private System.Windows.Forms.Label lblJudulStok;
        private System.Windows.Forms.TextBox txtCariBahan;
        private System.Windows.Forms.DataGridView dgvStokBahan;
    }
}