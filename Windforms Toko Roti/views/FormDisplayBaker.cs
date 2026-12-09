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
    public partial class FormDisplayBaker : Form
    {
        private readonly DisplayController _controller = new DisplayController();
        private readonly CultureInfo _cultureId = new CultureInfo("id-ID");

        public FormDisplayBaker()
        {
            InitializeComponent();

            this.Load += (s, e) => MuatDataDisplay();
            this.FormClosed += (s, e) => BersihkanKontrolDisplay();

            btnRefresh.Click += (s, e) => MuatDataDisplay();
            flowLayoutPanelKasir.Resize += flowLayoutPanelKasir_Resize;
        }

        private void BersihkanKontrolDisplay()
        {
            foreach (Control ctrl in flowLayoutPanelKasir.Controls)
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
            flowLayoutPanelKasir.Controls.Clear();
        }

        public void MuatDataDisplay()
        {
            try
            {
                flowLayoutPanelKasir.SuspendLayout();
                BersihkanKontrolDisplay();

                List<DisplayRoti> daftarRoti = _controller.GetAllDisplay();

                if (daftarRoti.Count == 0)
                {
                    Label lblKosong = new Label
                    {
                        Text = "Belum ada roti di display saat ini.",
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
                flowLayoutPanelKasir_Resize(null, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                flowLayoutPanelKasir.ResumeLayout(true);
                MessageBox.Show("Gagal memuat data display: " + ex.Message, "Error Database",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void flowLayoutPanelKasir_Resize(object sender, EventArgs e)
        {
            int jumlahKolom = 3;
            int lebarScrollbar = flowLayoutPanelKasir.VerticalScroll.Visible
                ? SystemInformation.VerticalScrollBarWidth
                : 4;
            int lebarTersedia = flowLayoutPanelKasir.ClientSize.Width
                - flowLayoutPanelKasir.Padding.Horizontal
                - lebarScrollbar;

            if (lebarTersedia <= 0) return;

            int marginHorizontal = 8;
            int lebarKartu = (lebarTersedia / jumlahKolom) - (marginHorizontal * 2);
            if (lebarKartu < 120) return;

            flowLayoutPanelKasir.SuspendLayout();
            foreach (Control ctrl in flowLayoutPanelKasir.Controls)
            {
                if (ctrl is Panel card)
                {
                    card.SuspendLayout();
                    card.Margin = new Padding(marginHorizontal, 10, marginHorizontal, 10);
                    card.Width = lebarKartu;

                    foreach (Control child in card.Controls)
                    {
                        if (child is PictureBox pb)
                        {
                            pb.Left = (card.Width - pb.Width) / 2;
                        }
                        else if (child is Label lbl)
                        {
                            lbl.Left = 8;
                            lbl.Width = Math.Max(10, card.Width - 16);
                        }
                    }
                    card.ResumeLayout(false);
                }
            }
            flowLayoutPanelKasir.ResumeLayout(true);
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
                    return new Bitmap(imgAsli);

                int batas = maxUkuran.Value;
                if (imgAsli.Width <= batas && imgAsli.Height <= batas)
                    return new Bitmap(imgAsli);

                double rasio = Math.Min((double)batas / imgAsli.Width, (double)batas / imgAsli.Height);
                int lebarBaru = Math.Max(1, (int)Math.Round(imgAsli.Width * rasio));
                int tinggiBaru = Math.Max(1, (int)Math.Round(imgAsli.Height * rasio));

                return new Bitmap(imgAsli, lebarBaru, tinggiBaru);
            }
        }

        private Panel BuatKartuRoti(DisplayRoti roti)
        {
            Panel card = new Panel
            {
                BackColor = Color.FromArgb(237, 236, 214),
                Size = new Size(150, 235),
                Margin = new Padding(8, 10, 8, 10)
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
    }
}