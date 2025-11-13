namespace AsistenciaEmpleados.Vistas
{
    partial class Bienvenida
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            btn_Ingresar = new Button();
            btn_Salir = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(66, 48);
            label1.Name = "label1";
            label1.Size = new Size(584, 45);
            label1.TabIndex = 0;
            label1.Text = "BIENVENIDO AL SISTEMA CONTROL";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(113, 132);
            label2.Name = "label2";
            label2.Size = new Size(499, 45);
            label2.TabIndex = 1;
            label2.Text = "DE ASISTENCIA A EMPLEADOS";
            label2.Click += label2_Click;
            // 
            // btn_Ingresar
            // 
            btn_Ingresar.Location = new Point(217, 252);
            btn_Ingresar.Name = "btn_Ingresar";
            btn_Ingresar.Size = new Size(117, 63);
            btn_Ingresar.TabIndex = 2;
            btn_Ingresar.Text = "Ingresar";
            btn_Ingresar.UseVisualStyleBackColor = true;
            btn_Ingresar.Click += btn_Ingresar_Click;
            // 
            // btn_Salir
            // 
            btn_Salir.Location = new Point(378, 252);
            btn_Salir.Name = "btn_Salir";
            btn_Salir.Size = new Size(117, 63);
            btn_Salir.TabIndex = 3;
            btn_Salir.Text = "Salir";
            btn_Salir.UseVisualStyleBackColor = true;
            btn_Salir.Click += btn_Salir_Click;
            // 
            // Bienvenida
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(695, 392);
            Controls.Add(btn_Salir);
            Controls.Add(btn_Ingresar);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F);
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "Bienvenida";
            Text = "Inicio";
            Load += Bienvenida_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button btn_Ingresar;
        private Button btn_Salir;
    }
}
