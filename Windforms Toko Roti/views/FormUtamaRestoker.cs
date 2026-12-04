using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Windforms_Toko_Roti.Views
{
    public partial class FormUtamaRestoker : Form
    {
        public FormUtamaRestoker()
        {
            InitializeComponent();

            btnDisplay.Click += (s, e) => BukaHalaman(new FormDisplayRestoker(), btnDisplay);
            btnLogout.Click += (s, e) => this.Close();

            this.Load += (s, e) => BukaHalaman(new FormDisplayRestoker(), btnDisplay);
        }

        private void BukaHalaman(Form formAnak, Button tombolAktif)
        {
            btnDisplay.BackColor = Color.Transparent;

            tombolAktif.BackColor = Color.FromArgb(199, 108, 140);

            //form anak
            pnlKonten.Controls.Clear();
            formAnak.TopLevel = false;
            formAnak.FormBorderStyle = FormBorderStyle.None;
            formAnak.Dock = DockStyle.Fill;
            pnlKonten.Controls.Add(formAnak);
            formAnak.Show();
        }
    }
}
