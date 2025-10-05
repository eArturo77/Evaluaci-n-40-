using System;
using System.Data.SqlClient;

namespace Modelo.Entidades
{

    public static class Session
    {
        public static int IdUsuario { get; set; }
        public static int CarnetEstudiante { get; set; }
        public static string RolUsuario { get; set; }
        public static string NombreEstudiante { get; set; }
        public static string Seccion { get; set; }

    }

    public class LoginService
    {
        private readonly string _cadenaConexion = "server = DESKTOP-TCJKT2C\\SQLEXPRESS; database = PortalEstudiantil; integrated security = true";

        public string VerificarCredenciales(string email, string contrasena)
        {
            using (SqlConnection conexion = new SqlConnection(_cadenaConexion))
            {
                conexion.Open();

                string consulta = @"
                SELECT U.idUsuario, R.nombreRol, E.idEstudiante AS carnet, E.nombreEstudiante, S.nombreSeccion
                FROM Usuarios U
                INNER JOIN RolUsuarios R ON U.idRolUsuario = R.idRol
                LEFT JOIN Estudiantes E ON E.idUsuario = U.idUsuario
                LEFT JOIN Seccion S ON E.idSeccion = S.idSeccion
                WHERE U.email = @Email AND U.contrasena = @Contrasena
                ";

                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@Email", email);
                comando.Parameters.AddWithValue("@Contrasena", contrasena);

                SqlDataReader lector = comando.ExecuteReader();

                if (lector.Read())
                {
                    Session.RolUsuario = lector["nombreRol"].ToString();
                    Session.IdUsuario = Convert.ToInt32(lector["idUsuario"]);

                    if (Session.RolUsuario == "Estudiante")
                    {
                        Session.CarnetEstudiante = lector["carnet"] == DBNull.Value ? 0 : Convert.ToInt32(lector["carnet"]);
                        Session.NombreEstudiante = lector["nombreEstudiante"].ToString();
                        Session.Seccion = lector["nombreSeccion"].ToString();
                    }

                    return Session.RolUsuario;
                }

                // Esto asegura que si no se encontró el usuario, devuelve null
                return null;
            }
        }


    }
}

