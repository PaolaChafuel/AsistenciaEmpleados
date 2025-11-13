using Microsoft.Data.SqlClient;
using System.Windows.Forms; // <-- asegúrate de tener este using

namespace AsistenciaEmpleados.Config
{
    public class Conexion
    {
        private readonly string cadena =
            "Server=LAPTOP-RJI9MC23;Database=AsistenciaDB;User Id=sa;Password=123;TrustServerCertificate=True;";

        public SqlConnection CrearConexion()
        {
            return new SqlConnection(cadena);
        }

        public SqlConnection Conectar()
        {
            SqlConnection cn = CrearConexion();
            try
            {
                cn.Open();
                return cn;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al conectar con la base de datos:\n" + ex.Message,
                    "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null; // Evita retornar una conexión no válida
            }
        }
    }
}
