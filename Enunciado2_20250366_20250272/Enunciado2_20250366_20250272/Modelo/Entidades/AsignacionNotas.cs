using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Modelo.Conexion;
using System.Data.SqlClient;
using System.Data;

namespace Modelo.Entidades
{
    public class AsignacionNotas
    {
        public static DataTable CargarTemasYEstudiantesDelProfesor()
        {
            using (SqlConnection con = ConexionDB.Conectar())
            {

                string consulta = @"
                SELECT 
                mm.idMateria,
                mm.Tema,
                mm.tipo,
                mm.descripcion,
                e.idEstudiante,
                e.nombreEstudiante,
                g.grado,
                s.nombreSeccion
                FROM MaestroMateria mm
                INNER JOIN Maestros m ON mm.idUsuario = m.idUsuario
                INNER JOIN Estudiantes e ON e.idGrado = m.idGrado AND e.idSeccion = m.idSeccion
                INNER JOIN Grado g ON e.idGrado = g.idGrado
                INNER JOIN Seccion s ON e.idSeccion = s.idSeccion
                WHERE mm.idUsuario = @idProfesor;
                ";

                SqlCommand cmd = new SqlCommand(consulta, con);
                cmd.Parameters.AddWithValue("@idProfesor", Session.IdUsuario);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }


        public static int InsertarNota(int valor, string tema, string descripcion)
        {
            using (SqlConnection con = ConexionDB.Conectar())
            {
                string query = @"INSERT INTO Notas (nota, tema, descripcion) 
                         OUTPUT INSERTED.idNota
                         VALUES (@nota, @tema, @descripcion)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nota", valor);
                cmd.Parameters.AddWithValue("@tema", tema);
                cmd.Parameters.AddWithValue("@descripcion", descripcion);
                return (int)cmd.ExecuteScalar();
            }


        }

        public static bool InsertarEstudianteNota(int idEstudiante, int idMateria, int idNota)
        {
            using (SqlConnection con = ConexionDB.Conectar())
            {
                string query = @"INSERT INTO EstudianteMateriaNota (idEstudiante, idMateria, idNota)
                         VALUES (@idEstudiante, @idMateria, @idNota)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@idEstudiante", idEstudiante);
                cmd.Parameters.AddWithValue("@idMateria", idMateria);
                cmd.Parameters.AddWithValue("@idNota", idNota);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool AsignarNota(int idEstudiante, int idMateria, int nota, string tema, string descripcion)
        {
            using (SqlConnection con = ConexionDB.Conectar())
            {


                SqlTransaction transaccion = con.BeginTransaction();

                try
                {
                    // 1. Insertar nota
                    string insertarNota = @"INSERT INTO Notas (nota, tema, descripcion) VALUES (@nota, @tema, @descripcion);
                                    SELECT SCOPE_IDENTITY();";

                    SqlCommand cmdNota = new SqlCommand(insertarNota, con, transaccion);
                    cmdNota.Parameters.AddWithValue("@nota", nota);
                    cmdNota.Parameters.AddWithValue("@tema", tema);
                    cmdNota.Parameters.AddWithValue("@descripcion", descripcion);
                    int idNota = Convert.ToInt32(cmdNota.ExecuteScalar());

                    // 2. Insertar relación estudiante - materia - nota
                    string insertarRelacion = @"INSERT INTO EstudianteMateriaNota (idEstudiante, idMateria, idNota)
                                        VALUES (@idEstudiante, @idMateria, @idNota);";

                    SqlCommand cmdRelacion = new SqlCommand(insertarRelacion, con, transaccion);
                    cmdRelacion.Parameters.AddWithValue("@idEstudiante", idEstudiante);
                    cmdRelacion.Parameters.AddWithValue("@idMateria", idMateria);
                    cmdRelacion.Parameters.AddWithValue("@idNota", idNota);
                    cmdRelacion.ExecuteNonQuery();

                    transaccion.Commit();
                    return true;
                }
                catch
                {
                    transaccion.Rollback();
                    return false;
                }
            }
        }

    }
}
