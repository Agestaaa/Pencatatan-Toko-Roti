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
            System.Windows.Forms.DataGridViewCellStyle headerStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle headerStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();

            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblPageSubtitle = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();

            this.pnlStokCard = new System.Windows.Forms.Panel();
            this.lblJudulStok = new System.Windows.Forms.Label();
            this.txtCariBahan = new System.Windows.Forms.TextBox();
            this.dgvStokBahan = new System.Windows.Forms.DataGridView();

            this.pnlAccCard = new System.Windows.Forms.Panel();
            this.lblJudulAcc = new System.Windows.Forms.Label();
            this.btnTolak = new System.Windows.Forms.Button();
            this.btnAcc = new System.Windows.Forms.Button();
            this.dgvPermintaan = new System.Windows.Forms.DataGridView();

            this.pnlStokCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStokBahan)).BeginInit();
            this.pnlAccCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPermintaan)).BeginInit();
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
            this.lblPageSubtitle.Text = "Pantau ketersediaan stok bahan dan setujui pengajuan pembelian dari Baker";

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

            this.pnlStokCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlStokCard.BackColor = System.Drawing.Color.White;
            this.pnlStokCard.Controls.Add(this.dgvStokBahan);
            this.pnlStokCard.Controls.Add(this.txtCariBahan);
            this.pnlStokCard.Controls.Add(this.lblJudulStok);
            this.pnlStokCard.Location = new System.Drawing.Point(24, 86);
            this.pnlStokCard.Size = new System.Drawing.Size(822, 275);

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
            altRowStyle1.BackColor = System.Drawing.Color.FromArgb(253, 246, 249);
            this.dgvStokBahan.AlternatingRowsDefaultCellStyle = altRowStyle1;
            this.dgvStokBahan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvStokBahan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStokBahan.BackgroundColor = System.Drawing.Color.White;
            this.dgvStokBahan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvStokBahan.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvStokBahan.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            headerStyle1.BackColor = System.Drawing.Color.FromArgb(225, 145, 171);
            headerStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            headerStyle1.ForeColor = System.Drawing.Color.White;
            headerStyle1.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.dgvStokBahan.ColumnHeadersDefaultCellStyle = headerStyle1;
            this.dgvStokBahan.ColumnHeadersHeight = 32;
            this.dgvStokBahan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyle1.BackColor = System.Drawing.Color.White;
            cellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            cellStyle1.ForeColor = System.Drawing.Color.FromArgb(65, 55, 60);
            cellStyle1.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            cellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(248, 224, 232);
            cellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(65, 55, 60);
            this.dgvStokBahan.DefaultCellStyle = cellStyle1;
            this.dgvStokBahan.EnableHeadersVisualStyles = false;
            this.dgvStokBahan.GridColor = System.Drawing.Color.FromArgb(242, 234, 238);
            this.dgvStokBahan.Location = new System.Drawing.Point(16, 46);
            this.dgvStokBahan.ReadOnly = true;
            this.dgvStokBahan.RowHeadersVisible = false;
            this.dgvStokBahan.RowTemplate.Height = 28;
            this.dgvStokBahan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStokBahan.Size = new System.Drawing.Size(788, 214);

            this.pnlAccCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlAccCard.BackColor = System.Drawing.Color.White;
            this.pnlAccCard.Controls.Add(this.dgvPermintaan);
            this.pnlAccCard.Controls.Add(this.btnTolak);
            this.pnlAccCard.Controls.Add(this.btnAcc);
            this.pnlAccCard.Controls.Add(this.lblJudulAcc);
            this.pnlAccCard.Location = new System.Drawing.Point(24, 376);
            this.pnlAccCard.Size = new System.Drawing.Size(822, 245);

            this.lblJudulAcc.AutoSize = true;
            this.lblJudulAcc.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblJudulAcc.ForeColor = System.Drawing.Color.FromArgb(185, 88, 122);
            this.lblJudulAcc.Location = new System.Drawing.Point(16, 16);
            this.lblJudulAcc.Text = "Permintaan Pembelian Bahan Baku dari Baker (Menunggu ACC)";

            this.btnAcc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAcc.BackColor = System.Drawing.Color.FromArgb(92, 175, 130);
            this.btnAcc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAcc.FlatAppearance.BorderSize = 0;
            this.btnAcc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAcc.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnAcc.ForeColor = System.Drawing.Color.White;
            this.btnAcc.Location = new System.Drawing.Point(546, 11);
            this.btnAcc.Size = new System.Drawing.Size(145, 32);
            this.btnAcc.Text = "ACC Permintaan";
            this.btnAcc.UseVisualStyleBackColor = false;

            this.btnTolak.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTolak.BackColor = System.Drawing.Color.FromArgb(215, 95, 110);
            this.btnTolak.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTolak.FlatAppearance.BorderSize = 0;
            this.btnTolak.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTolak.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnTolak.ForeColor = System.Drawing.Color.White;
            this.btnTolak.Location = new System.Drawing.Point(700, 11);
            this.btnTolak.Size = new System.Drawing.Size(104, 32);
            this.btnTolak.Text = "Tolak";
            this.btnTolak.UseVisualStyleBackColor = false;

            this.dgvPermintaan.AllowUserToAddRows = false;
            this.dgvPermintaan.AllowUserToDeleteRows = false;
            this.dgvPermintaan.AllowUserToResizeRows = false;
            altRowStyle2.BackColor = System.Drawing.Color.FromArgb(253, 246, 249);
            this.dgvPermintaan.AlternatingRowsDefaultCellStyle = altRowStyle2;
            this.dgvPermintaan.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPermintaan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPermintaan.BackgroundColor = System.Drawing.Color.White;
            this.dgvPermintaan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPermintaan.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvPermintaan.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            headerStyle2.BackColor = System.Drawing.Color.FromArgb(225, 145, 171);
            headerStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            headerStyle2.ForeColor = System.Drawing.Color.White;
            headerStyle2.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.dgvPermintaan.ColumnHeadersDefaultCellStyle = headerStyle2;
            this.dgvPermintaan.ColumnHeadersHeight = 32;
            this.dgvPermintaan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyle2.BackColor = System.Drawing.Color.White;
            cellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            cellStyle2.ForeColor = System.Drawing.Color.FromArgb(65, 55, 60);
            cellStyle2.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            cellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(248, 224, 232);
            cellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(65, 55, 60);
            this.dgvPermintaan.DefaultCellStyle = cellStyle2;
            this.dgvPermintaan.EnableHeadersVisualStyles = false;
            this.dgvPermintaan.GridColor = System.Drawing.Color.FromArgb(242, 234, 238);
            this.dgvPermintaan.Location = new System.Drawing.Point(16, 52);
            this.dgvPermintaan.ReadOnly = true;
            this.dgvPermintaan.RowHeadersVisible = false;
            this.dgvPermintaan.RowTemplate.Height = 28;
            this.dgvPermintaan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPermintaan.Size = new System.Drawing.Size(788, 178);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(250, 247, 248);
            this.ClientSize = new System.Drawing.Size(870, 640);
            this.Controls.Add(this.pnlAccCard);
            this.Controls.Add(this.pnlStokCard);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.lblPageSubtitle);
            this.Controls.Add(this.lblPageTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "StokOwner";
            this.Text = "Stok Bahan Baku";

            this.pnlStokCard.ResumeLayout(false);
            this.pnlStokCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStokBahan)).EndInit();
            this.pnlAccCard.ResumeLayout(false);
            this.pnlAccCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPermintaan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageSubtitle;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel pnlStokCard;
        private System.Windows.Forms.Label lblJudulStok;
        private System.Windows.Forms.TextBox txtCariBahan;
        private System.Windows.Forms.DataGridView dgvStokBahan;
        private System.Windows.Forms.Panel pnlAccCard;
        private System.Windows.Forms.Label lblJudulAcc;
        private System.Windows.Forms.Button btnAcc;
        private System.Windows.Forms.Button btnTolak;
        private System.Windows.Forms.DataGridView dgvPermintaan;
    }
}