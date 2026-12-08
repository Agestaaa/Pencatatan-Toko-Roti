namespace Windforms_Toko_Roti.Views
{
    partial class StokBaker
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
            System.Windows.Forms.DataGridViewCellStyle headerStok = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altStok = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStok = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle headerResep = new System.Windows.Forms.DataGridViewCellStyle();

            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblPageSubtitle = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();

            this.pnlStokCard = new System.Windows.Forms.Panel();
            this.lblJudulStok = new System.Windows.Forms.Label();
            this.lblCari = new System.Windows.Forms.Label();
            this.txtCariBahan = new System.Windows.Forms.TextBox();
            this.dgvStokBahan = new System.Windows.Forms.DataGridView();

            this.pnlMasakCard = new System.Windows.Forms.Panel();
            this.lblJudulMasak = new System.Windows.Forms.Label();
            this.lblPilihRoti = new System.Windows.Forms.Label();
            this.cmbRoti = new System.Windows.Forms.ComboBox();
            this.lblJumlahMasak = new System.Windows.Forms.Label();
            this.numJumlahMasak = new System.Windows.Forms.NumericUpDown();
            this.btnMasakRoti = new System.Windows.Forms.Button();
            this.lblDaftarResep = new System.Windows.Forms.Label();
            this.dgvResepRoti = new System.Windows.Forms.DataGridView();

            this.pnlStokCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStokBahan)).BeginInit();
            this.pnlMasakCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numJumlahMasak)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResepRoti)).BeginInit();
            this.SuspendLayout();

            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(65, 55, 60);
            this.lblPageTitle.Location = new System.Drawing.Point(24, 14);
            this.lblPageTitle.Text = "Stok Bahan Baku Dapur";

            this.lblPageSubtitle.AutoSize = true;
            this.lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPageSubtitle.ForeColor = System.Drawing.Color.FromArgb(130, 120, 125);
            this.lblPageSubtitle.Location = new System.Drawing.Point(26, 52);
            this.lblPageSubtitle.Text = "Pantau sisa stok bahan baku dan proses pemakaian bahan sesuai resep roti yang dimasak";

            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(225, 145, 171);
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(760, 22);
            this.btnRefresh.Size = new System.Drawing.Size(106, 36);
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;

            this.pnlStokCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlStokCard.BackColor = System.Drawing.Color.White;
            this.pnlStokCard.Controls.Add(this.dgvStokBahan);
            this.pnlStokCard.Controls.Add(this.txtCariBahan);
            this.pnlStokCard.Controls.Add(this.lblCari);
            this.pnlStokCard.Controls.Add(this.lblJudulStok);
            this.pnlStokCard.Location = new System.Drawing.Point(24, 86);
            this.pnlStokCard.Size = new System.Drawing.Size(842, 245);

            this.lblJudulStok.AutoSize = true;
            this.lblJudulStok.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblJudulStok.ForeColor = System.Drawing.Color.FromArgb(185, 88, 122);
            this.lblJudulStok.Location = new System.Drawing.Point(16, 14);
            this.lblJudulStok.Text = "Daftar Stok Bahan Baku Tersisa";

            this.lblCari.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCari.AutoSize = true;
            this.lblCari.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblCari.Location = new System.Drawing.Point(540, 15);
            this.lblCari.Text = "Cari:";

            this.txtCariBahan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCariBahan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCariBahan.Location = new System.Drawing.Point(585, 12);
            this.txtCariBahan.Size = new System.Drawing.Size(240, 27);

            this.dgvStokBahan.AllowUserToAddRows = false;
            this.dgvStokBahan.AllowUserToDeleteRows = false;
            this.dgvStokBahan.AllowUserToResizeRows = false;
            altStok.BackColor = System.Drawing.Color.FromArgb(253, 246, 249);
            this.dgvStokBahan.AlternatingRowsDefaultCellStyle = altStok;
            this.dgvStokBahan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvStokBahan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStokBahan.BackgroundColor = System.Drawing.Color.White;
            this.dgvStokBahan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvStokBahan.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvStokBahan.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            headerStok.BackColor = System.Drawing.Color.FromArgb(225, 145, 171);
            headerStok.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            headerStok.ForeColor = System.Drawing.Color.White;
            headerStok.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.dgvStokBahan.ColumnHeadersDefaultCellStyle = headerStok;
            this.dgvStokBahan.ColumnHeadersHeight = 30;
            this.dgvStokBahan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStok.BackColor = System.Drawing.Color.White;
            cellStok.Font = new System.Drawing.Font("Segoe UI", 9F);
            cellStok.ForeColor = System.Drawing.Color.FromArgb(65, 55, 60);
            cellStok.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            cellStok.SelectionBackColor = System.Drawing.Color.FromArgb(248, 224, 232);
            cellStok.SelectionForeColor = System.Drawing.Color.FromArgb(65, 55, 60);
            this.dgvStokBahan.DefaultCellStyle = cellStok;
            this.dgvStokBahan.EnableHeadersVisualStyles = false;
            this.dgvStokBahan.GridColor = System.Drawing.Color.FromArgb(242, 234, 238);
            this.dgvStokBahan.Location = new System.Drawing.Point(16, 46);
            this.dgvStokBahan.ReadOnly = true;
            this.dgvStokBahan.RowHeadersVisible = false;
            this.dgvStokBahan.RowTemplate.Height = 27;
            this.dgvStokBahan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStokBahan.Size = new System.Drawing.Size(809, 184);

            this.pnlMasakCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMasakCard.BackColor = System.Drawing.Color.White;
            this.pnlMasakCard.Controls.Add(this.dgvResepRoti);
            this.pnlMasakCard.Controls.Add(this.lblDaftarResep);
            this.pnlMasakCard.Controls.Add(this.btnMasakRoti);
            this.pnlMasakCard.Controls.Add(this.numJumlahMasak);
            this.pnlMasakCard.Controls.Add(this.lblJumlahMasak);
            this.pnlMasakCard.Controls.Add(this.cmbRoti);
            this.pnlMasakCard.Controls.Add(this.lblPilihRoti);
            this.pnlMasakCard.Controls.Add(this.lblJudulMasak);
            this.pnlMasakCard.Location = new System.Drawing.Point(24, 346);
            this.pnlMasakCard.Size = new System.Drawing.Size(842, 310);

            this.lblJudulMasak.AutoSize = true;
            this.lblJudulMasak.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblJudulMasak.ForeColor = System.Drawing.Color.FromArgb(185, 88, 122);
            this.lblJudulMasak.Location = new System.Drawing.Point(16, 12);
            this.lblJudulMasak.Text = "Masak Roti & Kurangi Stok Bahan Baku (Berdasarkan Resep)";

            this.lblPilihRoti.AutoSize = true;
            this.lblPilihRoti.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPilihRoti.Location = new System.Drawing.Point(16, 40);
            this.lblPilihRoti.Text = "Pilih Roti yang Dimasak";

            this.cmbRoti.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRoti.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbRoti.Location = new System.Drawing.Point(16, 60);
            this.cmbRoti.Size = new System.Drawing.Size(320, 29);

            this.lblJumlahMasak.AutoSize = true;
            this.lblJumlahMasak.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblJumlahMasak.Location = new System.Drawing.Point(354, 40);
            this.lblJumlahMasak.Text = "Jumlah Adonan / Resep";

            this.numJumlahMasak.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numJumlahMasak.Location = new System.Drawing.Point(354, 60);
            this.numJumlahMasak.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            this.numJumlahMasak.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numJumlahMasak.Size = new System.Drawing.Size(165, 29);
            this.numJumlahMasak.Value = new decimal(new int[] { 1, 0, 0, 0 });

            this.btnMasakRoti.BackColor = System.Drawing.Color.FromArgb(215, 95, 110);
            this.btnMasakRoti.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMasakRoti.FlatAppearance.BorderSize = 0;
            this.btnMasakRoti.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMasakRoti.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnMasakRoti.ForeColor = System.Drawing.Color.White;
            this.btnMasakRoti.Location = new System.Drawing.Point(540, 58);
            this.btnMasakRoti.Size = new System.Drawing.Size(285, 32);
            this.btnMasakRoti.Text = "Proses Masak & Kurangi Stok Bahan";
            this.btnMasakRoti.UseVisualStyleBackColor = false;

            this.lblDaftarResep.AutoSize = true;
            this.lblDaftarResep.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDaftarResep.ForeColor = System.Drawing.Color.FromArgb(95, 85, 90);
            this.lblDaftarResep.Location = new System.Drawing.Point(16, 102);
            this.lblDaftarResep.Text = "Rincian Bahan Baku pada Resep Roti Terpilih:";

            this.dgvResepRoti.AllowUserToAddRows = false;
            this.dgvResepRoti.AllowUserToDeleteRows = false;
            this.dgvResepRoti.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvResepRoti.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvResepRoti.BackgroundColor = System.Drawing.Color.White;
            this.dgvResepRoti.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvResepRoti.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            headerResep.BackColor = System.Drawing.Color.FromArgb(225, 145, 171);
            headerResep.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            headerResep.ForeColor = System.Drawing.Color.White;
            this.dgvResepRoti.ColumnHeadersDefaultCellStyle = headerResep;
            this.dgvResepRoti.ColumnHeadersHeight = 30;
            this.dgvResepRoti.EnableHeadersVisualStyles = false;
            this.dgvResepRoti.Location = new System.Drawing.Point(16, 124);
            this.dgvResepRoti.ReadOnly = true;
            this.dgvResepRoti.RowHeadersVisible = false;
            this.dgvResepRoti.RowTemplate.Height = 28;
            this.dgvResepRoti.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvResepRoti.Size = new System.Drawing.Size(809, 170);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(250, 247, 248);
            this.ClientSize = new System.Drawing.Size(890, 675);
            this.Controls.Add(this.pnlMasakCard);
            this.Controls.Add(this.pnlStokCard);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.lblPageSubtitle);
            this.Controls.Add(this.lblPageTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "StokBaker";
            this.Text = "Stok Bahan Baku";

            this.pnlStokCard.ResumeLayout(false);
            this.pnlStokCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStokBahan)).EndInit();
            this.pnlMasakCard.ResumeLayout(false);
            this.pnlMasakCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numJumlahMasak)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResepRoti)).EndInit();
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
        private System.Windows.Forms.Panel pnlMasakCard;
        private System.Windows.Forms.Label lblJudulMasak;
        private System.Windows.Forms.Label lblPilihRoti;
        private System.Windows.Forms.ComboBox cmbRoti;
        private System.Windows.Forms.Label lblJumlahMasak;
        private System.Windows.Forms.NumericUpDown numJumlahMasak;
        private System.Windows.Forms.Button btnMasakRoti;
        private System.Windows.Forms.Label lblDaftarResep;
        private System.Windows.Forms.DataGridView dgvResepRoti;
    }
}