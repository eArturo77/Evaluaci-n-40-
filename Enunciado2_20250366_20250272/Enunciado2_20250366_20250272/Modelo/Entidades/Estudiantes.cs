using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Modelo.Conexion;
using System.Data.SqlClient;



namespace Modelo.Entidades
{
    public class Estudiantes
    {
        public static DataTable CargarEstudiantes()
        {
            SqlConnection con = ConexionDB.Conectar();
            string comando = @"
                SELECT 
                 e.idEstudiante, 
                 e.nombreEstudiante,
                u.email AS Correo,
                esp.nombreEspecialidad AS Especialidad,
                s.nombreSeccion AS Seccion,
                g.grado AS Grado
                FROM Estudiantes e
                INNER JOIN Usuarios u ON e.idUsuario = u.idUsuario
                INNER JOIN Especialidad esp ON e.idEspecialidad = esp.idEspecialidad
                INNER JOIN Seccion s ON e.idSeccion = s.idSeccion
                INNER JOIN Grado g ON e.idGrado = g.idGrado
                ";
            SqlDataAdapter ad = new SqlDataAdapter(comando, con);
            DataTable dt = new DataTable();
            ad.Fill(dt);
            return dt;
        }

       

    }
}