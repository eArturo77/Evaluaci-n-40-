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

namespace Vistas_.Formularios
{
    public partial class frmPerfilP : Form
    {
        public frmPerfilP()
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

        private void btnCursos_Click(object sender, EventArgs e)
        {
            frmCursosP formularioNotas = new frmCursosP();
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

        private void frmPerfilP_Load(object sender, EventArgs e)
        {
            RedondearPanel(pnlCarnet, 40);
            RedondearPanel(pnlNie, 40);
            RedondearPanel(pnlCorreo, 40);
            RedondearPanel(pnlGrado, 40);
            RedondearPanel(pnlSeccion, 40);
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
    }
}
