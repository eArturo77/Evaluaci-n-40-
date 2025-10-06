using System;
using System.Data;
using System.Data.SqlClient;
using Modelo.Conexion;

namespace Modelo.Entidades
{
    public class Materias
    {
        private readonly ConexionDB conexionDB = new ConexionDB();

        // Cargar materias asignadas a un profesor
        public DataTable CargarMateriasPorProfesor(int idMaestro)
        {
            using (SqlConnection conn = ConexionDB.Conectar())
            {
                string consulta = @"
                    SELECT M.idMateria, M.nombreMateria, MM.Tema, MM.tipo, MM.descripcion
                    FROM MaestroMateria MM
                    INNER JOIN Materias M ON MM.idMateria = M.idMateria
                    WHERE MM.idUsuario = @idMaestro";  // Cambiado a idUsuario si estás usando ese campo

                SqlCommand cmd = new SqlCommand(consulta, conn);
                cmd.Parameters.AddWithValue("@idMaestro", idMaestro);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }


        public DataTable ObtenerNotasPorMateria(int idEstudiante, string nombreMateria)
        {
            using (SqlConnection con = ConexionDB.Conectar())
            {
                string query = @"
                    SELECT n.nota, n.tema, n.descripcion
                    FROM EstudianteMateriaNota emn
                    INNER JOIN Materias m ON emn.idMateria = m.idMateria
                    INNER JOIN Notas n ON emn.idNota = n.idNota
                    WHERE emn.idEstudiante = @idEstudiante AND m.nombreMateria = @nombreMateria;
                ";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@idEstudiante", idEstudiante);
                cmd.Parameters.AddWithValue("@nombreMateria", nombreMateria);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
    }
}
