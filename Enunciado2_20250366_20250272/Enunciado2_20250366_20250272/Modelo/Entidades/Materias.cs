using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using Modelo.Conexion;
using System.Windows.Forms;

namespace Modelo.Entidades
{
    public class Materias
    {


        private readonly ConexionDB conexionDB = new ConexionDB();

        public DataTable ObtenerNotasPorMateria(int idEstudiante, string nombreMateria)
        {
            using (SqlConnection conn = ConexionDB.Conectar())
            {
                string consulta = @"
                SELECT M.nombreMateria, N.tema, N.descripcion, N.nota
                FROM EstudianteMateriaNota EMN
                INNER JOIN Notas N ON EMN.idNota = N.idNota
                INNER JOIN Materias M ON EMN.idMateria = M.idMateria
                WHERE EMN.idEstudiante = @idEstudiante AND M.nombreMateria = @nombreMateria";

                SqlCommand cmd = new SqlCommand(consulta, conn);
                cmd.Parameters.AddWithValue("@idEstudiante", idEstudiante);
                cmd.Parameters.AddWithValue("@nombreMateria", nombreMateria);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

    }
}

