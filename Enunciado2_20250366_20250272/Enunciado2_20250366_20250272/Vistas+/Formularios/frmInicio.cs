using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Modelo.Entidades;

namespace Vistas_.Formularios
{
    public partial class frmInicio : Form
    {
        public frmInicio()
        {
            InitializeComponent();
        }

        private void btnNotas_Click(object sender, EventArgs e)
        {
            frmNotas formularioNotas = new frmNotas();
            formularioNotas.FormClosed += (s, args) => this.Show();
            formularioNotas.Show();
            this.Hide();
        }

        private void frmEstudiantes_Load(object sender, EventArgs e)
        {
            txtNombre.Text = Session.NombreEstudiante;
            txtCarnet.Text = Session.CarnetEstudiante.ToString();
            txtSeccion.Text = Session.Seccion;

            switch (Session.CarnetEstudiante)
            {
                case 20250000:
                    //pictureBox1.Image = Properties.Resources.Bicho1;
                    break;

                case 20250001:
                    pictureBox1.Image = Properties.Resources.bicho2;
                    break;

                default:
                    pictureBox1.Image = Properties.Resources.sinImagen;
                    break;
            }
        }

        private void btnPerfil_Click(object sender, EventArgs e)
        {
            frmPerfilEstudiante formularioNotas = new frmPerfilEstudiante();
            formularioNotas.FormClosed += (s, args) => this.Show();
            formularioNotas.Show();
            this.Hide();
        }
    }
}
