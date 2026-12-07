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
            System.Windows.Forms.DataGridViewCellStyle headerKeranjang = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle headerRiwayat = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle headerResep = new System.Windows.Forms.DataGridViewCellStyle();

            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblPageSubtitle = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();

            this.pnlStokCard = new System.Windows.Forms.Panel();
            this.lblJudulStok = new System.Windows.Forms.Label();
            this.lblCari = new System.Windows.Forms.Label();
            this.txtCariBahan = new System.Windows.Forms.TextBox();
            this.dgvStokBahan = new System.Windows.Forms.DataGridView();

            this.tabAksiBaker = new System.Windows.Forms.TabControl();
            this.tabPengajuan = new System.Windows.Forms.TabPage();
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
            this.lblKeranjang = new System.Windows.Forms.Label();
            this.dgvKeranjang = new System.Windows.Forms.DataGridView();
            this.lblRiwayat = new System.Windows.Forms.Label();
            this.dgvRiwayat = new System.Windows.Forms.DataGridView();
            this.lblTotalEstimasi = new System.Windows.Forms.Label();
            this.btnKirimPengajuan = new System.Windows.Forms.Button();

            this.tabMasakResep = new System.Windows.Forms.TabPage();
            this.lblPilihRoti = new System.Windows.Forms.Label();
            this.cmbRoti = new System.Windows.Forms.ComboBox();
            this.lblJumlahMasak = new System.Windows.Forms.Label();
            this.numJumlahMasak = new System.Windows.Forms.NumericUpDown();
            this.btnMasakRoti = new System.Windows.Forms.Button();
            this.lblDaftarResep = new System.Windows.Forms.Label();
            this.dgvResepRoti = new System.Windows.Forms.DataGridView();

            this.pnlStokCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStokBahan)).BeginInit();
            this.tabAksiBaker.SuspendLayout();
            this.tabPengajuan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHarga)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBerat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKuantitas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKeranjang)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRiwayat)).BeginInit();
            this.tabMasakResep.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numJumlahMasak)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResepRoti)).BeginInit();
            this.SuspendLayout();

            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(65, 55, 60);
            this.lblPageTitle.Location = new System.Drawing.Point(24, 12);
            this.lblPageTitle.Text = "Stok Bahan Baku";

            this.lblPageSubtitle.AutoSize = true;
            this.lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPageSubtitle.ForeColor = System.Drawing.Color.FromArgb(130, 120, 125);
            this.lblPageSubtitle.Location = new System.Drawing.Point(26, 48);
            this.lblPageSubtitle.Text = "Pantau stok dapur, ajukan pembelian bahan ke Owner, dan masak roti sesuai resep";

            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(225, 145, 171);
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(801, 18);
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
            this.pnlStokCard.Location = new System.Drawing.Point(24, 78);
            this.pnlStokCard.Size = new System.Drawing.Size(883, 240);

            this.lblJudulStok.AutoSize = true;
            this.lblJudulStok.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblJudulStok.ForeColor = System.Drawing.Color.FromArgb(185, 88, 122);
            this.lblJudulStok.Location = new System.Drawing.Point(16, 12);
            this.lblJudulStok.Text = "Daftar Stok Bahan Baku Dapur Saat Ini";

            this.lblCari.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCari.AutoSize = true;
            this.lblCari.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblCari.ForeColor = System.Drawing.Color.FromArgb(95, 85, 90);
            this.lblCari.Location = new System.Drawing.Point(575, 14);
            this.lblCari.Text = "Cari:";

            this.txtCariBahan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCariBahan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCariBahan.Location = new System.Drawing.Point(622, 10);
            this.txtCariBahan.Size = new System.Drawing.Size(245, 27);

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
            this.dgvStokBahan.Location = new System.Drawing.Point(16, 42);
            this.dgvStokBahan.ReadOnly = true;
            this.dgvStokBahan.RowHeadersVisible = false;
            this.dgvStokBahan.RowTemplate.Height = 27;
            this.dgvStokBahan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStokBahan.Size = new System.Drawing.Size(851, 184);

            this.tabAksiBaker.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabAksiBaker.Controls.Add(this.tabPengajuan);
            this.tabAksiBaker.Controls.Add(this.tabMasakResep);
            this.tabAksiBaker.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.tabAksiBaker.Location = new System.Drawing.Point(24, 330);
            this.tabAksiBaker.SelectedIndex = 0;
            this.tabAksiBaker.Size = new System.Drawing.Size(883, 372);

            this.tabPengajuan.BackColor = System.Drawing.Color.White;
            this.tabPengajuan.Controls.Add(this.btnKirimPengajuan);
            this.tabPengajuan.Controls.Add(this.lblTotalEstimasi);
            this.tabPengajuan.Controls.Add(this.dgvRiwayat);
            this.tabPengajuan.Controls.Add(this.lblRiwayat);
            this.tabPengajuan.Controls.Add(this.dgvKeranjang);
            this.tabPengajuan.Controls.Add(this.lblKeranjang);
            this.tabPengajuan.Controls.Add(this.btnHapus);
            this.tabPengajuan.Controls.Add(this.btnTambah);
            this.tabPengajuan.Controls.Add(this.numKuantitas);
            this.tabPengajuan.Controls.Add(this.lblKuantitas);
            this.tabPengajuan.Controls.Add(this.numBerat);
            this.tabPengajuan.Controls.Add(this.lblBerat);
            this.tabPengajuan.Controls.Add(this.numHarga);
            this.tabPengajuan.Controls.Add(this.lblHarga);
            this.tabPengajuan.Controls.Add(this.cmbBahan);
            this.tabPengajuan.Controls.Add(this.lblBahan);
            this.tabPengajuan.Text = "Ajukan Pembelian Bahan (ke Owner)";

            this.lblBahan.AutoSize = true;
            this.lblBahan.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBahan.Location = new System.Drawing.Point(16, 12);
            this.lblBahan.Text = "Bahan Baku";

            this.cmbBahan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBahan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbBahan.Location = new System.Drawing.Point(16, 32);
            this.cmbBahan.Size = new System.Drawing.Size(225, 28);

            this.lblHarga.AutoSize = true;
            this.lblHarga.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblHarga.Location = new System.Drawing.Point(252, 12);
            this.lblHarga.Text = "Harga Satuan (Rp)";

            this.numHarga.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numHarga.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numHarga.Location = new System.Drawing.Point(252, 32);
            this.numHarga.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            this.numHarga.Size = new System.Drawing.Size(140, 27);

            this.lblBerat.AutoSize = true;
            this.lblBerat.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBerat.Location = new System.Drawing.Point(404, 12);
            this.lblBerat.Text = "Kelipatan";

            this.numBerat.DecimalPlaces = 2;
            this.numBerat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numBerat.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this.numBerat.Location = new System.Drawing.Point(404, 32);
            this.numBerat.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numBerat.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            this.numBerat.Size = new System.Drawing.Size(110, 27);
            this.numBerat.Value = new decimal(new int[] { 1, 0, 0, 0 });

            this.lblKuantitas.AutoSize = true;
            this.lblKuantitas.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKuantitas.Location = new System.Drawing.Point(526, 12);
            this.lblKuantitas.Text = "Jumlah Beli";

            this.numKuantitas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numKuantitas.Location = new System.Drawing.Point(526, 32);
            this.numKuantitas.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numKuantitas.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numKuantitas.Size = new System.Drawing.Size(100, 27);
            this.numKuantitas.Value = new decimal(new int[] { 1, 0, 0, 0 });

            this.btnTambah.BackColor = System.Drawing.Color.FromArgb(225, 145, 171);
            this.btnTambah.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTambah.FlatAppearance.BorderSize = 0;
            this.btnTambah.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTambah.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnTambah.ForeColor = System.Drawing.Color.White;
            this.btnTambah.Location = new System.Drawing.Point(640, 31);
            this.btnTambah.Size = new System.Drawing.Size(105, 29);
            this.btnTambah.Text = "+ Tambah";
            this.btnTambah.UseVisualStyleBackColor = false;

            this.btnHapus.BackColor = System.Drawing.Color.FromArgb(238, 232, 235);
            this.btnHapus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHapus.FlatAppearance.BorderSize = 0;
            this.btnHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHapus.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnHapus.ForeColor = System.Drawing.Color.FromArgb(80, 70, 75);
            this.btnHapus.Location = new System.Drawing.Point(753, 31);
            this.btnHapus.Size = new System.Drawing.Size(106, 29);
            this.btnHapus.Text = "Hapus Baris";
            this.btnHapus.UseVisualStyleBackColor = false;

            this.lblKeranjang.AutoSize = true;
            this.lblKeranjang.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKeranjang.ForeColor = System.Drawing.Color.FromArgb(95, 85, 90);
            this.lblKeranjang.Location = new System.Drawing.Point(16, 70);
            this.lblKeranjang.Text = "Daftar Bahan Diajukan:";

            this.dgvKeranjang.AllowUserToAddRows = false;
            this.dgvKeranjang.AllowUserToDeleteRows = false;
            this.dgvKeranjang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKeranjang.BackgroundColor = System.Drawing.Color.White;
            this.dgvKeranjang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            headerKeranjang.BackColor = System.Drawing.Color.FromArgb(225, 145, 171);
            headerKeranjang.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            headerKeranjang.ForeColor = System.Drawing.Color.White;
            this.dgvKeranjang.ColumnHeadersDefaultCellStyle = headerKeranjang;
            this.dgvKeranjang.ColumnHeadersHeight = 28;
            this.dgvKeranjang.EnableHeadersVisualStyles = false;
            this.dgvKeranjang.Location = new System.Drawing.Point(16, 92);
            this.dgvKeranjang.ReadOnly = true;
            this.dgvKeranjang.RowHeadersVisible = false;
            this.dgvKeranjang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKeranjang.Size = new System.Drawing.Size(412, 192);

            this.lblRiwayat.AutoSize = true;
            this.lblRiwayat.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblRiwayat.ForeColor = System.Drawing.Color.FromArgb(95, 85, 90);
            this.lblRiwayat.Location = new System.Drawing.Point(444, 70);
            this.lblRiwayat.Text = "Riwayat Pengajuan & Status ACC Owner:";

            this.dgvRiwayat.AllowUserToAddRows = false;
            this.dgvRiwayat.AllowUserToDeleteRows = false;
            this.dgvRiwayat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRiwayat.BackgroundColor = System.Drawing.Color.White;
            this.dgvRiwayat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            headerRiwayat.BackColor = System.Drawing.Color.FromArgb(225, 145, 171);
            headerRiwayat.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            headerRiwayat.ForeColor = System.Drawing.Color.White;
            this.dgvRiwayat.ColumnHeadersDefaultCellStyle = headerRiwayat;
            this.dgvRiwayat.ColumnHeadersHeight = 28;
            this.dgvRiwayat.EnableHeadersVisualStyles = false;
            this.dgvRiwayat.Location = new System.Drawing.Point(444, 92);
            this.dgvRiwayat.ReadOnly = true;
            this.dgvRiwayat.RowHeadersVisible = false;
            this.dgvRiwayat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRiwayat.Size = new System.Drawing.Size(415, 192);

            this.lblTotalEstimasi.AutoSize = true;
            this.lblTotalEstimasi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalEstimasi.Location = new System.Drawing.Point(16, 300);
            this.lblTotalEstimasi.Text = "Estimasi Pengajuan: Rp 0";

            this.btnKirimPengajuan.BackColor = System.Drawing.Color.FromArgb(92, 175, 130);
            this.btnKirimPengajuan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKirimPengajuan.FlatAppearance.BorderSize = 0;
            this.btnKirimPengajuan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKirimPengajuan.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnKirimPengajuan.ForeColor = System.Drawing.Color.White;
            this.btnKirimPengajuan.Location = new System.Drawing.Point(639, 294);
            this.btnKirimPengajuan.Size = new System.Drawing.Size(220, 34);
            this.btnKirimPengajuan.Text = "Kirim Pengajuan ke Owner";
            this.btnKirimPengajuan.UseVisualStyleBackColor = false;

            this.tabMasakResep.BackColor = System.Drawing.Color.White;
            this.tabMasakResep.Controls.Add(this.dgvResepRoti);
            this.tabMasakResep.Controls.Add(this.lblDaftarResep);
            this.tabMasakResep.Controls.Add(this.btnMasakRoti);
            this.tabMasakResep.Controls.Add(this.numJumlahMasak);
            this.tabMasakResep.Controls.Add(this.lblJumlahMasak);
            this.tabMasakResep.Controls.Add(this.cmbRoti);
            this.tabMasakResep.Controls.Add(this.lblPilihRoti);
            this.tabMasakResep.Text = "Masak Roti & Kurangi Stok (Berdasarkan Resep)";

            this.lblPilihRoti.AutoSize = true;
            this.lblPilihRoti.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblPilihRoti.Location = new System.Drawing.Point(18, 16);
            this.lblPilihRoti.Text = "Pilih Roti yang Dimasak";

            this.cmbRoti.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRoti.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbRoti.Location = new System.Drawing.Point(18, 38);
            this.cmbRoti.Size = new System.Drawing.Size(340, 29);

            this.lblJumlahMasak.AutoSize = true;
            this.lblJumlahMasak.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblJumlahMasak.Location = new System.Drawing.Point(378, 16);
            this.lblJumlahMasak.Text = "Jumlah Adonan / Resep Dimasak";

            this.numJumlahMasak.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numJumlahMasak.Location = new System.Drawing.Point(378, 38);
            this.numJumlahMasak.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            this.numJumlahMasak.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numJumlahMasak.Size = new System.Drawing.Size(180, 29);
            this.numJumlahMasak.Value = new decimal(new int[] { 1, 0, 0, 0 });

            this.btnMasakRoti.BackColor = System.Drawing.Color.FromArgb(215, 95, 110);
            this.btnMasakRoti.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMasakRoti.FlatAppearance.BorderSize = 0;
            this.btnMasakRoti.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMasakRoti.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnMasakRoti.ForeColor = System.Drawing.Color.White;
            this.btnMasakRoti.Location = new System.Drawing.Point(582, 35);
            this.btnMasakRoti.Size = new System.Drawing.Size(276, 34);
            this.btnMasakRoti.Text = "Proses Masak & Kurangi Stok Bahan";
            this.btnMasakRoti.UseVisualStyleBackColor = false;

            this.lblDaftarResep.AutoSize = true;
            this.lblDaftarResep.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblDaftarResep.ForeColor = System.Drawing.Color.FromArgb(185, 88, 122);
            this.lblDaftarResep.Location = new System.Drawing.Point(18, 82);
            this.lblDaftarResep.Text = "Rincian Bahan Baku pada Resep Roti Terpilih (Otomatis Dikurangi):";

            this.dgvResepRoti.AllowUserToAddRows = false;
            this.dgvResepRoti.AllowUserToDeleteRows = false;
            this.dgvResepRoti.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvResepRoti.BackgroundColor = System.Drawing.Color.White;
            this.dgvResepRoti.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvResepRoti.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            headerResep.BackColor = System.Drawing.Color.FromArgb(225, 145, 171);
            headerResep.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            headerResep.ForeColor = System.Drawing.Color.White;
            this.dgvResepRoti.ColumnHeadersDefaultCellStyle = headerResep;
            this.dgvResepRoti.ColumnHeadersHeight = 30;
            this.dgvResepRoti.EnableHeadersVisualStyles = false;
            this.dgvResepRoti.Location = new System.Drawing.Point(18, 106);
            this.dgvResepRoti.ReadOnly = true;
            this.dgvResepRoti.RowHeadersVisible = false;
            this.dgvResepRoti.RowTemplate.Height = 28;
            this.dgvResepRoti.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvResepRoti.Size = new System.Drawing.Size(840, 214);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(250, 247, 248);
            this.ClientSize = new System.Drawing.Size(931, 720);
            this.Controls.Add(this.tabAksiBaker);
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
            this.tabAksiBaker.ResumeLayout(false);
            this.tabPengajuan.ResumeLayout(false);
            this.tabPengajuan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHarga)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBerat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKuantitas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKeranjang)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRiwayat)).EndInit();
            this.tabMasakResep.ResumeLayout(false);
            this.tabMasakResep.PerformLayout();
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
        private System.Windows.Forms.TabControl tabAksiBaker;
        private System.Windows.Forms.TabPage tabPengajuan;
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
        private System.Windows.Forms.Label lblKeranjang;
        private System.Windows.Forms.DataGridView dgvKeranjang;
        private System.Windows.Forms.Label lblRiwayat;
        private System.Windows.Forms.DataGridView dgvRiwayat;
        private System.Windows.Forms.Label lblTotalEstimasi;
        private System.Windows.Forms.Button btnKirimPengajuan;
        private System.Windows.Forms.TabPage tabMasakResep;
        private System.Windows.Forms.Label lblPilihRoti;
        private System.Windows.Forms.ComboBox cmbRoti;
        private System.Windows.Forms.Label lblJumlahMasak;
        private System.Windows.Forms.NumericUpDown numJumlahMasak;
        private System.Windows.Forms.Button btnMasakRoti;
        private System.Windows.Forms.Label lblDaftarResep;
        private System.Windows.Forms.DataGridView dgvResepRoti;
    }
}