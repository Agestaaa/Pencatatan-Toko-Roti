using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Windforms_Toko_Roti.Controllers;
using Windforms_Toko_Roti.Models;

namespace Windforms_Toko_Roti.Views
{
    public partial class StokBaker : Form
    {
        private readonly StokController _controller = new StokController();
        private List<StokBahanBaku> _daftarStok = new List<StokBahanBaku>();
        private readonly List<ItemPengajuanBaker> _keranjang = new List<ItemPengajuanBaker>();
        private List<ResepBahan> _resepAktif = new List<ResepBahan>();

        public StokBaker()
        {
            InitializeComponent();

            this.Load += StokBaker_Load;
            btnRefresh.Click += (s, e) => MuatSemuaData();
            txtCariBahan.TextChanged += (s, e) => TampilkanTabelStok();
            dgvStokBahan.CellClick += dgvStokBahan_CellClick;
            dgvStokBahan.CellFormatting += dgvStokBahan_CellFormatting;

            cmbBahan.SelectedIndexChanged += cmbBahan_SelectedIndexChanged;
            btnTambah.Click += btnTambah_Click;
            btnHapus.Click += btnHapus_Click;
            btnKirimPengajuan.Click += btnKirimPengajuan_Click;
            dgvRiwayat.CellFormatting += dgvRiwayat_CellFormatting;

            cmbRoti.SelectedIndexChanged += (s, e) => MuatPreviewResep();
            numJumlahMasak.ValueChanged += (s, e) => TampilkanTabelResep();
            btnMasakRoti.Click += btnMasakRoti_Click;
            dgvResepRoti.CellFormatting += dgvResepRoti_CellFormatting;
        }

        private void StokBaker_Load(object sender, EventArgs e)
        {
            MuatSemuaData();
            RefreshTabelKeranjang();
        }

        private void MuatSemuaData()
        {
            try
            {
                _daftarStok = _controller.GetAllStok();
                TampilkanTabelStok();

                cmbBahan.DisplayMember = "NamaBahan";
                cmbBahan.ValueMember = "IdStokBahanBaku";
                cmbBahan.DataSource = new List<StokBahanBaku>(_daftarStok);

                var daftarRoti = _controller.GetDaftarRoti();
                cmbRoti.DisplayMember = "NamaRoti";
                cmbRoti.ValueMember = "IdDisplay";
                cmbRoti.DataSource = daftarRoti;

                MuatRiwayatPengajuan();
                MuatPreviewResep();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message,
                    "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TampilkanTabelStok()
        {
            string keyword = txtCariBahan.Text.Trim().ToLower();
            var filtered = _daftarStok
                .Where(x => string.IsNullOrEmpty(keyword) || x.NamaBahan.ToLower().Contains(keyword))
                .ToList();

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("Nama Bahan Baku");
            dt.Columns.Add("Sisa Stok", typeof(int));
            dt.Columns.Add("Satuan");
            dt.Columns.Add("Harga Satuan");
            dt.Columns.Add("Kelipatan");
            dt.Columns.Add("Status");

            foreach (var item in filtered)
            {
                dt.Rows.Add(
                    item.IdStokBahanBaku,
                    item.NamaBahan,
                    item.Kuantitas,
                    item.NamaSatuan,
                    string.Format(new CultureInfo("id-ID"), "Rp {0:N0}", item.HargaSatuan),
                    item.Kelipatan,
                    item.StatusStok
                );
            }

            dgvStokBahan.DataSource = dt;
            if (dgvStokBahan.Columns["ID"] != null)
                dgvStokBahan.Columns["ID"].FillWeight = 35;
        }

        private void dgvStokBahan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvStokBahan.Rows[e.RowIndex].Cells["ID"].Value != null)
            {
                int idTerpilih = Convert.ToInt32(dgvStokBahan.Rows[e.RowIndex].Cells["ID"].Value);
                cmbBahan.SelectedValue = idTerpilih;
            }
        }

        private void MuatPreviewResep()
        {
            var roti = cmbRoti.SelectedItem as MenuRoti;
            if (roti == null) return;

            _resepAktif = _controller.GetResepByDisplay(roti.IdDisplay);
            TampilkanTabelResep();
        }

        private void TampilkanTabelResep()
        {
            int jumlahMasak = Convert.ToInt32(numJumlahMasak.Value);

            DataTable dt = new DataTable();
            dt.Columns.Add("ID Bahan", typeof(int));
            dt.Columns.Add("Nama Bahan Baku");
            dt.Columns.Add("Takaran / Resep");
            dt.Columns.Add("Total Dikurangi");
            dt.Columns.Add("Stok Tersedia");
            dt.Columns.Add("Keterangan");

            foreach (var r in _resepAktif)
            {
                int totalButuh = r.JumlahBahanPerResep * jumlahMasak;
                string statusCukup = r.StokTersedia >= totalButuh ? "Stok Cukup" : "Stok Kurang";

                dt.Rows.Add(
                    r.IdStokBahanBaku,
                    r.NamaBahan,
                    $"{r.JumlahBahanPerResep} {r.NamaSatuan}",
                    $"{totalButuh} {r.NamaSatuan}",
                    $"{r.StokTersedia} {r.NamaSatuan}",
                    statusCukup
                );
            }

            dgvResepRoti.DataSource = dt;
            if (dgvResepRoti.Columns["ID Bahan"] != null)
                dgvResepRoti.Columns["ID Bahan"].FillWeight = 45;
        }

