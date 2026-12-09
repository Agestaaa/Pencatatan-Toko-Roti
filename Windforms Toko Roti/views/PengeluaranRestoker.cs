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
    public partial class PengeluaranRestoker : Form
    {
        private readonly StokController _stokController = new StokController();
        private readonly PengeluaranController _pengeluaranController = new PengeluaranController();
        private readonly List<ItemPengajuanRestoker> _keranjang = new List<ItemPengajuanRestoker>();

        public PengeluaranRestoker()
        {
            InitializeComponent();

            this.Load += (s, e) => MuatSemuaData();
            btnRefresh.Click += (s, e) => MuatSemuaData();
            cmbBahan.SelectedIndexChanged += cmbBahan_SelectedIndexChanged;
            btnTambah.Click += btnTambah_Click;
            btnHapus.Click += btnHapus_Click;
            btnKirimPengajuan.Click += btnKirimPengajuan_Click;
            dgvHistoryPengeluaran.CellFormatting += dgvHistoryPengeluaran_CellFormatting;
        }

        private void MuatSemuaData()
        {
            try
            {
                var daftarBahan = _stokController.GetAllStok();
                cmbBahan.DisplayMember = "NamaBahan";
                cmbBahan.ValueMember = "IdStokBahanBaku";
                cmbBahan.DataSource = daftarBahan;

                RefreshKeranjang();
                MuatHistoryPengeluaran();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data pengeluaran: " + ex.Message,
                    "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbBahan_SelectedIndexChanged(object sender, EventArgs e)
        {
            var bahan = cmbBahan.SelectedItem as StokBahanBaku;
            if (bahan != null)
            {
                numHarga.Value = bahan.HargaSatuan;
            }
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            var bahan = cmbBahan.SelectedItem as StokBahanBaku;
            if (bahan == null) return;

            int qty = Convert.ToInt32(numKuantitas.Value);
            decimal kelipatan = numBerat.Value > 0 ? numBerat.Value : 1;

            var existing = _keranjang.Find(x => x.IdStokBahanBaku == bahan.IdStokBahanBaku && x.BeratSatuan == kelipatan);

            if (existing != null)
            {
                existing.Kuantitas += qty;
                existing.HargaSatuan = numHarga.Value;
            }
            else
            {
                _keranjang.Add(new ItemPengajuanRestoker
                {
                    IdStokBahanBaku = bahan.IdStokBahanBaku,
                    NamaBahan = bahan.NamaBahan,
                    NamaSatuan = bahan.NamaSatuan,
                    HargaSatuan = numHarga.Value,
                    BeratSatuan = kelipatan,
                    Kuantitas = qty
                });
            }

            numKuantitas.Value = 1;
            numBerat.Value = 1;
            RefreshKeranjang();
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dgvKeranjang.CurrentRow == null) return;
            int idx = dgvKeranjang.CurrentRow.Index;
            if (idx >= 0 && idx < _keranjang.Count)
            {
                _keranjang.RemoveAt(idx);
                RefreshKeranjang();
            }
        }

        private void RefreshKeranjang()
        {
            CultureInfo indo = new CultureInfo("id-ID");
            DataTable dt = new DataTable();
            dt.Columns.Add("Nama Bahan");
            dt.Columns.Add("Kuantitas", typeof(int));
            dt.Columns.Add("Kelipatan", typeof(decimal));
            dt.Columns.Add("Satuan");
            dt.Columns.Add("Harga Satuan");
            dt.Columns.Add("Harga Total");

            decimal total = 0;
            foreach (var item in _keranjang)
            {
                total += item.Subtotal;
                dt.Rows.Add(
                    item.NamaBahan,
                    item.Kuantitas,
                    item.BeratSatuan,
                    item.NamaSatuan,
                    string.Format(indo, "Rp {0:N0}", item.HargaSatuan),
                    string.Format(indo, "Rp {0:N0}", item.Subtotal)
                );
            }

            dgvKeranjang.DataSource = dt;
            if (dgvKeranjang.Columns["Kuantitas"] != null)
                dgvKeranjang.Columns["Kuantitas"].FillWeight = 55;
            if (dgvKeranjang.Columns["Kelipatan"] != null)
                dgvKeranjang.Columns["Kelipatan"].FillWeight = 55;

            lblTotalEstimasi.Text = string.Format(indo, "Total Estimasi Pengeluaran: Rp {0:N0}", total);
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
                _pengeluaranController.AjukanPengeluaran(_keranjang);
                MessageBox.Show("Pengajuan pembelian bahan baku berhasil dikirim ke Owner!",
                    "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _keranjang.Clear();
                RefreshKeranjang();
                MuatHistoryPengeluaran();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengirim pengajuan: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MuatHistoryPengeluaran()
        {
            var riwayat = _pengeluaranController.GetHistoryPengeluaran(hanyaDisetujui: false);
            CultureInfo indo = new CultureInfo("id-ID");

            DataTable dt = new DataTable();
            dt.Columns.Add("No", typeof(int));
            dt.Columns.Add("Tanggal");
            dt.Columns.Add("Nama Bahan");
            dt.Columns.Add("Kuantitas", typeof(int));
            dt.Columns.Add("Satuan");
            dt.Columns.Add("Harga Satuan");
            dt.Columns.Add("Harga Total");
            dt.Columns.Add("Status");

            int no = 1;
            foreach (var r in riwayat)
            {
                dt.Rows.Add(
                    no++,
                    r.Tanggal.ToString("dd/MM/yyyy HH:mm"),
                    r.NamaBahan,
                    r.Kuantitas,
                    r.NamaSatuan,
                    string.Format(indo, "Rp {0:N0}", r.HargaSatuan),
                    string.Format(indo, "Rp {0:N0}", r.HargaTotal),
                    r.KeteranganStatus
                );
            }

            dgvHistoryPengeluaran.DataSource = dt;
            if (dgvHistoryPengeluaran.Columns["No"] != null)
                dgvHistoryPengeluaran.Columns["No"].FillWeight = 32;
            if (dgvHistoryPengeluaran.Columns["Kuantitas"] != null)
                dgvHistoryPengeluaran.Columns["Kuantitas"].FillWeight = 55;
        }

        private void dgvHistoryPengeluaran_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvHistoryPengeluaran.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string status = e.Value.ToString();
                e.CellStyle.ForeColor = status.Contains("Menunggu") ? Color.DarkOrange : Color.SeaGreen;
                e.CellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            }
        }
    }
}