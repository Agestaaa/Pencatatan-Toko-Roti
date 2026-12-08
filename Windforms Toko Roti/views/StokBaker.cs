using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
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
        private List<ResepBahan> _resepAktif = new List<ResepBahan>();

        public StokBaker()
        {
            InitializeComponent();

            this.Load += (s, e) => MuatSemuaData();
            btnRefresh.Click += (s, e) => MuatSemuaData();
            txtCariBahan.TextChanged += (s, e) => TampilkanTabelStok();
            dgvStokBahan.CellFormatting += dgvStokBahan_CellFormatting;

            cmbRoti.SelectedIndexChanged += (s, e) => MuatPreviewResep();
            numJumlahMasak.ValueChanged += (s, e) => TampilkanTabelResep();
            btnMasakRoti.Click += btnMasakRoti_Click;
            dgvResepRoti.CellFormatting += dgvResepRoti_CellFormatting;
        }

        private void MuatSemuaData()
        {
            try
            {
                _daftarStok = _controller.GetAllStok();
                TampilkanTabelStok();

                var daftarRoti = _controller.GetDaftarRoti();
                cmbRoti.DisplayMember = "NamaRoti";
                cmbRoti.ValueMember = "IdDisplay";
                cmbRoti.DataSource = daftarRoti;

                MuatPreviewResep();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data dapur: " + ex.Message,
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
            dt.Columns.Add("No", typeof(int));
            dt.Columns.Add("Nama Bahan Baku");
            dt.Columns.Add("Sisa Stok", typeof(int));
            dt.Columns.Add("Kelipatan");
            dt.Columns.Add("Status");

            int no = 1;
            foreach (var item in filtered)
            {
                dt.Rows.Add(
                    no++,
                    item.NamaBahan,
                    item.Kuantitas,
                    item.Kelipatan,
                    item.StatusStok
                );
            }

            dgvStokBahan.DataSource = dt;
            if (dgvStokBahan.Columns["No"] != null)
                dgvStokBahan.Columns["No"].FillWeight = 35;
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
            dt.Columns.Add("No", typeof(int));
            dt.Columns.Add("Nama Bahan Baku");
            dt.Columns.Add("Takaran / Resep");
            dt.Columns.Add("Total Dikurangi");
            dt.Columns.Add("Stok Tersedia");
            dt.Columns.Add("Keterangan");

            int no = 1;
            foreach (var r in _resepAktif)
            {
                int totalButuh = r.JumlahBahanPerResep * jumlahMasak;
                string statusCukup = r.StokTersedia >= totalButuh ? "Stok Cukup" : "Stok Kurang";

                dt.Rows.Add(
                    no++,
                    r.NamaBahan,
                    $"{r.JumlahBahanPerResep} {r.NamaSatuan}",
                    $"{totalButuh} {r.NamaSatuan}",
                    $"{r.StokTersedia} {r.NamaSatuan}",
                    statusCukup
                );
            }

            dgvResepRoti.DataSource = dt;
            if (dgvResepRoti.Columns["No"] != null)
                dgvResepRoti.Columns["No"].FillWeight = 35;
        }

        private void btnMasakRoti_Click(object sender, EventArgs e)
        {
            var roti = cmbRoti.SelectedItem as MenuRoti;
            if (roti == null) return;

            int jumlahMasak = Convert.ToInt32(numJumlahMasak.Value);

            if (MessageBox.Show(
                $"Proses masak '{roti.NamaRoti}' sebanyak {jumlahMasak} adonan?\nStok bahan baku akan otomatis berkurang sesuai resep.",
                "Konfirmasi Produksi Baker", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (_controller.MasakRotiKurangiStok(roti.IdDisplay, jumlahMasak))
                    {
                        MessageBox.Show($"Berhasil memasak {roti.NamaRoti}! Stok bahan baku telah dikurangi sesuai resep.",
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

        private void dgvStokBahan_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvStokBahan.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string status = e.Value.ToString();
                e.CellStyle.ForeColor = status == "Menipis" ? Color.Crimson : Color.SeaGreen;
                e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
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
    }
}