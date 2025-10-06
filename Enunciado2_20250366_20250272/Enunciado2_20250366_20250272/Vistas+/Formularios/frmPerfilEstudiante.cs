using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Modelo.Entidades;

namespace Vistas_.Formularios
{
    public partial class frmPerfilEstudiante : Form
    {
        public frmPerfilEstudiante()
        {
            InitializeComponent();
        }

        private void frmPerfilEstudiante_Load(object sender, EventArgs e)
        {
            lblCarnet.Text = Session.CarnetEstudiante.ToString();
            lblCorreo.Text = Session.Correo;
            lblGrado.Text = Session.Grado;
            lblSeccion.Text = Session.Seccion;
            lblEspecialidad.Text = Session.Especialidad;
            lblNombre.Text = Session.NombreEstudiante;


            switch (Session.CarnetEstudiante)
            {
                case 20250000:
                    pictureBox1.Image = Properties.Resources.Bicho1;
                    break;

                case 20250001:
                    pictureBox1.Image = Properties.Resources.bicho2;
                    break;

                default:
                    pictureBox1.Image = Properties.Resources.sinImagen; 
                    break;
                }

            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;

            RedondearPanel(pnlCarnet,40);
            RedondearPanel(pnlNie, 40);
            RedondearPanel(pnlCorreo, 40);
            RedondearPanel(pnlGrado, 40);
            RedondearPanel(pnlSeccion, 40);
            RedondearPanel(pnlEspecialidad, 40);
            RedondearPanel(pnlFoto, 40);
        }

        private void RedondearPanel(Panel panel, int radio)
        {
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddArc(new Rectangle(0, 0, radio, radio), 180, 90);
            path.AddArc(new Rectangle(panel.Width - radio, 0, radio, radio), 270, 90);
            path.AddArc(new Rectangle(panel.Width - radio, panel.Height - radio, radio, radio), 0, 90);
            path.AddArc(new Rectangle(0, panel.Height - radio, radio, radio), 90, 90);
            path.CloseFigure();
            panel.Region = new Region(path);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            frmInicio formularioNotas = new frmInicio();
            formularioNotas.FormClosed += (s, args) => this.Show();
            formularioNotas.Show();
            this.Hide();
        }

        private void btnNotas_Click(object sender, EventArgs e)
        {
            frmNotas formularioNotas = new frmNotas();
            formularioNotas.FormClosed += (s, args) => this.Show();
            formularioNotas.Show();
            this.Hide();
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            frmLogin formularioNotas = new frmLogin();
            formularioNotas.FormClosed += (s, args) => this.Show();
            formularioNotas.Show();
            this.Hide();
        }
    }
}
