using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Windforms_Toko_Roti.Controllers;

namespace Windforms_Toko_Roti.Views
{
    public partial class FormPenjualanOwner : Form
    {

        private readonly DashboardController _controller = new DashboardController();
        private readonly CultureInfo _cultureId = new CultureInfo("id-ID");

        public FormPenjualanOwner()
        {
            InitializeComponent();

            TerapkanTemaTabel(dgvPenjualan);
            tampilkanData();
        }

        private void tampilkanData()
        {
            dgvPenjualan.DataSource = _controller.GetDataPenjualan();
        }

        private string FormatRupiah(decimal nominal)
        {
            return string.Format(_cultureId, "Rp {0:N0}", nominal);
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
