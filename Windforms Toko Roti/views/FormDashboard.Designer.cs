namespace Windforms_Toko_Roti.Views
{
    partial class FormDashboard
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDashboard));
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pnlCardPendapatan = new System.Windows.Forms.Panel();
            this.lblPendapatan = new System.Windows.Forms.Label();
            this.lblTitlePendapatan = new System.Windows.Forms.Label();
            this.pnlCardPengeluaran = new System.Windows.Forms.Panel();
            this.lblPengeluaran = new System.Windows.Forms.Label();
            this.lblTitlePengeluaran = new System.Windows.Forms.Label();
            this.pnlCardPekerja = new System.Windows.Forms.Panel();
            this.lblPekerja = new System.Windows.Forms.Label();
            this.lblTitlePekerja = new System.Windows.Forms.Label();
            this.pnlCardStok = new System.Windows.Forms.Panel();
            this.lblStokRoti = new System.Windows.Forms.Label();
            this.lblTitleStok = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTransaksi = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblTotalHadir = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblBahanMenipis = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlCardPendapatan.SuspendLayout();
            this.pnlCardPengeluaran.SuspendLayout();
            this.pnlCardPekerja.SuspendLayout();
            this.pnlCardStok.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(55)))), ((int)(((byte)(60)))));
            this.lblTitle.Location = new System.Drawing.Point(24, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(304, 35);
            this.lblTitle.TabIndex = 7;
            this.lblTitle.Text = "Dashboard Cloud Bakery";
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(145)))), ((int)(((byte)(171)))));
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(786, 20);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 36);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "Refresh Data";
            this.btnRefresh.UseVisualStyleBackColor = false;
            // 
            // pnlCardPendapatan
            // 
            this.pnlCardPendapatan.BackColor = System.Drawing.Color.White;
            this.pnlCardPendapatan.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlCardPendapatan.Controls.Add(this.lblPendapatan);
            this.pnlCardPendapatan.Controls.Add(this.lblTitlePendapatan);
            this.pnlCardPendapatan.Location = new System.Drawing.Point(340, 294);
            this.pnlCardPendapatan.Name = "pnlCardPendapatan";
            this.pnlCardPendapatan.Size = new System.Drawing.Size(210, 104);
            this.pnlCardPendapatan.TabIndex = 4;
            // 
            // lblPendapatan
            // 
            this.lblPendapatan.AutoSize = true;
            this.lblPendapatan.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblPendapatan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(88)))), ((int)(((byte)(122)))));
            this.lblPendapatan.Location = new System.Drawing.Point(14, 42);
            this.lblPendapatan.Name = "lblPendapatan";
            this.lblPendapatan.Size = new System.Drawing.Size(62, 31);
            this.lblPendapatan.TabIndex = 1;
            this.lblPendapatan.Text = "Rp 0";
            // 
            // lblTitlePendapatan
            // 
            this.lblTitlePendapatan.AutoSize = true;
            this.lblTitlePendapatan.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblTitlePendapatan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(115)))), ((int)(((byte)(122)))));
            this.lblTitlePendapatan.Location = new System.Drawing.Point(14, 16);
            this.lblTitlePendapatan.Name = "lblTitlePendapatan";
            this.lblTitlePendapatan.Size = new System.Drawing.Size(113, 20);
            this.lblTitlePendapatan.TabIndex = 2;
            this.lblTitlePendapatan.Text = "Total Penjualan";
            // 
            // pnlCardPengeluaran
            // 
            this.pnlCardPengeluaran.BackColor = System.Drawing.Color.White;
            this.pnlCardPengeluaran.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlCardPengeluaran.Controls.Add(this.lblPengeluaran);
            this.pnlCardPengeluaran.Controls.Add(this.lblTitlePengeluaran);
            this.pnlCardPengeluaran.Location = new System.Drawing.Point(655, 294);
            this.pnlCardPengeluaran.Name = "pnlCardPengeluaran";
            this.pnlCardPengeluaran.Size = new System.Drawing.Size(210, 104);
            this.pnlCardPengeluaran.TabIndex = 3;
            // 
            // lblPengeluaran
            // 
            this.lblPengeluaran.AutoSize = true;
            this.lblPengeluaran.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblPengeluaran.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(125)))), ((int)(((byte)(62)))));
            this.lblPengeluaran.Location = new System.Drawing.Point(14, 42);
            this.lblPengeluaran.Name = "lblPengeluaran";
            this.lblPengeluaran.Size = new System.Drawing.Size(62, 31);
            this.lblPengeluaran.TabIndex = 1;
            this.lblPengeluaran.Text = "Rp 0";
            // 
            // lblTitlePengeluaran
            // 
            this.lblTitlePengeluaran.AutoSize = true;
            this.lblTitlePengeluaran.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblTitlePengeluaran.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(115)))), ((int)(((byte)(122)))));
            this.lblTitlePengeluaran.Location = new System.Drawing.Point(14, 16);
            this.lblTitlePengeluaran.Name = "lblTitlePengeluaran";
            this.lblTitlePengeluaran.Size = new System.Drawing.Size(132, 20);
            this.lblTitlePengeluaran.TabIndex = 2;
            this.lblTitlePengeluaran.Text = "Total Pengeluaran";
            // 
            // pnlCardPekerja
            // 
            this.pnlCardPekerja.BackColor = System.Drawing.Color.White;
            this.pnlCardPekerja.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlCardPekerja.Controls.Add(this.lblPekerja);
            this.pnlCardPekerja.Controls.Add(this.lblTitlePekerja);
            this.pnlCardPekerja.Location = new System.Drawing.Point(32, 535);
            this.pnlCardPekerja.Name = "pnlCardPekerja";
            this.pnlCardPekerja.Size = new System.Drawing.Size(210, 104);
            this.pnlCardPekerja.TabIndex = 2;
            // 
            // lblPekerja
            // 
            this.lblPekerja.AutoSize = true;
            this.lblPekerja.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblPekerja.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(138)))), ((int)(((byte)(104)))));
            this.lblPekerja.Location = new System.Drawing.Point(14, 42);
            this.lblPekerja.Name = "lblPekerja";
            this.lblPekerja.Size = new System.Drawing.Size(27, 31);
            this.lblPekerja.TabIndex = 1;
            this.lblPekerja.Text = "0";
            // 
            // lblTitlePekerja
            // 
            this.lblTitlePekerja.AutoSize = true;
            this.lblTitlePekerja.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblTitlePekerja.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(115)))), ((int)(((byte)(122)))));
            this.lblTitlePekerja.Location = new System.Drawing.Point(14, 16);
            this.lblTitlePekerja.Name = "lblTitlePekerja";
            this.lblTitlePekerja.Size = new System.Drawing.Size(96, 20);
            this.lblTitlePekerja.TabIndex = 2;
            this.lblTitlePekerja.Text = "Total Pekerja";
            // 
            // pnlCardStok
            // 
            this.pnlCardStok.BackColor = System.Drawing.Color.White;
            this.pnlCardStok.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlCardStok.Controls.Add(this.lblStokRoti);
            this.pnlCardStok.Controls.Add(this.lblTitleStok);
            this.pnlCardStok.Location = new System.Drawing.Point(655, 413);
            this.pnlCardStok.Name = "pnlCardStok";
            this.pnlCardStok.Size = new System.Drawing.Size(210, 104);
            this.pnlCardStok.TabIndex = 1;
            this.pnlCardStok.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlCardStok_Paint);
            // 
            // lblStokRoti
            // 
            this.lblStokRoti.AutoSize = true;
            this.lblStokRoti.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblStokRoti.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(86)))), ((int)(((byte)(142)))));
            this.lblStokRoti.Location = new System.Drawing.Point(14, 42);
            this.lblStokRoti.Name = "lblStokRoti";
            this.lblStokRoti.Size = new System.Drawing.Size(27, 31);
            this.lblStokRoti.TabIndex = 1;
            this.lblStokRoti.Text = "0";
            // 
            // lblTitleStok
            // 
            this.lblTitleStok.AutoSize = true;
            this.lblTitleStok.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblTitleStok.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(115)))), ((int)(((byte)(122)))));
            this.lblTitleStok.Location = new System.Drawing.Point(14, 16);
            this.lblTitleStok.Name = "lblTitleStok";
            this.lblTitleStok.Size = new System.Drawing.Size(124, 20);
            this.lblTitleStok.TabIndex = 2;
            this.lblTitleStok.Text = "Stok Display Roti";
            this.lblTitleStok.Click += new System.EventHandler(this.lblTitleStok_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.lblTransaksi);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Location = new System.Drawing.Point(32, 294);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(210, 104);
            this.panel1.TabIndex = 8;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // lblTransaksi
            // 
            this.lblTransaksi.AutoSize = true;
            this.lblTransaksi.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblTransaksi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(88)))), ((int)(((byte)(122)))));
            this.lblTransaksi.Location = new System.Drawing.Point(14, 42);
            this.lblTransaksi.Name = "lblTransaksi";
            this.lblTransaksi.Size = new System.Drawing.Size(27, 31);
            this.lblTransaksi.TabIndex = 1;
            this.lblTransaksi.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(115)))), ((int)(((byte)(122)))));
            this.label3.Location = new System.Drawing.Point(14, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Transaksi";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.lblTotalHadir);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Location = new System.Drawing.Point(32, 413);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(210, 104);
            this.panel2.TabIndex = 9;
            // 
            // lblTotalHadir
            // 
            this.lblTotalHadir.AutoSize = true;
            this.lblTotalHadir.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalHadir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(125)))), ((int)(((byte)(62)))));
            this.lblTotalHadir.Location = new System.Drawing.Point(14, 42);
            this.lblTotalHadir.Name = "lblTotalHadir";
            this.lblTotalHadir.Size = new System.Drawing.Size(33, 31);
            this.lblTotalHadir.TabIndex = 1;
            this.lblTotalHadir.Text = " 0";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(115)))), ((int)(((byte)(122)))));
            this.label6.Location = new System.Drawing.Point(16, 22);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(138, 20);
            this.label6.TabIndex = 2;
            this.label6.Text = "Total Hadir Hari Ini";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel3.Controls.Add(this.lblBahanMenipis);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Location = new System.Drawing.Point(340, 413);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(210, 104);
            this.panel3.TabIndex = 10;
            // 
            // lblBahanMenipis
            // 
            this.lblBahanMenipis.AutoSize = true;
            this.lblBahanMenipis.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblBahanMenipis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(138)))), ((int)(((byte)(104)))));
            this.lblBahanMenipis.Location = new System.Drawing.Point(14, 42);
            this.lblBahanMenipis.Name = "lblBahanMenipis";
            this.lblBahanMenipis.Size = new System.Drawing.Size(27, 31);
            this.lblBahanMenipis.TabIndex = 1;
            this.lblBahanMenipis.Text = "0";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(115)))), ((int)(((byte)(122)))));
            this.label9.Location = new System.Drawing.Point(16, 22);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(110, 20);
            this.label9.TabIndex = 2;
            this.label9.Text = "Bahan Menipis";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(553, 61);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(211, 216);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 12;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(27, 109);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(383, 29);
            this.label1.TabIndex = 13;
            this.label1.Text = "Halo Admin! Selamat Datang..";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(28, 156);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(211, 20);
            this.label2.TabIndex = 14;
            this.label2.Text = "Senang Melihatmu Hari Ini!";
            this.label2.Click += new System.EventHandler(this.label2_Click_1);
            // 
            // FormDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(930, 650);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.pnlCardStok);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlCardPekerja);
            this.Controls.Add(this.pnlCardPengeluaran);
            this.Controls.Add(this.pnlCardPendapatan);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormDashboard";
            this.Text = "Dashboard Owner";
            this.pnlCardPendapatan.ResumeLayout(false);
            this.pnlCardPendapatan.PerformLayout();
            this.pnlCardPengeluaran.ResumeLayout(false);
            this.pnlCardPengeluaran.PerformLayout();
            this.pnlCardPekerja.ResumeLayout(false);
            this.pnlCardPekerja.PerformLayout();
            this.pnlCardStok.ResumeLayout(false);
            this.pnlCardStok.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnRefresh;

        private System.Windows.Forms.Panel pnlCardPendapatan;
        private System.Windows.Forms.Label lblTitlePendapatan;
        private System.Windows.Forms.Label lblPendapatan;

        private System.Windows.Forms.Panel pnlCardPengeluaran;
        private System.Windows.Forms.Label lblTitlePengeluaran;
        private System.Windows.Forms.Label lblPengeluaran;

        private System.Windows.Forms.Panel pnlCardPekerja;
        private System.Windows.Forms.Label lblTitlePekerja;
        private System.Windows.Forms.Label lblPekerja;

        private System.Windows.Forms.Panel pnlCardStok;
        private System.Windows.Forms.Label lblTitleStok;
        private System.Windows.Forms.Label lblStokRoti;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTransaksi;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblTotalHadir;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblBahanMenipis;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}