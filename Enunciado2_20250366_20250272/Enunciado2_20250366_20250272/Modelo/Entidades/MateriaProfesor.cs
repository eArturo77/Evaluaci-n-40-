using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Modelo.Conexion;

namespace Modelo.Entidades
{
    public class MateriaProfesor
    {
        private static int IdUsuario => Session.IdUsuario;

        public static DataTable CargarMaterias()
        {
            using (SqlConnection con = ConexionDB.Conectar())
            {


                string comando = @"
                    SELECT 
                        m.idMateria, 
                        m.nombreMateria, 
                        mm.Tema, 
                        mm.tipo, 
                        mm.descripcion
                    FROM MaestroMateria mm
                    INNER JOIN Materias m ON mm.idMateria = m.idMateria
                    WHERE mm.idUsuario = @idUsuario";

                SqlCommand cmd = new SqlCommand(comando, con);
                cmd.Parameters.AddWithValue("@idUsuario", IdUsuario);

                SqlDataAdapter ad = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                ad.Fill(dt);
                return dt;
            }
        }

        public static bool AgregarMateria(string tema, string tipo, string descripcion)
        {
            using (SqlConnection con = ConexionDB.Conectar())
            {
                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    int idUsuario = Session.IdUsuario;

                    // Buscar el ID de la materia "Matemáticas"
                    string buscarMateria = "SELECT idMateria FROM Materias WHERE nombreMateria = 'Matemáticas'";
                    SqlCommand cmdBuscar = new SqlCommand(buscarMateria, con, tran);
                    object resultado = cmdBuscar.ExecuteScalar();

                    if (resultado == null)
                    {
                        MessageBox.Show("La materia 'Matemáticas' no existe en la base de datos.");
                        tran.Rollback();
                        return false;
                    }

                    int idMateria = Convert.ToInt32(resultado);

                    // Insertar nuevo tema para ese profesor en MaestroMateria
                    string insertRelacion = @"
                INSERT INTO MaestroMateria (idUsuario, idMateria, Tema, tipo, descripcion)
                VALUES (@idUsuario, @idMateria, @tema, @tipo, @descripcion);";

                    SqlCommand cmdInsert = new SqlCommand(insertRelacion, con, tran);
                    cmdInsert.Parameters.AddWithValue("@idUsuario", idUsuario);
                    cmdInsert.Parameters.AddWithValue("@idMateria", idMateria);
                    cmdInsert.Parameters.AddWithValue("@tema", tema);
                    cmdInsert.Parameters.AddWithValue("@tipo", tipo);
                    cmdInsert.Parameters.AddWithValue("@descripcion", descripcion);
                    cmdInsert.ExecuteNonQuery();

                    tran.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Error al agregar materia/tema: " + ex.Message);
                    return false;
                }
            }
        }



        public static bool EditarMateria(int idMateria, string tema, string tipo, string descripcion)
        {
            using (SqlConnection con = ConexionDB.Conectar())
            {


                string query = @"
                    UPDATE MaestroMateria
                    SET Tema = @Tema,
                        tipo = @Tipo,
                        descripcion = @Descripcion
                    WHERE idMateria = @idMateria AND idUsuario = @idUsuario";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Tema", tema);
                cmd.Parameters.AddWithValue("@Tipo", tipo);
                cmd.Parameters.AddWithValue("@Descripcion", descripcion);
                cmd.Parameters.AddWithValue("@idMateria", idMateria);
                cmd.Parameters.AddWithValue("@idUsuario", IdUsuario);

                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }

        public static bool EliminarMateriaDelProfesor(int idMateria)
        {
            using (SqlConnection con = ConexionDB.Conectar())
            {
                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    string deleteRelacion = @"
                        DELETE FROM MaestroMateria
                        WHERE idUsuario = @idUsuario AND idMateria = @idMateria";

                    SqlCommand cmd1 = new SqlCommand(deleteRelacion, con, tran);
                    cmd1.Parameters.AddWithValue("@idUsuario", IdUsuario);
                    cmd1.Parameters.AddWithValue("@idMateria", idMateria);
                    cmd1.ExecuteNonQuery();

                    string checkExistencia = @"
                        SELECT COUNT(*) FROM MaestroMateria WHERE idMateria = @idMateria";

                    SqlCommand cmdCheck = new SqlCommand(checkExistencia, con, tran);
                    cmdCheck.Parameters.AddWithValue("@idMateria", idMateria);

                    int count = (int)cmdCheck.ExecuteScalar();

                    if (count == 0)
                    {
                        string deleteMateria = "DELETE FROM Materias WHERE idMateria = @idMateria";
                        SqlCommand cmdDelete = new SqlCommand(deleteMateria, con, tran);
                        cmdDelete.Parameters.AddWithValue("@idMateria", idMateria);
                        cmdDelete.ExecuteNonQuery();
                    }

                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                    return false;
                }
            }
        }
        // Método para traer temas del profesor actual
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

        

    }
}
