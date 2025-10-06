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
    public partial class frmAños : Form
    {
        public frmAños()
        {
            InitializeComponent();
        }

        private void btnPrimerAño_Click(object sender, EventArgs e)
        {
            frmSeccionA formulario = new frmSeccionA(1); 
            formulario.Show();
            this.Hide();
        }

        private void frmAños_Load(object sender, EventArgs e)
        {

        }

        private void btnSegundoAño_Click(object sender, EventArgs e)
        {
            frmSeccionA formulario = new frmSeccionA(2); 
            formulario.Show();
            this.Hide();
        }

        private void btnTercerAño_Click(object sender, EventArgs e)
        {
            frmSeccionA formulario = new frmSeccionA(3); 
            formulario.Show();
            this.Hide();
        }
    }
}
