using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Windforms_Toko_Roti.Controllers;
using Windforms_Toko_Roti.Models;

namespace Windforms_Toko_Roti.Views
{
    public partial class FormDisplayKasir : Form
    {
        private readonly DisplayController _controller = new DisplayController();

        public FormDisplayKasir()
        {
            InitializeComponent();
            btnRefresh.BringToFront();
            this.Load += FormDisplayKasir_Load;
            btnRefresh.Click += btnRefresh_Click;
            flowLayoutPanelKasir.SizeChanged += flowLayoutPanelKasir_SizeChanged;
        }

        private void FormDisplayKasir_Load(object sender, EventArgs e)
        {
            MuatDataDisplay();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            MuatDataDisplay();
        }

        private void flowLayoutPanelKasir_SizeChanged(object sender, EventArgs e)
        {
            RatakanTengahFlowLayout();
        }

        private void RatakanTengahFlowLayout()
        {
            if (flowLayoutPanelKasir.ClientSize.Width <= 0) return;

            int lebarKartu = 150;
            int marginHorizontal = 10; // kiri 10 + kanan 10
            int lebarSlot = lebarKartu + (marginHorizontal * 2);

            int jumlahKolom = Math.Max(1, flowLayoutPanelKasir.ClientSize.Width / lebarSlot);
            int lebarTerpakai = jumlahKolom * lebarSlot;
            int sisaRuang = Math.Max(0, flowLayoutPanelKasir.ClientSize.Width - lebarTerpakai);
            int paddingKiri = sisaRuang / 2;

            flowLayoutPanelKasir.Padding = new Padding(paddingKiri, 10, 0, 10);
        }

        public void MuatDataDisplay()
        {
            try
            {
                flowLayoutPanelKasir.SuspendLayout();
                flowLayoutPanelKasir.Controls.Clear();
                RatakanTengahFlowLayout();

                List<DisplayRoti> daftarRoti = _controller.GetAllDisplay();

                if (daftarRoti.Count == 0)
                {
                    Label lblKosong = new Label
                    {
                        Text = "Belum ada data roti di etalase.",
                        Font = new Font("Segoe UI", 10F, FontStyle.Italic),
                        ForeColor = Color.DimGray,
                        AutoSize = true,
                        Margin = new Padding(10)
                    };
                    flowLayoutPanelKasir.Controls.Add(lblKosong);
                }
                else
                {
                    foreach (var roti in daftarRoti)
                    {
                        flowLayoutPanelKasir.Controls.Add(BuatKartuRoti(roti));
                    }
                }

                flowLayoutPanelKasir.ResumeLayout(true);
                flowLayoutPanelKasir.PerformLayout();
            }
            catch (Exception ex)
            {
                flowLayoutPanelKasir.ResumeLayout(true);
                MessageBox.Show("Gagal memuat data display: " + ex.Message, "Error Database",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel BuatKartuRoti(DisplayRoti roti)
        {
            Panel card = new Panel
            {
                BackColor = Color.FromArgb(237, 236, 214),
                Size = new Size(150, 235),
                Margin = new Padding(10)
            };

            PictureBox pic = new PictureBox
            {
                BackColor = Color.FromArgb(248, 247, 236),
                Location = new Point(31, 14),
                Size = new Size(87, 92),
                SizeMode = PictureBoxSizeMode.Zoom
            };

            Label lblNama = new Label
            {
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 45, 45),
                Location = new Point(8, 114),
                Size = new Size(134, 24),
                Text = roti.NamaRoti,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblHarga = new Label
            {
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(75, 70, 70),
                Location = new Point(8, 142),
                Size = new Size(134, 22),
                Text = string.Format(new CultureInfo("id-ID"), "Rp. {0:N0}", roti.Harga),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblDesc = new Label
            {
                Font = new Font("Segoe UI", 8F, FontStyle.Italic),
                ForeColor = Color.DimGray,
                Location = new Point(8, 166),
                Size = new Size(134, 32),
                Text = roti.Deskripsi,
                TextAlign = ContentAlignment.TopCenter
            };

            Label lblStok = new Label
            {
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = roti.Stok <= 10 ? Color.Crimson : Color.MediumVioletRed,
                Location = new Point(8, 202),
                Size = new Size(134, 24),
                Text = roti.Stok.ToString(),
                TextAlign = ContentAlignment.MiddleCenter
            };

            card.Controls.Add(pic);
            card.Controls.Add(lblNama);
            card.Controls.Add(lblHarga);
            card.Controls.Add(lblDesc);
            card.Controls.Add(lblStok);

            return card;
        }
    }
}