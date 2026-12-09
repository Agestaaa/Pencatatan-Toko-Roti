using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Windforms_Toko_Roti.Controllers;
using Windforms_Toko_Roti.Models;

namespace Windforms_Toko_Roti.Views
{
    public partial class FormPenjualanKaryawan : Form
    {
        private readonly PenjualanController _controller = new PenjualanController();
        private readonly CultureInfo _cultureId = new CultureInfo("id-ID");
        private List<DisplayRoti> _listRoti = new List<DisplayRoti>();
        private bool _sedangMemuat = false;

        // Daftar roti yang akan dijual (hanya di memori; baru masuk database saat Simpan).
        // Keluar dari halaman = form dibuang = daftar ikut hilang (otomatis batal).
        private readonly DataTable _daftar = new DataTable();

        public FormPenjualanKaryawan()
        {
            InitializeComponent();

            _daftar.Columns.Add("IdDisplay", typeof(int));
            _daftar.Columns.Add("Nama Roti", typeof(string));
            _daftar.Columns.Add("Jumlah", typeof(int));
            _daftar.Columns.Add("Harga Satuan", typeof(decimal));
            _daftar.Columns.Add("Subtotal", typeof(decimal));

            TerapkanTemaTabel(dgvPenjualan);

            this.Load += FormPenjualanKaryawan_Load;
            cmbRoti.SelectedIndexChanged += cmbRoti_SelectedIndexChanged;
            numJumlah.ValueChanged += numJumlah_ValueChanged;
            btnTambah.Click += btnTambah_Click;
            btnReset.Click += btnReset_Click;
            btnSimpan.Click += btnSimpan_Click;
            btnBatal.Click += btnBatal_Click;
        }

        private void FormPenjualanKaryawan_Load(object sender, EventArgs e)
        {
            MuatRoti();
            MuatDataTabel();
        }

        // Mengisi ComboBox roti (tanpa mengubah pilihan yang sedang aktif bila ada)
        private void MuatRoti()
        {
            int idTerpilih = cmbRoti.SelectedValue is int ? (int)cmbRoti.SelectedValue : 0;

            _sedangMemuat = true;
            _listRoti = _controller.GetDaftarRoti();
            cmbRoti.DataSource = null;
            cmbRoti.DisplayMember = "NamaRoti";
            cmbRoti.ValueMember = "IdDisplay";
            cmbRoti.DataSource = _listRoti;

            if (idTerpilih != 0) cmbRoti.SelectedValue = idTerpilih;
            _sedangMemuat = false;

            PerbaruiInfoRoti();
        }

        private void MuatDataTabel()
        {
            dgvPenjualan.DataSource = _daftar;

            if (dgvPenjualan.Columns["IdDisplay"] != null)
                dgvPenjualan.Columns["IdDisplay"].Visible = false;

            if (dgvPenjualan.Columns["Harga Satuan"] != null)
                dgvPenjualan.Columns["Harga Satuan"].DefaultCellStyle.Format = "N0";
            if (dgvPenjualan.Columns["Subtotal"] != null)
                dgvPenjualan.Columns["Subtotal"].DefaultCellStyle.Format = "N0";
        }

        private DisplayRoti GetRotiTerpilih()
        {
            return cmbRoti.SelectedItem as DisplayRoti;
        }

        // Update harga, stok, batas jumlah, dan total sesuai roti yang dipilih
        private void PerbaruiInfoRoti()
        {
            var roti = GetRotiTerpilih();

            if (roti == null)
            {
                txtHarga.Text = "-";
                txtStok.Text = "-";
                numJumlah.Maximum = 1;
                numJumlah.Value = 1;
                PerbaruiTotal();
                return;
            }

            // Sisa stok = stok display dikurangi jumlah roti ini yang sudah ada di daftar
            int sisaStok = Math.Max(0, roti.Stok - JumlahDiDaftar(roti.IdDisplay));

            txtHarga.Text = roti.Harga.ToString("C0", _cultureId);
            txtStok.Text = sisaStok.ToString();

            // Jumlah tidak boleh melebihi sisa stok
            decimal maks = Math.Max(1, sisaStok);
            numJumlah.Maximum = maks;
            if (numJumlah.Value > maks) numJumlah.Value = maks;

            PerbaruiTotal();
        }

