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
    public partial class PengeluaranOwner : Form
    {
        private readonly PengeluaranController _controller = new PengeluaranController();
        private List<Pengeluaran> _historyDisetujui = new List<Pengeluaran>();

        public PengeluaranOwner()
        {
            InitializeComponent();

            this.Load += (s, e) => MuatSemuaData();
            btnRefresh.Click += (s, e) => MuatSemuaData();
            btnAcc.Click += btnAcc_Click;
            btnTolak.Click += btnTolak_Click;

            txtCariBahan.TextChanged += (s, e) => TampilkanHistory();
            chkFilterTanggal.CheckedChanged += (s, e) =>
            {
                dtpDari.Enabled = chkFilterTanggal.Checked;
                dtpSampai.Enabled = chkFilterTanggal.Checked;
                TampilkanHistory();
            };
            dtpDari.ValueChanged += (s, e) => TampilkanHistory();
            dtpSampai.ValueChanged += (s, e) => TampilkanHistory();
            dgvHistoryPengeluaran.CellFormatting += dgvHistoryPengeluaran_CellFormatting;
        }

        private void MuatSemuaData()
        {
            try
            {
                TampilkanPengajuan();
                _historyDisetujui = _controller.GetHistoryPengeluaran(hanyaDisetujui: true);
                TampilkanHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data pengeluaran: " + ex.Message,
                    "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TampilkanPengajuan()
        {
            var daftarPengajuan = _controller.GetPengajuanMenungguAcc();

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("Tanggal Pengajuan");
            dt.Columns.Add("Rincian Bahan Diajukan");
            dt.Columns.Add("Estimasi Total");
            dt.Columns.Add("Status");

            foreach (var p in daftarPengajuan)
            {
                dt.Rows.Add(
                    p.IdPengeluaran,
                    p.Tanggal.ToString("dd/MM/yyyy HH:mm"),
                    p.RincianBahan,
                    string.Format(new CultureInfo("id-ID"), "Rp {0:N0}", p.TotalEstimasi),
                    p.KeteranganStatus
                );
            }

            dgvPengajuan.DataSource = dt;
            if (dgvPengajuan.Columns["ID"] != null)
                dgvPengajuan.Columns["ID"].FillWeight = 35;
            if (dgvPengajuan.Columns["Rincian Bahan Diajukan"] != null)
                dgvPengajuan.Columns["Rincian Bahan Diajukan"].FillWeight = 220;
        }

        private void TampilkanHistory()
        {
            string keyword = txtCariBahan.Text.Trim().ToLower();
            DateTime tglMulai = dtpDari.Value.Date;
            DateTime tglAkhir = dtpSampai.Value.Date.AddDays(1).AddSeconds(-1);

            var filtered = _historyDisetujui.Where(x =>
            {
                bool cocokNama = string.IsNullOrEmpty(keyword) || x.NamaBahan.ToLower().Contains(keyword);
                bool cocokTanggal = !chkFilterTanggal.Checked || (x.Tanggal >= tglMulai && x.Tanggal <= tglAkhir);
                return cocokNama && cocokTanggal;
            }).ToList();

            CultureInfo indo = new CultureInfo("id-ID");
            DataTable dt = new DataTable();
            dt.Columns.Add("No", typeof(int));
            dt.Columns.Add("Tanggal");
            dt.Columns.Add("Nama Bahan");
            dt.Columns.Add("Kuantitas", typeof(int));
            dt.Columns.Add("Kelipatan");
            dt.Columns.Add("Harga Satuan");
            dt.Columns.Add("Harga Total");

            int no = 1;
            decimal grandTotal = 0;

            foreach (var item in filtered)
            {
                grandTotal += item.HargaTotal;
                dt.Rows.Add(
                    no++,
                    item.Tanggal.ToString("dd/MM/yyyy HH:mm"),
                    item.NamaBahan,
                    item.Kuantitas,
                    item.Kelipatan,
                    string.Format(indo, "Rp {0:N0}", item.HargaSatuan),
                    string.Format(indo, "Rp {0:N0}", item.HargaTotal)
                );
            }

            dgvHistoryPengeluaran.DataSource = dt;
            if (dgvHistoryPengeluaran.Columns["No"] != null)
                dgvHistoryPengeluaran.Columns["No"].FillWeight = 32;
            if (dgvHistoryPengeluaran.Columns["Kuantitas"] != null)
                dgvHistoryPengeluaran.Columns["Kuantitas"].FillWeight = 55;

            lblTotalPengeluaran.Text = string.Format(indo, "Total: Rp {0:N0}", grandTotal);
        }

        private void btnAcc_Click(object sender, EventArgs e)
        {
            if (dgvPengajuan.CurrentRow == null)
            {
                MessageBox.Show("Pilih pengajuan dari Restoker yang akan di-ACC terlebih dahulu.",
                    "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idPengeluaran = Convert.ToInt32(dgvPengajuan.CurrentRow.Cells["ID"].Value);
            string rincian = dgvPengajuan.CurrentRow.Cells["Rincian Bahan Diajukan"].Value.ToString();

            if (MessageBox.Show($"Setujui (ACC) pengajuan pembelian bahan berikut?\n\n{rincian}",
                "Konfirmasi ACC Owner", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (_controller.AccPengeluaran(idPengeluaran))
                    {
                        MessageBox.Show("Pengajuan berhasil di-ACC, masuk ke riwayat pengeluaran, dan stok bahan baku bertambah!",
                            "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        MuatSemuaData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal melakukan ACC: " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnTolak_Click(object sender, EventArgs e)
        {
            if (dgvPengajuan.CurrentRow == null)
            {
                MessageBox.Show("Pilih pengajuan yang ingin ditolak terlebih dahulu.",
                    "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idPengeluaran = Convert.ToInt32(dgvPengajuan.CurrentRow.Cells["ID"].Value);

            if (MessageBox.Show("Tolak dan hapus pengajuan pembelian bahan ini?",
                "Konfirmasi Tolak", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    if (_controller.TolakPengeluaran(idPengeluaran))
                    {
                        MessageBox.Show("Pengajuan berhasil ditolak.",
                            "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        TampilkanPengajuan();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal menolak pengajuan: " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvHistoryPengeluaran_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvHistoryPengeluaran.Columns[e.ColumnIndex].Name == "Harga Total" && e.Value != null)
            {
                e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                e.CellStyle.ForeColor = Color.FromArgb(185, 88, 122);
            }
        }
    }
}