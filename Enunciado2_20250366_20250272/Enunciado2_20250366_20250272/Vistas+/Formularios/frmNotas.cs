using Modelo.Conexion;
using Modelo.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Vistas_.Formularios
{
    public partial class frmNotas : Form
    {
        public frmNotas()
        {
            InitializeComponent();
        }
        private void redondearBoton5_Click(object sender, EventArgs e)
        {
            frmPerfilEstudiante formularioAdmin = new frmPerfilEstudiante();
            formularioAdmin.FormClosed += (s, args) => this.Show();
            formularioAdmin.Show();
            this.Hide();

        }

        private void redondearBoton1_Click(object sender, EventArgs e)
        {
            frmInicio formularioAdmin = new frmInicio();
            formularioAdmin.FormClosed += (s, args) => this.Show();
            formularioAdmin.Show();
            this.Hide();

        }


        private void dgvNotas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void frmNotas_Load(object sender, EventArgs e)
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
    
        private void btnMatematicas_Click(object sender, EventArgs e)
        {

            Materias materias = new Materias();
            var dt = materias.ObtenerNotasPorMateria(Session.CarnetEstudiante, "Matemáticas");


            dgvNotas.DataSource = dt;
        }
        private void MostrarNotasPorMateria(string nombreMateria)
        {
            if (Session.CarnetEstudiante == 0)
            {
                return;
            }

            Materias materias = new Materias();
            DataTable dt = materias.ObtenerNotasPorMateria(Session.CarnetEstudiante, nombreMateria);

            if (dt.Rows.Count == 0)
            {
                dgvNotas.Visible = false;
                return;
            }

            dgvNotas.DataSource = dt;
            dgvNotas.AutoResizeColumns();
            dgvNotas.Visible = true;
        }


        private void btnLenguaje_Click(object sender, EventArgs e)
        {
            MostrarNotasPorMateria("Lenguaje");
        }

        private void btnCiencias_Click(object sender, EventArgs e)
        {
            MostrarNotasPorMateria("Ciencias");
        }

        private void btnSociales_Click(object sender, EventArgs e)
        {
            MostrarNotasPorMateria("Sociales");
        }

        private void btnIngles_Click(object sender, EventArgs e)
        {
            MostrarNotasPorMateria("Inglés");
        }

        private void btnAreaTecnica_Click(object sender, EventArgs e)
        {
            MostrarNotasPorMateria("Area Tecnica");
        }



    }

}
