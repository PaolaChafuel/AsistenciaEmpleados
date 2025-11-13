using Microsoft.Data.SqlClient;
using AsistenciaEmpleados.Config;
using AsistenciaEmpleados.Modelos;
using System.Data;

namespace AsistenciaEmpleados.Controladores
{
    public class Empleado_Controller
    {
        private readonly Conexion _cn = new Conexion();

        public DataTable ObtenerEmpleados()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = _cn.CrearConexion())
            {
                string query = "SELECT * FROM Empleados";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public void InsertarEmpleado(Empleado_Model emp)
        {
            using (SqlConnection conn = _cn.CrearConexion())
            {
                string query = "INSERT INTO Empleados (Nombre, Apellido, Cedula, IdTurno) " +
                               "VALUES (@Nombre, @Apellido, @Cedula, @IdTurno)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Nombre", emp.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", emp.Apellido);
                cmd.Parameters.AddWithValue("@Cedula", emp.Cedula);
                cmd.Parameters.AddWithValue("@IdTurno", emp.IdTurno);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarEmpleado(int id)
        {
            using (SqlConnection conn = _cn.CrearConexion())
            {
                string query = "DELETE FROM Empleados WHERE IdEmpleado = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
