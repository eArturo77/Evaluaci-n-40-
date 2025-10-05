using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vistas_.Formularios
{
    public partial class frmAños : Form
    {
        public frmAños()
        {
            InitializeComponent();
        }

        private void btnPrimerAño_Click(object sender, EventArgs e)
        {
            frmSeccionA formularioNotas = new frmSeccionA();
            formularioNotas.FormClosed += (s, args) => this.Show();
            formularioNotas.Show();
            this.Hide();
        }
    }
}