        private DataRow CariBaris(int idDisplay)
        {
            foreach (DataRow r in _daftar.Rows)
            {
                if ((int)r["IdDisplay"] == idDisplay) return r;
            }
            return null;
        }

        private int JumlahDiDaftar(int idDisplay)
        {
            var r = CariBaris(idDisplay);
            return r == null ? 0 : (int)r["Jumlah"];
        }

        private void PerbaruiTotal()
        {
            var roti = GetRotiTerpilih();
            decimal total = roti != null ? roti.Harga * numJumlah.Value : 0;
            lblTotal.Text = "Total: " + total.ToString("C0", _cultureId);
        }

        private void ResetForm()
        {
            if (cmbRoti.Items.Count > 0) cmbRoti.SelectedIndex = 0;
            numJumlah.Value = 1;
            PerbaruiInfoRoti();
        }

        private void cmbRoti_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_sedangMemuat) return;
            PerbaruiInfoRoti();
        }

        private void numJumlah_ValueChanged(object sender, EventArgs e)
        {
            PerbaruiTotal();
        }

        // Tambah ke daftar (belum menyentuh database)
        private void btnTambah_Click(object sender, EventArgs e)
        {
            try
            {
                var roti = GetRotiTerpilih();
                if (roti == null)
                {
                    MessageBox.Show("Pilih roti yang akan dijual terlebih dahulu.");
                    return;
                }

                // Validasi jumlah lewat model Penjualan
                var item = new Penjualan
                {
                    IdDisplay = roti.IdDisplay,
                    Jumlah = (int)numJumlah.Value
                };

                int sudahAda = JumlahDiDaftar(roti.IdDisplay);
                if (sudahAda + item.Jumlah > roti.Stok)
                {
                    MessageBox.Show($"Stok {roti.NamaRoti} tidak cukup! Stok: {roti.Stok}, sudah ada di daftar: {sudahAda}.");
                    return;
                }

                // Roti yang sama digabung ke baris yang sudah ada
                var baris = CariBaris(roti.IdDisplay);
                if (baris != null)
                {
                    baris["Jumlah"] = sudahAda + item.Jumlah;
                    baris["Subtotal"] = (sudahAda + item.Jumlah) * roti.Harga;
                }
                else
                {
                    _daftar.Rows.Add(roti.IdDisplay, roti.NamaRoti, item.Jumlah, roti.Harga, item.Jumlah * roti.Harga);
                }

                numJumlah.Value = 1;
                PerbaruiInfoRoti();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal: " + ex.Message);
            }
        }

        // Simpan: buat 1 data penjualan + semua detail dari daftar
        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (_daftar.Rows.Count == 0)
            {
                MessageBox.Show("Tambahkan minimal satu roti ke daftar penjualan terlebih dahulu.");
                return;
            }

            try
            {
                var items = new List<Penjualan>();
                foreach (DataRow r in _daftar.Rows)
                {
                    items.Add(new Penjualan
                    {
                        IdDisplay = (int)r["IdDisplay"],
                        Jumlah = (int)r["Jumlah"]
                    });
                }

                _controller.SimpanPenjualan(items);
                MessageBox.Show("Penjualan berhasil disimpan dan stok display diperbarui!");

                // Muat ulang halaman: daftar kosong lagi
                KosongkanHalaman();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan: " + ex.Message);
                // Daftar tetap ada supaya bisa disesuaikan; stok mungkin sudah berubah, segarkan
                MuatRoti();
            }
        }

        // Batal: kosongkan daftar & kembali ke tampilan awal
        private void btnBatal_Click(object sender, EventArgs e)
        {
            if (_daftar.Rows.Count > 0)
            {
                var jawab = MessageBox.Show(
                    "Batalkan penjualan ini? Semua roti di daftar akan dihapus.",
                    "Konfirmasi Batal", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (jawab != DialogResult.Yes) return;
            }

            KosongkanHalaman();
        }

        private void KosongkanHalaman()
        {
            _daftar.Rows.Clear();
            ResetForm();
            MuatRoti();
            MuatDataTabel();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void TerapkanTemaTabel(DataGridView dgv)
        {
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.GridColor = Color.FromArgb(242, 234, 238);
            dgv.ColumnHeadersHeight = 32;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.RowTemplate.Height = 28;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(225, 145, 171);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(65, 55, 60);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgv.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(248, 224, 232);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(65, 55, 60);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(253, 246, 249);
        }
    }
}