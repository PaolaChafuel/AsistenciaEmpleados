using AsistenciaEmpleados.Config;
using Microsoft.Data.SqlClient;
using System.Windows.Forms; // Asegúrate de tener este 'using' si no está implícito
using AsistenciaEmpleados.Vistas.Dashboard; // Asegúrate de tener este 'using' para el Dashboard

namespace AsistenciaEmpleados.Vistas
{
    public partial class Bienvenida : Form
    {
        public Bienvenida()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Lógica si es necesaria
        }

        private void btn_Salir_Click(object sender, EventArgs e)
        {
            // Cierra la aplicación
            this.Close();
        }

        private void btn_Ingresar_Click(object sender, EventArgs e)
        {
            Conexion cn = new Conexion();
            using (SqlConnection conexionSQL = cn.CrearConexion())
            {
                try
                {
                    conexionSQL.Open();
                    MessageBox.Show("✅ Conexión exitosa a la base de datos AsistenciaDB.",
                        "Conexión Correcta", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Hide();
                    frm_dashboard dashboard = new frm_dashboard();
                    dashboard.Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("❌ Error al conectar con la base de datos:\n" + ex.Message,
                        "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {
            // Lógica si es necesaria
        }

        private void Bienvenida_Load(object sender, EventArgs e)
        {
            // Lógica de carga del formulario si es necesaria
        }
    }
}
