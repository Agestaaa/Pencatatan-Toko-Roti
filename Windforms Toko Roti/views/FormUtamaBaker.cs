using System;
using System.Drawing;
using System.Windows.Forms;

namespace Windforms_Toko_Roti.Views
{
    public partial class FormUtamaBaker : Form
    {
        public FormUtamaBaker()
        {
            InitializeComponent();

            btnStokBahan.Click += (s, e) => BukaHalaman(new StokBaker(), btnStokBahan);
            btnLogout.Click += (s, e) => this.Close();

            this.Load += (s, e) => BukaHalaman(new StokBaker(), btnStokBahan);
        }

        private void BukaHalaman(Form formAnak, Button tombolAktif)
        {
            btnStokBahan.BackColor = Color.Transparent;
            tombolAktif.BackColor = Color.FromArgb(199, 108, 140);

            panel2.Controls.Clear();
            formAnak.TopLevel = false;
            formAnak.FormBorderStyle = FormBorderStyle.None;
            formAnak.Dock = DockStyle.Fill;
            panel2.Controls.Add(formAnak);
            formAnak.Show();
        }
    }
}