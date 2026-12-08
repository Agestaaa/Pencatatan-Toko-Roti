namespace Windforms_Toko_Roti.Views
{
    partial class PengeluaranRestoker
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
            System.Windows.Forms.DataGridViewCellStyle headerKeranjang = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle headerHistory = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altHistory = new System.Windows.Forms.DataGridViewCellStyle();

            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblPageSubtitle = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();

            this.pnlFormCard = new System.Windows.Forms.Panel();
            this.lblJudulForm = new System.Windows.Forms.Label();
            this.lblBahan = new System.Windows.Forms.Label();
            this.cmbBahan = new System.Windows.Forms.ComboBox();
            this.lblHarga = new System.Windows.Forms.Label();
            this.numHarga = new System.Windows.Forms.NumericUpDown();
            this.lblBerat = new System.Windows.Forms.Label();
            this.numBerat = new System.Windows.Forms.NumericUpDown();
            this.lblKuantitas = new System.Windows.Forms.Label();
            this.numKuantitas = new System.Windows.Forms.NumericUpDown();
            this.btnTambah = new System.Windows.Forms.Button();
            this.btnHapus = new System.Windows.Forms.Button();
            this.dgvKeranjang = new System.Windows.Forms.DataGridView();
            this.lblTotalEstimasi = new System.Windows.Forms.Label();
            this.btnKirimPengajuan = new System.Windows.Forms.Button();

            this.pnlHistoryCard = new System.Windows.Forms.Panel();
            this.lblJudulHistory = new System.Windows.Forms.Label();
            this.dgvHistoryPengeluaran = new System.Windows.Forms.DataGridView();

            this.pnlFormCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHarga)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBerat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKuantitas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKeranjang)).BeginInit();
            this.pnlHistoryCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistoryPengeluaran)).BeginInit();
            this.SuspendLayout();

            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(65, 55, 60);
            this.lblPageTitle.Location = new System.Drawing.Point(24, 14);
            this.lblPageTitle.Text = "Pengeluaran Pembelian Bahan Baku";

            this.lblPageSubtitle.AutoSize = true;
            this.lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPageSubtitle.ForeColor = System.Drawing.Color.FromArgb(130, 120, 125);
            this.lblPageSubtitle.Location = new System.Drawing.Point(26, 52);
            this.lblPageSubtitle.Text = "Ajukan pembelian bahan baku baru kepada Owner dan pantau riwayat pengeluaran";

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

            this.pnlFormCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlFormCard.BackColor = System.Drawing.Color.White;
            this.pnlFormCard.Controls.Add(this.btnKirimPengajuan);
            this.pnlFormCard.Controls.Add(this.lblTotalEstimasi);
            this.pnlFormCard.Controls.Add(this.dgvKeranjang);
            this.pnlFormCard.Controls.Add(this.btnHapus);
            this.pnlFormCard.Controls.Add(this.btnTambah);
            this.pnlFormCard.Controls.Add(this.numKuantitas);
            this.pnlFormCard.Controls.Add(this.lblKuantitas);
            this.pnlFormCard.Controls.Add(this.numBerat);
            this.pnlFormCard.Controls.Add(this.lblBerat);
            this.pnlFormCard.Controls.Add(this.numHarga);
            this.pnlFormCard.Controls.Add(this.lblHarga);
            this.pnlFormCard.Controls.Add(this.cmbBahan);
            this.pnlFormCard.Controls.Add(this.lblBahan);
            this.pnlFormCard.Controls.Add(this.lblJudulForm);
            this.pnlFormCard.Location = new System.Drawing.Point(24, 86);
            this.pnlFormCard.Size = new System.Drawing.Size(822, 275);

            this.lblJudulForm.AutoSize = true;
            this.lblJudulForm.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblJudulForm.ForeColor = System.Drawing.Color.FromArgb(185, 88, 122);
            this.lblJudulForm.Location = new System.Drawing.Point(16, 12);
            this.lblJudulForm.Text = "Ajukan Pengeluaran Baru (Pembelian Bahan Baku)";

            this.lblBahan.AutoSize = true;
            this.lblBahan.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBahan.Location = new System.Drawing.Point(16, 38);
            this.lblBahan.Text = "Bahan Baku";

            this.cmbBahan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBahan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbBahan.Location = new System.Drawing.Point(16, 58);
            this.cmbBahan.Size = new System.Drawing.Size(215, 28);

            this.lblHarga.AutoSize = true;
            this.lblHarga.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblHarga.Location = new System.Drawing.Point(242, 38);
            this.lblHarga.Text = "Harga Satuan (Rp)";

            this.numHarga.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numHarga.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numHarga.Location = new System.Drawing.Point(242, 58);
            this.numHarga.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            this.numHarga.Size = new System.Drawing.Size(135, 27);

            this.lblBerat.AutoSize = true;
            this.lblBerat.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBerat.Location = new System.Drawing.Point(388, 38);
            this.lblBerat.Text = "Kelipatan";

            this.numBerat.DecimalPlaces = 2;
            this.numBerat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numBerat.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this.numBerat.Location = new System.Drawing.Point(388, 58);
            this.numBerat.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numBerat.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            this.numBerat.Size = new System.Drawing.Size(100, 27);
            this.numBerat.Value = new decimal(new int[] { 1, 0, 0, 0 });

            this.lblKuantitas.AutoSize = true;
            this.lblKuantitas.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKuantitas.Location = new System.Drawing.Point(498, 38);
            this.lblKuantitas.Text = "Kuantitas";

            this.numKuantitas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numKuantitas.Location = new System.Drawing.Point(498, 58);
            this.numKuantitas.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numKuantitas.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numKuantitas.Size = new System.Drawing.Size(90, 27);
            this.numKuantitas.Value = new decimal(new int[] { 1, 0, 0, 0 });

            this.btnTambah.BackColor = System.Drawing.Color.FromArgb(225, 145, 171);
            this.btnTambah.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTambah.FlatAppearance.BorderSize = 0;
            this.btnTambah.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTambah.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnTambah.ForeColor = System.Drawing.Color.White;
            this.btnTambah.Location = new System.Drawing.Point(600, 57);
            this.btnTambah.Size = new System.Drawing.Size(98, 29);
            this.btnTambah.Text = "+ Tambah";
            this.btnTambah.UseVisualStyleBackColor = false;

            this.btnHapus.BackColor = System.Drawing.Color.FromArgb(238, 232, 235);
            this.btnHapus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHapus.FlatAppearance.BorderSize = 0;
            this.btnHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHapus.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnHapus.ForeColor = System.Drawing.Color.FromArgb(80, 70, 75);
            this.btnHapus.Location = new System.Drawing.Point(706, 57);
            this.btnHapus.Size = new System.Drawing.Size(98, 29);
            this.btnHapus.Text = "Hapus Baris";
            this.btnHapus.UseVisualStyleBackColor = false;

            this.dgvKeranjang.AllowUserToAddRows = false;
            this.dgvKeranjang.AllowUserToDeleteRows = false;
            this.dgvKeranjang.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvKeranjang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKeranjang.BackgroundColor = System.Drawing.Color.White;
            this.dgvKeranjang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            headerKeranjang.BackColor = System.Drawing.Color.FromArgb(225, 145, 171);
            headerKeranjang.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            headerKeranjang.ForeColor = System.Drawing.Color.White;
            this.dgvKeranjang.ColumnHeadersDefaultCellStyle = headerKeranjang;
            this.dgvKeranjang.ColumnHeadersHeight = 28;
            this.dgvKeranjang.EnableHeadersVisualStyles = false;
            this.dgvKeranjang.Location = new System.Drawing.Point(16, 96);
            this.dgvKeranjang.ReadOnly = true;
            this.dgvKeranjang.RowHeadersVisible = false;
            this.dgvKeranjang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKeranjang.Size = new System.Drawing.Size(788, 126);

            this.lblTotalEstimasi.AutoSize = true;
            this.lblTotalEstimasi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalEstimasi.Location = new System.Drawing.Point(16, 236);
            this.lblTotalEstimasi.Text = "Total Estimasi Pengeluaran: Rp 0";

            this.btnKirimPengajuan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKirimPengajuan.BackColor = System.Drawing.Color.FromArgb(92, 175, 130);
            this.btnKirimPengajuan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKirimPengajuan.FlatAppearance.BorderSize = 0;
            this.btnKirimPengajuan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKirimPengajuan.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnKirimPengajuan.ForeColor = System.Drawing.Color.White;
            this.btnKirimPengajuan.Location = new System.Drawing.Point(584, 230);
            this.btnKirimPengajuan.Size = new System.Drawing.Size(220, 34);
            this.btnKirimPengajuan.Text = "Kirim Pengajuan ke Owner";
            this.btnKirimPengajuan.UseVisualStyleBackColor = false;

            this.pnlHistoryCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlHistoryCard.BackColor = System.Drawing.Color.White;
            this.pnlHistoryCard.Controls.Add(this.dgvHistoryPengeluaran);
            this.pnlHistoryCard.Controls.Add(this.lblJudulHistory);
            this.pnlHistoryCard.Location = new System.Drawing.Point(24, 376);
            this.pnlHistoryCard.Size = new System.Drawing.Size(822, 246);

            this.lblJudulHistory.AutoSize = true;
            this.lblJudulHistory.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblJudulHistory.ForeColor = System.Drawing.Color.FromArgb(185, 88, 122);
            this.lblJudulHistory.Location = new System.Drawing.Point(16, 12);
            this.lblJudulHistory.Text = "History Pengeluaran & Status Persetujuan Owner";

            this.dgvHistoryPengeluaran.AllowUserToAddRows = false;
            this.dgvHistoryPengeluaran.AllowUserToDeleteRows = false;
            altHistory.BackColor = System.Drawing.Color.FromArgb(253, 246, 249);
            this.dgvHistoryPengeluaran.AlternatingRowsDefaultCellStyle = altHistory;
            this.dgvHistoryPengeluaran.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvHistoryPengeluaran.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistoryPengeluaran.BackgroundColor = System.Drawing.Color.White;
            this.dgvHistoryPengeluaran.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvHistoryPengeluaran.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            headerHistory.BackColor = System.Drawing.Color.FromArgb(225, 145, 171);
            headerHistory.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            headerHistory.ForeColor = System.Drawing.Color.White;
            this.dgvHistoryPengeluaran.ColumnHeadersDefaultCellStyle = headerHistory;
            this.dgvHistoryPengeluaran.ColumnHeadersHeight = 30;
            this.dgvHistoryPengeluaran.EnableHeadersVisualStyles = false;
            this.dgvHistoryPengeluaran.Location = new System.Drawing.Point(16, 44);
            this.dgvHistoryPengeluaran.ReadOnly = true;
            this.dgvHistoryPengeluaran.RowHeadersVisible = false;
            this.dgvHistoryPengeluaran.RowTemplate.Height = 28;
            this.dgvHistoryPengeluaran.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistoryPengeluaran.Size = new System.Drawing.Size(788, 188);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(250, 247, 248);
            this.ClientSize = new System.Drawing.Size(870, 640);
            this.Controls.Add(this.pnlHistoryCard);
            this.Controls.Add(this.pnlFormCard);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.lblPageSubtitle);
            this.Controls.Add(this.lblPageTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "PengeluaranRestoker";
            this.Text = "Pengeluaran";

            this.pnlFormCard.ResumeLayout(false);
            this.pnlFormCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHarga)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBerat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKuantitas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKeranjang)).EndInit();
            this.pnlHistoryCard.ResumeLayout(false);
            this.pnlHistoryCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistoryPengeluaran)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageSubtitle;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel pnlFormCard;
        private System.Windows.Forms.Label lblJudulForm;
        private System.Windows.Forms.Label lblBahan;
        private System.Windows.Forms.ComboBox cmbBahan;
        private System.Windows.Forms.Label lblHarga;
        private System.Windows.Forms.NumericUpDown numHarga;
        private System.Windows.Forms.Label lblBerat;
        private System.Windows.Forms.NumericUpDown numBerat;
        private System.Windows.Forms.Label lblKuantitas;
        private System.Windows.Forms.NumericUpDown numKuantitas;
        private System.Windows.Forms.Button btnTambah;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.DataGridView dgvKeranjang;
        private System.Windows.Forms.Label lblTotalEstimasi;
        private System.Windows.Forms.Button btnKirimPengajuan;
        private System.Windows.Forms.Panel pnlHistoryCard;
        private System.Windows.Forms.Label lblJudulHistory;
        private System.Windows.Forms.DataGridView dgvHistoryPengeluaran;
    }
}