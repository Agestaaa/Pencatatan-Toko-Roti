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
    public partial class StokOwner : Form
    {
        private readonly StokController _controller = new StokController();
        private List<StokBahanBaku> _daftarStok = new List<StokBahanBaku>();

        public StokOwner()
        {
            InitializeComponent();

            this.Load += StokOwner_Load;
            btnRefresh.Click += (s, e) => MuatSemuaData();
            txtCariBahan.TextChanged += (s, e) => TampilkanTabelStok();
            btnAcc.Click += btnAcc_Click;
            btnTolak.Click += btnTolak_Click;
            dgvStokBahan.CellFormatting += dgvStokBahan_CellFormatting;
        }

        private void StokOwner_Load(object sender, EventArgs e)
        {
            MuatSemuaData();
        }

        private void MuatSemuaData()
        {
            try
            {
                _daftarStok = _controller.GetAllStok();
                TampilkanTabelStok();
                TampilkanTabelPermintaan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message, "Error Database",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TampilkanTabelStok()
        {
            string keyword = txtCariBahan.Text.Trim().ToLower();
            var filtered = _daftarStok
                .Where(x => string.IsNullOrEmpty(keyword) || x.NamaBahan.ToLower().Contains(keyword))
                .ToList();

            DataTable dt = new DataTable();
            dt.Columns.Add("No", typeof(int));
            dt.Columns.Add("Nama Bahan Baku");
            dt.Columns.Add("Sisa Stok", typeof(int));
            dt.Columns.Add("Satuan");
            dt.Columns.Add("Harga Satuan");
            dt.Columns.Add("Kelipatan");
            dt.Columns.Add("Status");

            int no = 1;
            foreach (var item in filtered)
            {
                dt.Rows.Add(
                    no++,
                    item.NamaBahan,
                    item.Kuantitas,
                    item.NamaSatuan,
                    string.Format(new CultureInfo("id-ID"), "Rp {0:N0}", item.HargaSatuan),
                    item.Kelipatan,
                    item.StatusStok
                );
            }

            dgvStokBahan.DataSource = dt;
            if (dgvStokBahan.Columns["No"] != null)
                dgvStokBahan.Columns["No"].FillWeight = 35;
        }

        private void TampilkanTabelPermintaan()
        {
            var daftarPermintaan = _controller.GetPermintaanMenungguAcc();

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("Tanggal Pengajuan");
            dt.Columns.Add("Rincian Bahan Diajukan");
            dt.Columns.Add("Estimasi Total");
            dt.Columns.Add("Status");

            foreach (var p in daftarPermintaan)
            {
                dt.Rows.Add(
                    p.IdPengeluaran,
                    p.Tanggal.ToString("dd/MM/yyyy HH:mm"),
                    p.RincianBahan,
                    string.Format(new CultureInfo("id-ID"), "Rp {0:N0}", p.TotalEstimasi),
                    p.KeteranganStatus
                );
            }

            dgvPermintaan.DataSource = dt;
            if (dgvPermintaan.Columns["ID"] != null)
                dgvPermintaan.Columns["ID"].FillWeight = 35;
            if (dgvPermintaan.Columns["Rincian Bahan Diajukan"] != null)
                dgvPermintaan.Columns["Rincian Bahan Diajukan"].FillWeight = 220;
        }

        private void btnAcc_Click(object sender, EventArgs e)
        {
            if (dgvPermintaan.CurrentRow == null)
            {
                MessageBox.Show("Pilih salah satu pengajuan dari Baker pada tabel di bawah terlebih dahulu.",
                    "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idPengeluaran = Convert.ToInt32(dgvPermintaan.CurrentRow.Cells["ID"].Value);
            string rincian = dgvPermintaan.CurrentRow.Cells["Rincian Bahan Diajukan"].Value.ToString();

            if (MessageBox.Show($"Setujui (ACC) permintaan pembelian bahan berikut?\n\n{rincian}",
                "Konfirmasi ACC Owner", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (_controller.AccPermintaan(idPengeluaran))
                    {
                        MessageBox.Show("Permintaan berhasil di-ACC dan stok bahan baku telah bertambah!",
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
            if (dgvPermintaan.CurrentRow == null)
            {
                MessageBox.Show("Pilih pengajuan yang ingin ditolak terlebih dahulu.",
                    "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idPengeluaran = Convert.ToInt32(dgvPermintaan.CurrentRow.Cells["ID"].Value);

            if (MessageBox.Show("Tolak dan hapus pengajuan pembelian bahan ini?",
                "Konfirmasi Tolak", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    if (_controller.TolakPermintaan(idPengeluaran))
                    {
                        MessageBox.Show("Pengajuan pembelian bahan berhasil ditolak.",
                            "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        TampilkanTabelPermintaan();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal menolak pengajuan: " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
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
    }
}