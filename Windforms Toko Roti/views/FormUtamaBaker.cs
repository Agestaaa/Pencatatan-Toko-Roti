using System;
using System.Drawing;
using System.Windows.Forms;

namespace Windforms_Toko_Roti.Views
{
    public partial class FormUtamaBaker : Form
    {
        private Form _formAktif = null;

        private readonly Color _warnaMenuNormal = Color.Transparent;
        private readonly Color _warnaMenuAktif = Color.FromArgb(199, 108, 140);

        public FormUtamaBaker()
        {
            InitializeComponent();

            btnStokBahan.Click += (s, e) => BukaHalaman(new StokBaker(), btnStokBahan);
            btnDisplay.Click += btnDisplay_Click;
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

        private void SetTombolAktif(Button tombolAktif)
        {
            btnStokBahan.BackColor = _warnaMenuNormal;
            btnDisplay.BackColor = _warnaMenuNormal;

            if (tombolAktif != null)
            {
                tombolAktif.BackColor = _warnaMenuAktif;
            }
        }

        private void BukaFormDiPanel(Form formBaru)
        {
            if (_formAktif != null)
            {
                _formAktif.Close();
                _formAktif.Dispose();
                _formAktif = null;
            }

            panel2.Padding = new Padding(0);
            panel2.Controls.Clear();

            _formAktif = formBaru;
            formBaru.TopLevel = false;
            formBaru.FormBorderStyle = FormBorderStyle.None;
            formBaru.Margin = new Padding(0);
            formBaru.Dock = DockStyle.Fill;

            panel2.Controls.Add(formBaru);
            formBaru.Show();
        }

        private void btnStokBahan_Click(object sender, EventArgs e)
        {
            SetTombolAktif(btnStokBahan);
            // Ganti dengan form stok bahan baku milikmu jika sudah siap:
            // BukaFormDiPanel(new FormStokBahan());
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            SetTombolAktif(btnDisplay);
            BukaFormDiPanel(new FormDisplayBaker());
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_formAktif != null)
            {
                _formAktif.Dispose();
                _formAktif = null;
            }
            base.OnFormClosed(e);
        }
    }
}