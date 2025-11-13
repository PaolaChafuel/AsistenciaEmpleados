using System;
using System.Windows.Forms;
using AsistenciaEmpleados.Controladores;
using AsistenciaEmpleados.Modelos;

namespace AsistenciaEmpleados.Vistas.Dashboard
{
    public partial class frm_dashboard : Form
    {
        private readonly Empleado_Controller _controller = new Empleado_Controller();

        public frm_dashboard()
        {
            InitializeComponent();
        }

        private void frm_dashboard_Load(object sender, EventArgs e)
        {
            CargarEmpleados();
        }

        // Cargar empleados en el DataGridView
        private void CargarEmpleados()
        {
            try
            {
                dgvEmpleados.DataSource = _controller.ObtenerEmpleados();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los empleados: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Insertar empleado
        private void btnInsertar_Click(object sender, EventArgs e)
        {
            // Validar campos vacíos
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtCedula.Text) ||
                string.IsNullOrWhiteSpace(txtIdTurno.Text))
            {
                MessageBox.Show("Debe completar todos los campos antes de insertar.", "Campos Vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar ID de turno
            if (!int.TryParse(txtIdTurno.Text, out int idTurnoValido))
            {
                MessageBox.Show("El ID de Turno debe ser un número entero válido.", "Error de Entrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Empleado_Model emp = new Empleado_Model
                {
                    Nombre = txtNombre.Text.Trim(),
                    Apellido = txtApellido.Text.Trim(),
                    Cedula = txtCedula.Text.Trim(),
                    IdTurno = idTurnoValido
                };

                _controller.InsertarEmpleado(emp);
                MessageBox.Show("Empleado agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarEmpleados();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar en la base de datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Eliminar empleado
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int idEliminarValido))
            {
                MessageBox.Show("Debe ingresar un ID de Empleado válido para eliminar.", "Error de Entrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Confirmar eliminación
            var confirm = MessageBox.Show("¿Está seguro de eliminar este empleado?", "Confirmar Eliminación",
                                          MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.No)
                return;

            try
            {
                _controller.EliminarEmpleado(idEliminarValido);
                MessageBox.Show("Empleado eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarEmpleados();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar en la base de datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Recargar lista de empleados
        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            CargarEmpleados();
        }

        // Método auxiliar para limpiar los campos de texto
        private void LimpiarCampos()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtCedula.Clear();
            txtIdTurno.Clear();
            txtNombre.Focus();
        }
    }
}
