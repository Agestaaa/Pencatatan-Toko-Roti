using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Windforms_Toko_Roti.Controllers;
using Windforms_Toko_Roti.Models;

namespace Windforms_Toko_Roti.Views
{
    public partial class FormDisplayRestoker : Form
    {
        private readonly DisplayController _controller = new DisplayController();
        private int? _selectedIdDisplay = null;

        public FormDisplayRestoker()
        {
            InitializeComponent();

            this.Load += (s, e) => MuatDataDisplay();
            btnRefresh.Click += (s, e) => MuatDataDisplay();
            btnTambah.Click += btnTambah_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnBersihkan.Click += (s, e) => ResetFormInput();
        }

        public void MuatDataDisplay()
        {
            try
            {
                flowLayoutPanelDisplay.SuspendLayout();
                flowLayoutPanelDisplay.Controls.Clear();

                List<DisplayRoti> daftarRoti = _controller.GetAllDisplay();

                if (daftarRoti.Count == 0)
                {
                    Label lblKosong = new Label
                    {
                        Text = "Belum ada data roti di display. Silakan tambah di panel kiri.",
                        Font = new Font("Segoe UI", 10F, FontStyle.Italic),
                        ForeColor = Color.DimGray,
                        AutoSize = true,
                        Margin = new Padding(10)
                    };
                    flowLayoutPanelDisplay.Controls.Add(lblKosong);
                }
                else
                {
                    foreach (var roti in daftarRoti)
                    {
                        flowLayoutPanelDisplay.Controls.Add(BuatKartuRoti(roti));
                    }
                }

                flowLayoutPanelDisplay.ResumeLayout(true);
                flowLayoutPanelDisplay.PerformLayout();
            }
            catch (Exception ex)
            {
                flowLayoutPanelDisplay.ResumeLayout(true);
                MessageBox.Show("Gagal memuat data display: " + ex.Message, "Error Database",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PilihRoti(DisplayRoti roti)
        {
            _selectedIdDisplay = roti.IdDisplay;
            txtNamaRoti.Text = roti.NamaRoti;
            txtHarga.Text = roti.Harga.ToString("0.##", CultureInfo.InvariantCulture);
            txtDeskripsi.Text = roti.Deskripsi;
            txtStok.Text = roti.Stok.ToString();

            btnUpdate.Enabled = true;
            lblInfoPilihan.Text = $"Mode Edit: ID #{roti.IdDisplay} ({roti.NamaRoti})";
            lblInfoPilihan.ForeColor = Color.FromArgb(72, 130, 180);

            MuatDataDisplay();
        }

        private void ResetFormInput()
        {
            _selectedIdDisplay = null;
            txtNamaRoti.Clear();
            txtHarga.Clear();
            txtDeskripsi.Clear();
            txtStok.Clear();

            btnUpdate.Enabled = false;
            lblInfoPilihan.Text = "Mode: Tambah Roti Baru ke Display";
            lblInfoPilihan.ForeColor = Color.DimGray;
            txtNamaRoti.Focus();

            MuatDataDisplay();
        }

        private bool CobaAmbilInput(out decimal harga, out int stok)
        {
            harga = 0;
            stok = 0;

            if (string.IsNullOrWhiteSpace(txtNamaRoti.Text))
            {
                MessageBox.Show("Nama roti tidak boleh kosong.", "Validasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNamaRoti.Focus();
                return false;
            }

            if (!decimal.TryParse(txtHarga.Text.Trim(), NumberStyles.Any, new CultureInfo("id-ID"), out harga) || harga <= 0)
            {
                MessageBox.Show("Harga harus berupa angka lebih dari 0.", "Validasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHarga.Focus();
                return false;
            }

            if (!int.TryParse(txtStok.Text.Trim(), NumberStyles.Integer, new CultureInfo("id-ID"), out stok) || stok < 0)
            {
                MessageBox.Show("Stok harus berupa angka bulat minimal 0.", "Validasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStok.Focus();
                return false;
            }

            return true;
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            if (!CobaAmbilInput(out decimal harga, out int stok)) return;

            try
            {
                DisplayRoti baru = new DisplayRoti
                {
                    NamaRoti = txtNamaRoti.Text.Trim(),
                    Deskripsi = string.IsNullOrWhiteSpace(txtDeskripsi.Text) ? "-" : txtDeskripsi.Text.Trim(),
                    Harga = harga,
                    Stok = stok
                };

                _controller.TambahDisplay(baru);

                MessageBox.Show("Data roti berhasil ditambahkan ke display.", "Sukses",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                _selectedIdDisplay = null;
                txtNamaRoti.Clear();
                txtHarga.Clear();
                txtDeskripsi.Clear();
                txtStok.Clear();
                btnUpdate.Enabled = false;
                lblInfoPilihan.Text = "Mode: Tambah Roti Baru ke Display";
                lblInfoPilihan.ForeColor = Color.DimGray;

                MuatDataDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menambah data display: " + ex.Message, "Error Database",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedIdDisplay == null)
            {
                MessageBox.Show("Pilih salah satu kartu roti terlebih dahulu untuk diupdate.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!CobaAmbilInput(out decimal harga, out int stok)) return;

            try
            {
                DisplayRoti dataUpdate = new DisplayRoti
                {
                    IdDisplay = _selectedIdDisplay.Value,
                    NamaRoti = txtNamaRoti.Text.Trim(),
                    Deskripsi = string.IsNullOrWhiteSpace(txtDeskripsi.Text) ? "-" : txtDeskripsi.Text.Trim(),
                    Harga = harga,
                    Stok = stok
                };

                _controller.UbahDisplay(dataUpdate);

                MessageBox.Show("Data display berhasil diperbarui.", "Sukses",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                _selectedIdDisplay = null;
                txtNamaRoti.Clear();
                txtHarga.Clear();
                txtDeskripsi.Clear();
                txtStok.Clear();
                btnUpdate.Enabled = false;
                lblInfoPilihan.Text = "Mode: Tambah Roti Baru ke Display";
                lblInfoPilihan.ForeColor = Color.DimGray;

                MuatDataDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengupdate data display: " + ex.Message, "Error Database",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel BuatKartuRoti(DisplayRoti roti)
        {
            bool sedangDipilih = _selectedIdDisplay.HasValue && _selectedIdDisplay.Value == roti.IdDisplay;

            Panel card = new Panel
            {
                BackColor = sedangDipilih ? Color.FromArgb(255, 232, 240) : Color.FromArgb(237, 236, 214),
                Size = new Size(150, 235),
                Margin = new Padding(10),
                Cursor = Cursors.Hand
            };

            PictureBox pic = new PictureBox
            {
                BackColor = Color.FromArgb(248, 247, 236),
                Location = new Point(31, 14),
                Size = new Size(87, 92),
                SizeMode = PictureBoxSizeMode.CenterImage,
                Cursor = Cursors.Hand
            };

            Label lblNama = new Label
            {
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 45, 45),
                Location = new Point(8, 114),
                Size = new Size(134, 24),
                Text = roti.NamaRoti,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };

            Label lblHarga = new Label
            {
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(75, 70, 70),
                Location = new Point(8, 142),
                Size = new Size(134, 22),
                Text = string.Format(new CultureInfo("id-ID"), "Rp. {0:N0}", roti.Harga),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };

            Label lblDesc = new Label
            {
                Font = new Font("Segoe UI", 8F, FontStyle.Italic),
                ForeColor = Color.DimGray,
                Location = new Point(8, 166),
                Size = new Size(134, 32),
                Text = roti.Deskripsi,
                TextAlign = ContentAlignment.TopCenter,
                Cursor = Cursors.Hand
            };

            Label lblStok = new Label
            {
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = roti.Stok <= 10 ? Color.Crimson : Color.MediumVioletRed,
                Location = new Point(8, 202),
                Size = new Size(134, 24),
                Text = roti.Stok.ToString(),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };

            EventHandler pilihHandler = (s, e) => PilihRoti(roti);
            card.Click += pilihHandler;
            pic.Click += pilihHandler;
            lblNama.Click += pilihHandler;
            lblHarga.Click += pilihHandler;
            lblDesc.Click += pilihHandler;
            lblStok.Click += pilihHandler;

            card.Controls.Add(pic);
            card.Controls.Add(lblNama);
            card.Controls.Add(lblHarga);
            card.Controls.Add(lblDesc);
            card.Controls.Add(lblStok);

            return card;
        }
    }
}