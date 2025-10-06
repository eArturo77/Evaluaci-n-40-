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
    public partial class frmSeccionA : Form
    {
        private int _idGrado;
        public frmSeccionA()
        {
            InitializeComponent();
        }

        public frmSeccionA(int idGrado) : this()
        {
            _idGrado = idGrado;
        }

        private void btnMateria_Click(object sender, EventArgs e)
        {
            frmMateria formularioNotas = new frmMateria();
            formularioNotas.FormClosed += (s, args) => this.Show();
            formularioNotas.Show();
            this.Hide();
        }

        private void frmSeccionA_Load(object sender, EventArgs e)
        {
            if (_idGrado != 0)
            {
                CargarEstudiantesPorGrado(_idGrado);
            }
            else
            {
                CargarEstudiantesDeMiSeccion(dgvEstudiantes);
            }

            if (Session.RolUsuario == "Maestro")
            {
                CargarEstudiantesPorSeccion();
            }

        }
        private void CargarEstudiantesPorGrado(int idGrado)
        {
            using (SqlConnection conexion = ConexionDB.Conectar())
            {
                string consulta = @"
            SELECT 
                E.nombreEstudiante AS [Nombre Estudiante],
                U.email AS [Correo],
                Esp.nombreEspecialidad AS [Especialidad],
                S.nombreSeccion AS [Sección],
                G.grado AS [Grado]
            FROM Estudiantes E
            INNER JOIN Usuarios U ON E.idUsuario = U.idUsuario
            INNER JOIN Especialidad Esp ON E.idEspecialidad = Esp.idEspecialidad
            INNER JOIN Seccion S ON E.idSeccion = S.idSeccion
            INNER JOIN Grado G ON E.idGrado = G.idGrado
            WHERE E.idGrado = @IdGrado AND E.idSeccion = @IdSeccion;
        ";

                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@IdGrado", idGrado);
                    comando.Parameters.AddWithValue("@IdSeccion", Session.IdSeccionMaestro);

                    SqlDataAdapter adaptador = new SqlDataAdapter(comando);
                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);

                    dgvEstudiantes.DataSource = tabla;
                }
            }
        }



        private void MostrarEstudiantes()
        {
            dgvEstudiantes.DataSource = null;
            dgvEstudiantes.DataSource = Estudiantes.CargarEstudiantes();
            if (dgvEstudiantes.Columns.Contains("idEstudiante"))
            {
                dgvEstudiantes.Columns["idEstudiante"].Visible = false;
            }
        }
        public static void CargarEstudiantesDeMiSeccion(DataGridView dataGrid)
        {
            int idSeccion = Session.IdSeccionMaestro;

            string query = @"
            SELECT 
                E.idEstudiante AS Carnet,
                E.nombreEstudiante AS Nombre,
                G.grado AS Grado,
                Esp.nombreEspecialidad AS Especialidad
            FROM Estudiantes E
            INNER JOIN Grado G ON E.idGrado = G.idGrado
            INNER JOIN Especialidad Esp ON E.idEspecialidad = Esp.idEspecialidad
            WHERE E.idSeccion = @idSeccion;
        ";

            using (SqlConnection conexion = ConexionDB.Conectar())
            {


                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@idSeccion", idSeccion);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGrid.DataSource = dt;
                }
            }
        }
        private void CargarEstudiantesPorSeccion()
        {
            using (SqlConnection conexion = ConexionDB.Conectar())
            {
                string consulta = @"
            SELECT 
                E.nombreEstudiante AS [Nombre Estudiante],
                U.email AS [Correo],
                Esp.nombreEspecialidad AS [Especialidad],
                S.nombreSeccion AS [Sección],
                G.grado AS [Grado]
            FROM Estudiantes E
            INNER JOIN Usuarios U ON E.idUsuario = U.idUsuario
            INNER JOIN Especialidad Esp ON E.idEspecialidad = Esp.idEspecialidad
            INNER JOIN Seccion S ON E.idSeccion = S.idSeccion
            INNER JOIN Grado G ON E.idGrado = G.idGrado
            WHERE E.idSeccion = @IdSeccion;
        ";

                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@IdSeccion", Session.IdSeccionMaestro);

                    SqlDataAdapter adaptador = new SqlDataAdapter(comando);
                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);

                    dgvEstudiantes.DataSource = tabla;
                }
            }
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
    }

}


