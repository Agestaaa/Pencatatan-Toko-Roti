using System;
using System.Drawing;
using System.Windows.Forms;

namespace Windforms_Toko_Roti.Views
{
    public partial class FormUtamaRestoker : Form
    {
        public FormUtamaRestoker()
        {
            InitializeComponent();

            btnDisplay.Click += (s, e) => BukaHalaman(new FormDisplayRestoker(), btnDisplay);
            btnStokBahan.Click += (s, e) => BukaHalaman(new StokRestoker(), btnStokBahan);
            btnPengeluaran.Click += (s, e) => BukaHalaman(new PengeluaranRestoker(), btnPengeluaran);
            btnLogout.Click += (s, e) => this.Close();

            this.Load += (s, e) => BukaHalaman(new FormDisplayRestoker(), btnDisplay);
        }

        private void BukaHalaman(Form formAnak, Button tombolAktif)
        {
            btnDisplay.BackColor = Color.Transparent;
            btnStokBahan.BackColor = Color.Transparent;
            btnPengeluaran.BackColor = Color.Transparent;

            tombolAktif.BackColor = Color.FromArgb(199, 108, 140);

            pnlKonten.Controls.Clear();
            formAnak.TopLevel = false;
            formAnak.FormBorderStyle = FormBorderStyle.None;
            formAnak.Dock = DockStyle.Fill;
            pnlKonten.Controls.Add(formAnak);
            formAnak.Show();
        }
    }
}