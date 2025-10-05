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
    public partial class frmSeccionA : Form
    {
        public frmSeccionA()
        {
            InitializeComponent();
        }

        private void btnMateria_Click(object sender, EventArgs e)
        {
            frmMateria formularioNotas = new frmMateria();
            formularioNotas.FormClosed += (s, args) => this.Show();
            formularioNotas.Show();
            this.Hide();
        }
    }
}
