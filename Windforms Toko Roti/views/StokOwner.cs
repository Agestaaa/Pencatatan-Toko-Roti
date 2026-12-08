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

            this.Load += (s, e) => MuatData();
            btnRefresh.Click += (s, e) => MuatData();
            txtCariBahan.TextChanged += (s, e) => TampilkanTabelStok();
            btnTambahBahan.Click += btnTambahBahan_Click;
            dgvStokBahan.CellFormatting += dgvStokBahan_CellFormatting;
        }

        private void MuatData()
        {
            try
            {
                _daftarStok = _controller.GetAllStok();
                TampilkanTabelStok();

                cmbSatuan.DisplayMember = "NamaSatuan";
                cmbSatuan.ValueMember = "IdSatuan";
                cmbSatuan.DataSource = _controller.GetAllSatuan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data stok: " + ex.Message,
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
            dt.Columns.Add("Harga");
            dt.Columns.Add("Kuantitas", typeof(int));
            dt.Columns.Add("Kelipatan");
            dt.Columns.Add("Status");

            int no = 1;
            foreach (var item in filtered)
            {
                dt.Rows.Add(
                    no++,
                    item.NamaBahan,
                    string.Format(new CultureInfo("id-ID"), "Rp {0:N0}", item.HargaSatuan),
                    item.Kuantitas,
                    item.Kelipatan,
                    item.StatusStok
                );
            }

            dgvStokBahan.DataSource = dt;
            if (dgvStokBahan.Columns["No"] != null)
                dgvStokBahan.Columns["No"].FillWeight = 35;
        }

        private void btnTambahBahan_Click(object sender, EventArgs e)
        {
            if (cmbSatuan.SelectedValue == null)
            {
                MessageBox.Show("Pilih satuan bahan baku terlebih dahulu.",
                    "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int idSatuan = Convert.ToInt32(cmbSatuan.SelectedValue);
                int stokAwal = Convert.ToInt32(numStokAwal.Value);

                _controller.TambahBahanBaru(txtNamaBahanBaru.Text, idSatuan, stokAwal);

                MessageBox.Show("Jenis bahan baku baru berhasil ditambahkan!",
                    "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtNamaBahanBaru.Clear();
                numStokAwal.Value = 0;
                MuatData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Gagal Menambah Bahan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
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