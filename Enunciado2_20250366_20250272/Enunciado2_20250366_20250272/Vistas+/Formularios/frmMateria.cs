using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Modelo.Entidades;

namespace Vistas_.Formularios
{
    public partial class frmMateria : Form
    {
        private int idMateriaSeleccionada = -1; // Para almacenar la materia seleccionada

        public frmMateria()
        {
            InitializeComponent();
        }

        private void btnInicio_Click(object sender, EventArgs e)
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

        private void frmMateria_Load(object sender, EventArgs e)
        {
            cbTipo.Items.Clear();
            cbTipo.Items.AddRange(new string[] { "Examen", "Tarea Cotidiana", "Laboratorio" });
            MostrarMateria();
            RedondearPanel(pnlMaterias, 40);
        }

        private void MostrarMateria()
        {
            dgvMaterias.DataSource = null;
            dgvMaterias.DataSource = MateriaProfesor.CargarMaterias();

            if (dgvMaterias.Columns.Contains("idMateria"))
                dgvMaterias.Columns["idMateria"].Visible = false;

            LimpiarCampos();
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

        private void btnAñadir_Click(object sender, EventArgs e)
        {

            string tema = txtTema.Text.Trim();
            string tipo = cbTipo.Text.Trim();
            string descripcion = txtDescripcion.Text.Trim();


            if (MateriaProfesor.AgregarMateria(tema, tipo, descripcion))
            {
                MessageBox.Show("Materia agregada correctamente.");
                MostrarMateria();
            }
            else
            {
                MessageBox.Show("Error al agregar la materia.");
            }
        }

        private void dgvMaterias_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                idMateriaSeleccionada = Convert.ToInt32(dgvMaterias.Rows[e.RowIndex].Cells["idMateria"].Value);
                txtTema.Text = dgvMaterias.Rows[e.RowIndex].Cells["Tema"].Value?.ToString();
                cbTipo.Text = dgvMaterias.Rows[e.RowIndex].Cells["tipo"].Value?.ToString();
                txtDescripcion.Text = dgvMaterias.Rows[e.RowIndex].Cells["descripcion"].Value?.ToString();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idMateriaSeleccionada == -1)
            {
                MessageBox.Show("Por favor, seleccione una materia para editar.");
                return;
            }

            string tema = txtTema.Text.Trim();
            string tipo = cbTipo.Text.Trim();
            string descripcion = txtDescripcion.Text.Trim();

            if (MateriaProfesor.EditarMateria(idMateriaSeleccionada, tema, tipo, descripcion))
            {
                MessageBox.Show("Materia actualizada correctamente.");
                MostrarMateria();
            }
            else
            {
                MessageBox.Show("Error al actualizar la materia.");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idMateriaSeleccionada == -1)
            {
                MessageBox.Show("Por favor, seleccione una materia para eliminar.");
                return;
            }

            if (MessageBox.Show("¿Estás seguro de eliminar esta materia?", "Confirmación", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (MateriaProfesor.EliminarMateriaDelProfesor(idMateriaSeleccionada))
                {
                    MessageBox.Show("Materia eliminada correctamente.");
                    MostrarMateria();
                }
                else
                {
                    MessageBox.Show("Error al eliminar la materia.");
                }
            }
        }

        private void LimpiarCampos()
        {
            idMateriaSeleccionada = -1;
            txtTema.Clear();
            cbTipo.SelectedIndex = -1;
            txtDescripcion.Clear();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtDescripcion.Clear();
            txtTema.Clear();
            cbTipo.Items.Clear();
        }

        private void btnAsignar_Click(object sender, EventArgs e)
        {
            frmAsignarNotas formularioNotas = new frmAsignarNotas();
            formularioNotas.FormClosed += (s, args) => this.Show();
            formularioNotas.Show();
            this.Hide();
        }
    }
}
