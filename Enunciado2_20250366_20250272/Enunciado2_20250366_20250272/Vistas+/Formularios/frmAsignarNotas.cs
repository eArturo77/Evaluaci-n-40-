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
using Modelo.Conexion;
using Modelo.Entidades;

namespace Vistas_.Formularios
{
    public partial class frmAsignarNotas : Form
    {
        public frmAsignarNotas()
        {
            InitializeComponent();
        }

        private void frmAsignarNotas_Load(object sender, EventArgs e)
        {
            dgvAsignarNotas.DataSource = null;
            dgvAsignarNotas.DataSource = AsignacionNotas.CargarTemasYEstudiantesDelProfesor();

 
            if (dgvAsignarNotas.Columns.Contains("idMateria"))
                dgvAsignarNotas.Columns["idMateria"].Visible = false;
        }

        public static DataTable ObtenerTemasPorProfesor(int idUsuario)
        {
            using (SqlConnection con = ConexionDB.Conectar())
            {
                string query = @"
            SELECT mm.idMateria, mm.Tema, m.nombreMateria
            FROM MaestroMateria mm
            INNER JOIN Materias m ON mm.idMateria = m.idMateria
            WHERE mm.idUsuario = @idUsuario";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@idUsuario", idUsuario);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }


        private int idEstudianteSeleccionado = -1;
        private int idMateriaSeleccionada = -1;
        private void dgvAsignarNotas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvAsignarNotas.Rows[e.RowIndex];
                idEstudianteSeleccionado = Convert.ToInt32(fila.Cells["idEstudiante"].Value);
                idMateriaSeleccionada = Convert.ToInt32(fila.Cells["idMateria"].Value);
                lblEstudiante.Text = fila.Cells["nombreEstudiante"].Value.ToString();
                lblTema.Text = fila.Cells["Tema"].Value.ToString();
            }
        }

        private void btnAñadir_Click(object sender, EventArgs e)
        {
            if (idEstudianteSeleccionado == -1 || idMateriaSeleccionada == -1)
            {
                MessageBox.Show("Seleccione un estudiante y un tema.");
                return;
            }

            if (!int.TryParse(txtNota.Text.Trim(), out int nota) || nota < 0 || nota > 10)
            {
                MessageBox.Show("Ingrese una nota válida entre 0 y 10.");
                return;
            }

            string tema = lblTema.Text;
            string descripcion = txtDescripcion.Text.Trim();

            if (AsignacionNotas.AsignarNota(idEstudianteSeleccionado, idMateriaSeleccionada, nota, tema, descripcion))
            {
                MessageBox.Show("Nota asignada correctamente.");
            }
            else
            {
                MessageBox.Show("Error al asignar la nota.");
            }
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            frmInicio formularioNotas = new frmInicio();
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
