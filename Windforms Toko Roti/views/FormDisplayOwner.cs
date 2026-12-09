using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using Windforms_Toko_Roti.Controllers;
using Windforms_Toko_Roti.Models;

namespace Windforms_Toko_Roti.Views
{
    public partial class FormDisplayOwner : Form
    {
        private readonly DisplayController _controller = new DisplayController();
        private readonly CultureInfo _cultureId = new CultureInfo("id-ID");

        public FormDisplayOwner()
        {
            InitializeComponent();
            btnRefresh.BringToFront();
            this.Load += FormDisplayOwner_Load;
            this.FormClosed += (s, e) => BersihkanKontrolDisplay();
            btnRefresh.Click += btnRefresh_Click;
            flowLayoutPanel2.SizeChanged += flowLayoutPanel2_SizeChanged;
        }

        private void FormDisplayOwner_Load(object sender, EventArgs e)
        {
            MuatDataDisplay();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            MuatDataDisplay();
        }

        private void flowLayoutPanel2_SizeChanged(object sender, EventArgs e)
        {
            RatakanTengahFlowLayout();
        }

        private void RatakanTengahFlowLayout()
        {
            if (flowLayoutPanel2.ClientSize.Width <= 0) return;

            int lebarKartu = 150;
            int marginHorizontal = 10; // kiri 10 + kanan 10
            int lebarSlot = lebarKartu + (marginHorizontal * 2);

            int jumlahKolom = Math.Max(1, flowLayoutPanel2.ClientSize.Width / lebarSlot);
            int lebarTerpakai = jumlahKolom * lebarSlot;
            int sisaRuang = Math.Max(0, flowLayoutPanel2.ClientSize.Width - lebarTerpakai);
            int paddingKiri = sisaRuang / 2;

            flowLayoutPanel2.Padding = new Padding(paddingKiri, 10, 0, 10);
        }

        private void BersihkanKontrolDisplay()
        {
            foreach (Control ctrl in flowLayoutPanel2.Controls)
            {
                foreach (Control child in ctrl.Controls)
                {
                    if (child is PictureBox pb && pb.Image != null)
                    {
                        pb.Image.Dispose();
                        pb.Image = null;
                    }
                    child.Dispose();
                }
                ctrl.Dispose();
            }
            flowLayoutPanel2.Controls.Clear();
        }

        private Image MuatGambarAman(string pathFoto, int? maxUkuran = null)
        {
            if (string.IsNullOrWhiteSpace(pathFoto))
                return null;

            string fullPath = Path.IsPathRooted(pathFoto)
                ? pathFoto
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, pathFoto);

            if (!File.Exists(fullPath))
                return null;

            byte[] bytes = File.ReadAllBytes(fullPath);
            using (var ms = new MemoryStream(bytes))
            using (var imgAsli = Image.FromStream(ms))
            {
                if (!maxUkuran.HasValue)
                {
                    return new Bitmap(imgAsli);
                }

                int batas = maxUkuran.Value;
                if (imgAsli.Width <= batas && imgAsli.Height <= batas)
                {
                    return new Bitmap(imgAsli);
                }

                double rasio = Math.Min((double)batas / imgAsli.Width, (double)batas / imgAsli.Height);
                int lebarBaru = Math.Max(1, (int)Math.Round(imgAsli.Width * rasio));
                int tinggiBaru = Math.Max(1, (int)Math.Round(imgAsli.Height * rasio));

                return new Bitmap(imgAsli, lebarBaru, tinggiBaru);
            }
        }

        public void MuatDataDisplay()
        {
            try
            {
                flowLayoutPanel2.SuspendLayout();
                BersihkanKontrolDisplay();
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
                    flowLayoutPanel2.Controls.Add(lblKosong);
                }
                else
                {
                    foreach (var roti in daftarRoti)
                    {
                        flowLayoutPanel2.Controls.Add(BuatKartuRoti(roti));
                    }
                }

                flowLayoutPanel2.ResumeLayout(true);
                flowLayoutPanel2.PerformLayout();
            }
            catch (Exception ex)
            {
                flowLayoutPanel2.ResumeLayout(true);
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
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = MuatGambarAman(roti.Foto, maxUkuran: 180)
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
                Text = string.Format(_cultureId, "Rp. {0:N0}", roti.Harga),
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

        private void flowLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}