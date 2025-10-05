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
using Vistas.Clases;

namespace Vistas_.Formularios
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmInicio_Load(object sender, EventArgs e)
        {
            RedondearPanel(pnlLogin,40);
            RedondearPanel(pnlCorreo, 40);
            RedondearPanel(pnlContraseña,40);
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

                LoginService loginService = new LoginService();
                string rol = loginService.VerificarCredenciales(correo, contrasena);

                if (rol != null)
                {
                    Session.RolUsuario = rol;

                    if (rol == "Administrador")
                    {
                        new frmSeleccionAdmin().Show();
                        this.Hide();
                        MessageBox.Show("¡Bienvenido! Rol: Administrador");
                    }
                    else if (rol == "Maestro")
                    {
                        new frmInicioP().Show();
                        this.Hide();
                        MessageBox.Show("¡Bienvenido! Rol: Maestro");
                    }
                    else if (rol == "Estudiante")
                    {
                        new frmInicio().Show();
                        this.Hide();
                        MessageBox.Show("¡Bienvenido! Rol: Estudiante");
                    }
                    else
                    {
                        MessageBox.Show("Rol no reconocido.");
                    }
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