        private void btnMasakRoti_Click(object sender, EventArgs e)
        {
            var roti = cmbRoti.SelectedItem as MenuRoti;
            if (roti == null) return;

            int jumlahMasak = Convert.ToInt32(numJumlahMasak.Value);

            if (MessageBox.Show(
                $"Proses masak '{roti.NamaRoti}' sebanyak {jumlahMasak} adonan?\nStok bahan baku akan otomatis berkurang sesuai resep.",
                "Konfirmasi Produksi Baker",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (_controller.MasakRotiKurangiStok(roti.IdDisplay, jumlahMasak))
                    {
                        MessageBox.Show(
                            $"Berhasil memasak {roti.NamaRoti}! Stok bahan baku telah dikurangi sesuai resep.",
                            "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        int idRotiTerakhir = roti.IdDisplay;
                        MuatSemuaData();
                        cmbRoti.SelectedValue = idRotiTerakhir;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Gagal Memproses Masak",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void dgvResepRoti_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvResepRoti.Columns[e.ColumnIndex].Name == "Keterangan" && e.Value != null)
            {
                string ket = e.Value.ToString();
                e.CellStyle.ForeColor = ket == "Stok Kurang" ? Color.Crimson : Color.SeaGreen;
                e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }
        }

        private void cmbBahan_SelectedIndexChanged(object sender, EventArgs e)
        {
            var bahan = cmbBahan.SelectedItem as StokBahanBaku;
            if (bahan != null)
            {
                numHarga.Value = bahan.HargaSatuan;
                numBerat.Value = bahan.BeratSatuan > 0 ? bahan.BeratSatuan : 1;
            }
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            var bahan = cmbBahan.SelectedItem as StokBahanBaku;
            if (bahan == null) return;

            int qty = Convert.ToInt32(numKuantitas.Value);
            var existing = _keranjang.Find(x => x.IdStokBahanBaku == bahan.IdStokBahanBaku);

            if (existing != null)
            {
                existing.Kuantitas += qty;
                existing.HargaSatuan = numHarga.Value;
                existing.BeratSatuan = numBerat.Value;
            }
            else
            {
                _keranjang.Add(new ItemPengajuanBaker
                {
                    IdStokBahanBaku = bahan.IdStokBahanBaku,
                    NamaBahan = bahan.NamaBahan,
                    NamaSatuan = bahan.NamaSatuan,
                    HargaSatuan = numHarga.Value,
                    BeratSatuan = numBerat.Value,
                    Kuantitas = qty
                });
            }

            RefreshTabelKeranjang();
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dgvKeranjang.CurrentRow == null) return;
            int idx = dgvKeranjang.CurrentRow.Index;
            if (idx >= 0 && idx < _keranjang.Count)
            {
                _keranjang.RemoveAt(idx);
                RefreshTabelKeranjang();
            }
        }

        private void RefreshTabelKeranjang()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Bahan");
            dt.Columns.Add("Kelipatan");
            dt.Columns.Add("Qty", typeof(int));
            dt.Columns.Add("Subtotal");

            decimal total = 0;
            foreach (var item in _keranjang)
            {
                total += item.Subtotal;
                dt.Rows.Add(
                    item.NamaBahan,
                    $"{item.BeratSatuan} {item.NamaSatuan}",
                    item.Kuantitas,
                    string.Format(new CultureInfo("id-ID"), "Rp {0:N0}", item.Subtotal)
                );
            }

            dgvKeranjang.DataSource = dt;
            if (dgvKeranjang.Columns["Qty"] != null)
                dgvKeranjang.Columns["Qty"].FillWeight = 40;

            lblTotalEstimasi.Text = string.Format(new CultureInfo("id-ID"),
                "Estimasi Pengajuan: Rp {0:N0}", total);
        }

        private void btnKirimPengajuan_Click(object sender, EventArgs e)
        {
            if (_keranjang.Count == 0)
            {
                MessageBox.Show("Tambahkan minimal 1 bahan baku ke daftar pengajuan terlebih dahulu.",
                    "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _controller.AjukanPembelian(_keranjang);
                MessageBox.Show("Permintaan pembelian bahan baku berhasil dikirim ke Owner!",
                    "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _keranjang.Clear();
                RefreshTabelKeranjang();
                MuatRiwayatPengajuan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengirim pengajuan: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MuatRiwayatPengajuan()
        {
            var riwayat = _controller.GetSemuaRiwayatPermintaan();

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("Rincian");
            dt.Columns.Add("Total");
            dt.Columns.Add("Status");

            foreach (var r in riwayat)
            {
                dt.Rows.Add(
                    r.IdPengeluaran,
                    r.RincianBahan,
                    string.Format(new CultureInfo("id-ID"), "Rp {0:N0}", r.TotalEstimasi),
                    r.KeteranganStatus
                );
            }

            dgvRiwayat.DataSource = dt;
            if (dgvRiwayat.Columns["ID"] != null)
                dgvRiwayat.Columns["ID"].FillWeight = 35;
        }

        private void dgvStokBahan_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvStokBahan.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string status = e.Value.ToString();
                e.CellStyle.ForeColor = status == "Menipis" ? Color.Crimson : Color.SeaGreen;
                e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }
        }

        private void dgvRiwayat_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvRiwayat.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string status = e.Value.ToString();
                e.CellStyle.ForeColor = status.Contains("Menunggu") ? Color.DarkOrange : Color.SeaGreen;
                e.CellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            }
        }
    }
}