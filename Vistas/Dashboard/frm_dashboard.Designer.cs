namespace AsistenciaEmpleados.Vistas.Dashboard
{
    partial class frm_dashboard
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben eliminar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. 
        /// No se puede modificar el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            dgvEmpleados = new DataGridView();
            txtId = new TextBox();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            txtCedula = new TextBox();
            txtIdTurno = new TextBox();
            btnInsertar = new Button();
            btnEliminar = new Button();
            btnSeleccionar = new Button();
            lblId = new Label();
            lblNombre = new Label();
            lblApellido = new Label();
            lblCedula = new Label();
            lblIdTurno = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvEmpleados).BeginInit();
            SuspendLayout();
            // 
            // dgvEmpleados
            // 
            dgvEmpleados.AllowUserToAddRows = false;
            dgvEmpleados.AllowUserToDeleteRows = false;
            dgvEmpleados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmpleados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmpleados.Location = new Point(30, 240);
            dgvEmpleados.Name = "dgvEmpleados";
            dgvEmpleados.ReadOnly = true;
            dgvEmpleados.RowHeadersWidth = 62;
            dgvEmpleados.Size = new Size(720, 250);
            dgvEmpleados.TabIndex = 0;
            // 
            // txtId
            // 
            txtId.Location = new Point(150, 30);
            txtId.Name = "txtId";
            txtId.Size = new Size(338, 31);
            txtId.TabIndex = 1;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(150, 70);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(338, 31);
            txtNombre.TabIndex = 2;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(150, 110);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(338, 31);
            txtApellido.TabIndex = 3;
            // 
            // txtCedula
            // 
            txtCedula.Location = new Point(150, 150);
            txtCedula.Name = "txtCedula";
            txtCedula.Size = new Size(338, 31);
            txtCedula.TabIndex = 4;
            // 
            // txtIdTurno
            // 
            txtIdTurno.Location = new Point(150, 190);
            txtIdTurno.Name = "txtIdTurno";
            txtIdTurno.Size = new Size(338, 31);
            txtIdTurno.TabIndex = 5;
            // 
            // btnInsertar
            // 
            btnInsertar.Location = new Point(556, 48);
            btnInsertar.Name = "btnInsertar";
            btnInsertar.Size = new Size(100, 30);
            btnInsertar.TabIndex = 6;
            btnInsertar.Text = "Insertar";
            btnInsertar.UseVisualStyleBackColor = true;
            btnInsertar.Click += btnInsertar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(556, 98);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(100, 30);
            btnEliminar.TabIndex = 7;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnSeleccionar
            // 
            btnSeleccionar.Location = new Point(556, 148);
            btnSeleccionar.Name = "btnSeleccionar";
            btnSeleccionar.Size = new Size(100, 30);
            btnSeleccionar.TabIndex = 8;
            btnSeleccionar.Text = "Actualizar Lista";
            btnSeleccionar.UseVisualStyleBackColor = true;
            btnSeleccionar.Click += btnSeleccionar_Click;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(30, 33);
            lblId.Name = "lblId";
            lblId.Size = new Size(119, 25);
            lblId.TabIndex = 0;
            lblId.Text = "ID Empleado:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(30, 73);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(82, 25);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre:";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(30, 113);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(82, 25);
            lblApellido.TabIndex = 2;
            lblApellido.Text = "Apellido:";
            // 
            // lblCedula
            // 
            lblCedula.AutoSize = true;
            lblCedula.Location = new Point(30, 153);
            lblCedula.Name = "lblCedula";
            lblCedula.Size = new Size(70, 25);
            lblCedula.TabIndex = 3;
            lblCedula.Text = "Cédula:";
            // 
            // lblIdTurno
            // 
            lblIdTurno.AutoSize = true;
            lblIdTurno.Location = new Point(30, 193);
            lblIdTurno.Name = "lblIdTurno";
            lblIdTurno.Size = new Size(85, 25);
            lblIdTurno.TabIndex = 4;
            lblIdTurno.Text = "ID Turno:";
            // 
            // frm_dashboard
            // 
            ClientSize = new Size(800, 520);
            Controls.Add(lblId);
            Controls.Add(lblNombre);
            Controls.Add(lblApellido);
            Controls.Add(lblCedula);
            Controls.Add(lblIdTurno);
            Controls.Add(dgvEmpleados);
            Controls.Add(txtId);
            Controls.Add(txtNombre);
            Controls.Add(txtApellido);
            Controls.Add(txtCedula);
            Controls.Add(txtIdTurno);
            Controls.Add(btnInsertar);
            Controls.Add(btnEliminar);
            Controls.Add(btnSeleccionar);
            Name = "frm_dashboard";
            Text = "Gestión de Empleados";
            Load += frm_dashboard_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEmpleados).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvEmpleados;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtApellido;
        private System.Windows.Forms.TextBox txtCedula;
        private System.Windows.Forms.TextBox txtIdTurno;
        private System.Windows.Forms.Button btnInsertar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnSeleccionar;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblApellido;
        private System.Windows.Forms.Label lblCedula;
        private System.Windows.Forms.Label lblIdTurno;
    }
}
