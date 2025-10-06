using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Modelo.Conexion;

namespace Modelo.Entidades
{
    public static class Session
    {
        // Datos comunes
        public static int IdUsuario { get; set; }
        public static string Correo { get; set; }
        public static string RolUsuario { get; set; }

        // Datos del estudiante
        public static int CarnetEstudiante { get; set; }
        public static string Nie { get; set; }
        public static string NombreEstudiante { get; set; }
        public static string Grado { get; set; }
        public static string Especialidad { get; set; }
        public static string Seccion { get; set; }

        // Datos del maestro
        public static int IdMaestro { get; set; }
        public static string NombreProfesor { get; set; }
        public static int IdSeccionMaestro { get; set; }
        public static int IdGradoMaestro { get; set; }
        public static string Materia { get; set; }
    }

    public static class LoginService
    {
        private static readonly string _cadenaConexion =
            "server=DESKTOP-TCJKT2C\\SQLEXPRESS; database=PortalEstudiantil; integrated security=true";

        public static string VerificarCredenciales(string email, string contrasena)
        {
            using (SqlConnection conexion = new SqlConnection(_cadenaConexion))
            {
                conexion.Open();

                string consulta = @"
        SELECT 
            U.idUsuario,
            U.email,
            R.nombreRol,
            E.idEstudiante AS carnet,
            E.nombreEstudiante,
            S.nombreSeccion,
            G.grado,
            Esp.nombreEspecialidad
        FROM Usuarios U
        INNER JOIN RolUsuarios R ON U.idRolUsuario = R.idRol
        LEFT JOIN Estudiantes E ON E.idUsuario = U.idUsuario
        LEFT JOIN Seccion S ON E.idSeccion = S.idSeccion
        LEFT JOIN Grado G ON E.idGrado = G.idGrado
        LEFT JOIN Especialidad Esp ON E.idEspecialidad = Esp.idEspecialidad
        WHERE U.email = @Email AND U.contrasena = @Contrasena;";

                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@Email", email);
                comando.Parameters.AddWithValue("@Contrasena", contrasena);

                SqlDataReader lector = comando.ExecuteReader();

                if (!lector.Read())
                    return null;


                Session.IdUsuario = Convert.ToInt32(lector["idUsuario"]);
                Session.Correo = lector["email"].ToString();
                Session.RolUsuario = lector["nombreRol"].ToString();


                if (Session.RolUsuario == "Estudiante")
                {
                    Session.CarnetEstudiante = lector["carnet"] == DBNull.Value ? 0 : Convert.ToInt32(lector["carnet"]);
                    Session.NombreEstudiante = lector["nombreEstudiante"].ToString();
                    Session.Seccion = lector["nombreSeccion"].ToString();
                    Session.Grado = lector["grado"].ToString();
                    Session.Especialidad = lector["nombreEspecialidad"].ToString();
                }

                lector.Close();


                if (Session.RolUsuario == "Maestro")
                {
                    string maestroQuery = @"
                    SELECT idMaestro, nombre, idSeccion, idGrado
                    FROM Maestros
                    WHERE idUsuario = @IdUsuario;
                    ";

                    SqlCommand cmdMaestro = new SqlCommand(maestroQuery, conexion);
                    cmdMaestro.Parameters.AddWithValue("@IdUsuario", Session.IdUsuario);

                    SqlDataReader lectorMaestro = cmdMaestro.ExecuteReader();
                    if (lectorMaestro.Read())
                    {
                        Session.IdMaestro = Convert.ToInt32(lectorMaestro["idMaestro"]);
                        Session.NombreProfesor = lectorMaestro["nombre"].ToString();
                        Session.IdSeccionMaestro = Convert.ToInt32(lectorMaestro["idSeccion"]);
                        Session.IdGradoMaestro = Convert.ToInt32(lectorMaestro["idGrado"]);
                    }
                    lectorMaestro.Close();

                    string materiasQuery = @"
                    SELECT m.nombreMateria
                    FROM MaestroMateria mm
                    INNER JOIN Materias m ON mm.idMateria = m.idMateria
                    WHERE mm.idUsuario = @IdUsuario;
                    ";

                    SqlCommand cmdMaterias = new SqlCommand(materiasQuery, conexion);
                    cmdMaterias.Parameters.AddWithValue("@IdUsuario", Session.IdUsuario);

                    SqlDataReader lectorMaterias = cmdMaterias.ExecuteReader();
                    List<string> materias = new List<string>();

                    while (lectorMaterias.Read())
                        materias.Add(lectorMaterias["nombreMateria"].ToString());

                    lectorMaterias.Close();
                    Session.Materia = string.Join(", ", materias);
                }

                return Session.RolUsuario;
            }
        }

    }
}
