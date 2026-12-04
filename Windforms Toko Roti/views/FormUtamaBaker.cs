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
    public partial class FormUtamaBaker : Form
    {
        public FormUtamaBaker()
        {
            InitializeComponent();

            btnLogout.Click += (s, e) => this.Close();
        }
    }
}
