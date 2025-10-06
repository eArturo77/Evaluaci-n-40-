using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Modelo.Entidades;

namespace Vistas_.Formularios
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            RedondearPanel(pnlLogin, 40);
            RedondearPanel(pnlCorreo, 40);
            RedondearPanel(pnlContraseña, 40);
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

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            try
            {
                string correo = txtCorreo.Text.Trim();
                string contrasena = txtContraseña.Text.Trim();

                // Usamos el método estático directamente
                string rol = LoginService.VerificarCredenciales(correo, contrasena);

                if (!string.IsNullOrEmpty(rol))
                {
                    // Mensaje antes de ocultar el formulario
                    MessageBox.Show($"¡Bienvenido! Rol: {rol}");

                    if (rol == "Administrador")
                    {
                        new frmSeleccionAdmin().Show();
                    }
                    else if (rol == "Maestro")
                    {
                        new frmInicioP().Show();
                    }
                    else if (rol == "Estudiante")
                    {
                        new frmInicio().Show();
                    }
                    else
                    {
                        MessageBox.Show("Rol no reconocido.");
                        return;
                    }

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Correo o contraseña incorrectos.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar: " + ex.Message);
            }
        }
    }
}
