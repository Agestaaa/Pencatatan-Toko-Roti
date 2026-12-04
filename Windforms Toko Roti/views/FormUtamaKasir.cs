using System.Drawing;
using System.Windows.Forms;

namespace Windforms_Toko_Roti.Views
{
    public partial class FormUtamaKasir : Form
    {
        public FormUtamaKasir()
        {
            InitializeComponent();

            btnPenjualan.Click += (s, e) => BukaHalaman(new FormPenjualanKaryawan(), btnPenjualan);
            btnDisplay.Click += (s, e) => BukaHalaman(new FormDisplayKasir(), btnDisplay);
            btnLogout.Click += (s, e) => this.Close();

            this.Load += (s, e) => BukaHalaman(new FormPenjualanKaryawan(), btnPenjualan);
        }
            private void BukaHalaman(Form formAnak, Button tombolAktif)
            {
                btnPenjualan.BackColor = Color.Transparent;
                btnDisplay.BackColor = Color.Transparent;

                tombolAktif.BackColor = Color.FromArgb(199, 108, 140);

                // form anak
                pnlKonten.Controls.Clear();
                formAnak.TopLevel = false;
                formAnak.FormBorderStyle = FormBorderStyle.None;
                formAnak.Dock = DockStyle.Fill;
                pnlKonten.Controls.Add(formAnak);
                formAnak.Show();
            }
    }
}
