namespace Windforms_Toko_Roti.Views
{
    partial class StokRestoker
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
            this.pnlStokCard = new System.Windows.Forms.Panel();
            this.lblJudulStok = new System.Windows.Forms.Label();
            this.lblCari = new System.Windows.Forms.Label();
            this.txtCariBahan = new System.Windows.Forms.TextBox();
            this.dgvStokBahan = new System.Windows.Forms.DataGridView();

            this.pnlStokCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStokBahan)).BeginInit();
            this.SuspendLayout();

            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(65, 55, 60);
            this.lblPageTitle.Location = new System.Drawing.Point(24, 14);
            this.lblPageTitle.Text = "Monitoring Stok Bahan Baku";

            this.lblPageSubtitle.AutoSize = true;
            this.lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPageSubtitle.ForeColor = System.Drawing.Color.FromArgb(130, 120, 125);
            this.lblPageSubtitle.Location = new System.Drawing.Point(26, 52);
            this.lblPageSubtitle.Text = "Cek ketersediaan dan status stok bahan baku sebelum mengajukan pembelian di menu Pengeluaran";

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

            this.pnlStokCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlStokCard.BackColor = System.Drawing.Color.White;
            this.pnlStokCard.Controls.Add(this.dgvStokBahan);
            this.pnlStokCard.Controls.Add(this.txtCariBahan);
            this.pnlStokCard.Controls.Add(this.lblCari);
            this.pnlStokCard.Controls.Add(this.lblJudulStok);
            this.pnlStokCard.Location = new System.Drawing.Point(24, 86);
            this.pnlStokCard.Size = new System.Drawing.Size(822, 534);

            this.lblJudulStok.AutoSize = true;
            this.lblJudulStok.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblJudulStok.ForeColor = System.Drawing.Color.FromArgb(185, 88, 122);
            this.lblJudulStok.Location = new System.Drawing.Point(16, 14);
            this.lblJudulStok.Text = "Daftar Sisa Stok Bahan Baku";

            this.lblCari.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCari.AutoSize = true;
            this.lblCari.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblCari.Location = new System.Drawing.Point(520, 15);
            this.lblCari.Text = "Cari:";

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
            this.dgvStokBahan.Size = new System.Drawing.Size(788, 470);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(250, 247, 248);
            this.ClientSize = new System.Drawing.Size(870, 640);
            this.Controls.Add(this.pnlStokCard);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.lblPageSubtitle);
            this.Controls.Add(this.lblPageTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "StokRestoker";
            this.Text = "Stok Bahan Baku";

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
        private System.Windows.Forms.Panel pnlStokCard;
        private System.Windows.Forms.Label lblJudulStok;
        private System.Windows.Forms.Label lblCari;
        private System.Windows.Forms.TextBox txtCariBahan;
        private System.Windows.Forms.DataGridView dgvStokBahan;
    }
}