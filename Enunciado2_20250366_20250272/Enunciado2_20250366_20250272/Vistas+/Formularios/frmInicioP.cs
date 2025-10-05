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
    public partial class frmInicioP : Form
    {
        public frmInicioP()
        {
            InitializeComponent();
        }

        private void btnCursos_Click(object sender, EventArgs e)
        {
            frmCursosP formularioNotas = new frmCursosP();
            formularioNotas.FormClosed += (s, args) => this.Show();
            formularioNotas.Show();
            this.Hide();
        }

        private void btnPerfil_Click(object sender, EventArgs e)
        {
            frmPerfilP formularioNotas = new frmPerfilP();
            formularioNotas.FormClosed += (s, args) => this.Show();
            formularioNotas.Show();
            this.Hide();
        }
    }
}
