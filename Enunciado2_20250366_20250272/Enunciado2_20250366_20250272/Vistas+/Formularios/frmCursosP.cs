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
    public partial class frmCursosP : Form
    {
        public frmCursosP()
        {
            InitializeComponent();
        }

        private void btnNotas_Click(object sender, EventArgs e)
        {
            frmInicioP formularioNotas = new frmInicioP();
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

        private void btnA_Click(object sender, EventArgs e)
        {
            frmAños formularioNotas = new frmAños();
            formularioNotas.FormClosed += (s, args) => this.Show();
            formularioNotas.Show();
            this.Hide();
        }

        private void btnB_Click(object sender, EventArgs e)
        {
            frmAños formularioNotas = new frmAños();
            formularioNotas.FormClosed += (s, args) => this.Show();
            formularioNotas.Show();
            this.Hide();
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            frmAños formularioNotas = new frmAños();
            formularioNotas.FormClosed += (s, args) => this.Show();
            formularioNotas.Show();
            this.Hide();
        }
    }
}
