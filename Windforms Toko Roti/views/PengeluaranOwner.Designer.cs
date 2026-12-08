namespace Windforms_Toko_Roti.Views
{
    partial class PengeluaranOwner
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
            System.Windows.Forms.DataGridViewCellStyle headerStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle headerStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();

            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblPageSubtitle = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();

            this.pnlAccCard = new System.Windows.Forms.Panel();
            this.lblJudulAcc = new System.Windows.Forms.Label();
            this.btnAcc = new System.Windows.Forms.Button();
            this.btnTolak = new System.Windows.Forms.Button();
            this.dgvPengajuan = new System.Windows.Forms.DataGridView();

            this.pnlHistoryCard = new System.Windows.Forms.Panel();
            this.lblJudulHistory = new System.Windows.Forms.Label();
            this.txtCariBahan = new System.Windows.Forms.TextBox();
            this.chkFilterTanggal = new System.Windows.Forms.CheckBox();
            this.dtpDari = new System.Windows.Forms.DateTimePicker();
            this.dtpSampai = new System.Windows.Forms.DateTimePicker();
            this.lblTotalPengeluaran = new System.Windows.Forms.Label();
            this.dgvHistoryPengeluaran = new System.Windows.Forms.DataGridView();

            this.pnlAccCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPengajuan)).BeginInit();
            this.pnlHistoryCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistoryPengeluaran)).BeginInit();
            this.SuspendLayout();

            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(65, 55, 60);
            this.lblPageTitle.Location = new System.Drawing.Point(24, 14);
            this.lblPageTitle.Text = "Data Pengeluaran";

            this.lblPageSubtitle.AutoSize = true;
            this.lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPageSubtitle.ForeColor = System.Drawing.Color.FromArgb(130, 120, 125);
            this.lblPageSubtitle.Location = new System.Drawing.Point(26, 52);
            this.lblPageSubtitle.Text = "Setujui pengajuan pembelian bahan baku dari Restoker dan pantau riwayat pengeluaran";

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

            this.pnlAccCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlAccCard.BackColor = System.Drawing.Color.White;
            this.pnlAccCard.Controls.Add(this.dgvPengajuan);
            this.pnlAccCard.Controls.Add(this.btnTolak);
            this.pnlAccCard.Controls.Add(this.btnAcc);
            this.pnlAccCard.Controls.Add(this.lblJudulAcc);
            this.pnlAccCard.Location = new System.Drawing.Point(24, 86);
            this.pnlAccCard.Size = new System.Drawing.Size(822, 225);

            this.lblJudulAcc.AutoSize = true;
            this.lblJudulAcc.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblJudulAcc.ForeColor = System.Drawing.Color.FromArgb(185, 88, 122);
            this.lblJudulAcc.Location = new System.Drawing.Point(16, 15);
            this.lblJudulAcc.Text = "Pengajuan Pembelian Bahan dari Restoker (Menunggu ACC)";

            this.btnAcc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAcc.BackColor = System.Drawing.Color.FromArgb(92, 175, 130);
            this.btnAcc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAcc.FlatAppearance.BorderSize = 0;
            this.btnAcc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAcc.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnAcc.ForeColor = System.Drawing.Color.White;
            this.btnAcc.Location = new System.Drawing.Point(546, 10);
            this.btnAcc.Size = new System.Drawing.Size(145, 32);
            this.btnAcc.Text = "ACC Pengajuan";
            this.btnAcc.UseVisualStyleBackColor = false;

            this.btnTolak.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTolak.BackColor = System.Drawing.Color.FromArgb(215, 95, 110);
            this.btnTolak.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTolak.FlatAppearance.BorderSize = 0;
            this.btnTolak.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTolak.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnTolak.ForeColor = System.Drawing.Color.White;
            this.btnTolak.Location = new System.Drawing.Point(700, 10);
            this.btnTolak.Size = new System.Drawing.Size(104, 32);
            this.btnTolak.Text = "Tolak";
            this.btnTolak.UseVisualStyleBackColor = false;

            this.dgvPengajuan.AllowUserToAddRows = false;
            this.dgvPengajuan.AllowUserToDeleteRows = false;
            this.dgvPengajuan.AllowUserToResizeRows = false;
            altRowStyle1.BackColor = System.Drawing.Color.FromArgb(253, 246, 249);
            this.dgvPengajuan.AlternatingRowsDefaultCellStyle = altRowStyle1;
            this.dgvPengajuan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPengajuan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPengajuan.BackgroundColor = System.Drawing.Color.White;
            this.dgvPengajuan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPengajuan.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvPengajuan.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            headerStyle1.BackColor = System.Drawing.Color.FromArgb(225, 145, 171);
            headerStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            headerStyle1.ForeColor = System.Drawing.Color.White;
            headerStyle1.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.dgvPengajuan.ColumnHeadersDefaultCellStyle = headerStyle1;
            this.dgvPengajuan.ColumnHeadersHeight = 30;
            this.dgvPengajuan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyle1.BackColor = System.Drawing.Color.White;
            cellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            cellStyle1.ForeColor = System.Drawing.Color.FromArgb(65, 55, 60);
            cellStyle1.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            cellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(248, 224, 232);
            cellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(65, 55, 60);
            this.dgvPengajuan.DefaultCellStyle = cellStyle1;
            this.dgvPengajuan.EnableHeadersVisualStyles = false;
            this.dgvPengajuan.GridColor = System.Drawing.Color.FromArgb(242, 234, 238);
            this.dgvPengajuan.Location = new System.Drawing.Point(16, 48);
            this.dgvPengajuan.ReadOnly = true;
            this.dgvPengajuan.RowHeadersVisible = false;
            this.dgvPengajuan.RowTemplate.Height = 28;
            this.dgvPengajuan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPengajuan.Size = new System.Drawing.Size(788, 162);

            this.pnlHistoryCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlHistoryCard.BackColor = System.Drawing.Color.White;
            this.pnlHistoryCard.Controls.Add(this.dgvHistoryPengeluaran);
            this.pnlHistoryCard.Controls.Add(this.lblTotalPengeluaran);
            this.pnlHistoryCard.Controls.Add(this.dtpSampai);
            this.pnlHistoryCard.Controls.Add(this.dtpDari);
            this.pnlHistoryCard.Controls.Add(this.chkFilterTanggal);
            this.pnlHistoryCard.Controls.Add(this.txtCariBahan);
            this.pnlHistoryCard.Controls.Add(this.lblJudulHistory);
            this.pnlHistoryCard.Location = new System.Drawing.Point(24, 326);
            this.pnlHistoryCard.Size = new System.Drawing.Size(822, 296);

            this.lblJudulHistory.AutoSize = true;
            this.lblJudulHistory.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblJudulHistory.ForeColor = System.Drawing.Color.FromArgb(185, 88, 122);
            this.lblJudulHistory.Location = new System.Drawing.Point(16, 12);
            this.lblJudulHistory.Text = "History Pengeluaran Bahan Baku";

            this.lblTotalPengeluaran.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalPengeluaran.AutoSize = true;
            this.lblTotalPengeluaran.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalPengeluaran.ForeColor = System.Drawing.Color.FromArgb(185, 88, 122);
            this.lblTotalPengeluaran.Location = new System.Drawing.Point(565, 13);
            this.lblTotalPengeluaran.Text = "Total: Rp 0";

            this.txtCariBahan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCariBahan.Location = new System.Drawing.Point(16, 42);
            this.txtCariBahan.Size = new System.Drawing.Size(210, 27);

            this.chkFilterTanggal.AutoSize = true;
            this.chkFilterTanggal.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.chkFilterTanggal.Location = new System.Drawing.Point(242, 46);
            this.chkFilterTanggal.Text = "Filter Tanggal:";

            this.dtpDari.Enabled = false;
            this.dtpDari.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.dtpDari.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDari.Location = new System.Drawing.Point(362, 42);
            this.dtpDari.Size = new System.Drawing.Size(110, 26);

            this.dtpSampai.Enabled = false;
            this.dtpSampai.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.dtpSampai.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpSampai.Location = new System.Drawing.Point(480, 42);
            this.dtpSampai.Size = new System.Drawing.Size(110, 26);

            this.dgvHistoryPengeluaran.AllowUserToAddRows = false;
            this.dgvHistoryPengeluaran.AllowUserToDeleteRows = false;
            this.dgvHistoryPengeluaran.AllowUserToResizeRows = false;
            altRowStyle2.BackColor = System.Drawing.Color.FromArgb(253, 246, 249);
            this.dgvHistoryPengeluaran.AlternatingRowsDefaultCellStyle = altRowStyle2;
            this.dgvHistoryPengeluaran.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvHistoryPengeluaran.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistoryPengeluaran.BackgroundColor = System.Drawing.Color.White;
            this.dgvHistoryPengeluaran.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvHistoryPengeluaran.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvHistoryPengeluaran.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            headerStyle2.BackColor = System.Drawing.Color.FromArgb(225, 145, 171);
            headerStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            headerStyle2.ForeColor = System.Drawing.Color.White;
            headerStyle2.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.dgvHistoryPengeluaran.ColumnHeadersDefaultCellStyle = headerStyle2;
            this.dgvHistoryPengeluaran.ColumnHeadersHeight = 30;
            this.dgvHistoryPengeluaran.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyle2.BackColor = System.Drawing.Color.White;
            cellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            cellStyle2.ForeColor = System.Drawing.Color.FromArgb(65, 55, 60);
            cellStyle2.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            cellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(248, 224, 232);
            cellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(65, 55, 60);
            this.dgvHistoryPengeluaran.DefaultCellStyle = cellStyle2;
            this.dgvHistoryPengeluaran.EnableHeadersVisualStyles = false;
            this.dgvHistoryPengeluaran.GridColor = System.Drawing.Color.FromArgb(242, 234, 238);
            this.dgvHistoryPengeluaran.Location = new System.Drawing.Point(16, 76);
            this.dgvHistoryPengeluaran.ReadOnly = true;
            this.dgvHistoryPengeluaran.RowHeadersVisible = false;
            this.dgvHistoryPengeluaran.RowTemplate.Height = 28;
            this.dgvHistoryPengeluaran.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistoryPengeluaran.Size = new System.Drawing.Size(788, 206);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(250, 247, 248);
            this.ClientSize = new System.Drawing.Size(870, 640);
            this.Controls.Add(this.pnlHistoryCard);
            this.Controls.Add(this.pnlAccCard);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.lblPageSubtitle);
            this.Controls.Add(this.lblPageTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "PengeluaranOwner";
            this.Text = "Data Pengeluaran";

            this.pnlAccCard.ResumeLayout(false);
            this.pnlAccCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPengajuan)).EndInit();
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
        private System.Windows.Forms.Panel pnlAccCard;
        private System.Windows.Forms.Label lblJudulAcc;
        private System.Windows.Forms.Button btnAcc;
        private System.Windows.Forms.Button btnTolak;
        private System.Windows.Forms.DataGridView dgvPengajuan;
        private System.Windows.Forms.Panel pnlHistoryCard;
        private System.Windows.Forms.Label lblJudulHistory;
        private System.Windows.Forms.TextBox txtCariBahan;
        private System.Windows.Forms.CheckBox chkFilterTanggal;
        private System.Windows.Forms.DateTimePicker dtpDari;
        private System.Windows.Forms.DateTimePicker dtpSampai;
        private System.Windows.Forms.Label lblTotalPengeluaran;
        private System.Windows.Forms.DataGridView dgvHistoryPengeluaran;
    }
}