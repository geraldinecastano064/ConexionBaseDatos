namespace ConexionBaseDatos
{
    partial class Form1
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
            txtId = new TextBox();
            txtApellido = new TextBox();
            txtNombre = new TextBox();
            txtDireccion = new TextBox();
            txtEmail = new TextBox();
            btnConectar = new Button();
            btnListar = new Button();
            btnAgregar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            dgvEmpleados = new DataGridView();
            lbId = new Label();
            lbApellido = new Label();
            lbNombre = new Label();
            lbDireccion = new Label();
            lbEmail = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvEmpleados).BeginInit();
            SuspendLayout();
            // 
            // txtId
            // 
            txtId.Location = new Point(120, 30);
            txtId.Name = "txtId";
            txtId.Size = new Size(205, 23);
            txtId.TabIndex = 0;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(120, 65);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(205, 23);
            txtApellido.TabIndex = 1;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(120, 99);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(205, 23);
            txtNombre.TabIndex = 2;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(120, 136);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(205, 23);
            txtDireccion.TabIndex = 3;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(120, 172);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(205, 23);
            txtEmail.TabIndex = 4;
            // 
            // btnConectar
            // 
            btnConectar.BackColor = Color.Gray;
            btnConectar.ForeColor = SystemColors.ControlText;
            btnConectar.Location = new Point(53, 276);
            btnConectar.Name = "btnConectar";
            btnConectar.Size = new Size(76, 30);
            btnConectar.TabIndex = 5;
            btnConectar.Text = "Conectar";
            btnConectar.UseVisualStyleBackColor = false;
            btnConectar.Click += btnConectar_Click;
            // 
            // btnListar
            // 
            btnListar.BackColor = Color.Gray;
            btnListar.Location = new Point(159, 276);
            btnListar.Name = "btnListar";
            btnListar.Size = new Size(78, 30);
            btnListar.TabIndex = 6;
            btnListar.Text = "Listar";
            btnListar.UseVisualStyleBackColor = false;
            btnListar.Click += btnListar_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.Gray;
            btnAgregar.Location = new Point(277, 276);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(76, 30);
            btnAgregar.TabIndex = 7;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.Gray;
            btnActualizar.Location = new Point(394, 276);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(79, 30);
            btnActualizar.TabIndex = 8;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Gray;
            btnEliminar.Location = new Point(509, 276);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 30);
            btnEliminar.TabIndex = 9;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dgvEmpleados
            // 
            dgvEmpleados.BackgroundColor = Color.White;
            dgvEmpleados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmpleados.Location = new Point(358, 12);
            dgvEmpleados.Name = "dgvEmpleados";
            dgvEmpleados.Size = new Size(546, 246);
            dgvEmpleados.TabIndex = 10;
            // 
            // lbId
            // 
            lbId.AutoSize = true;
            lbId.Location = new Point(33, 33);
            lbId.Name = "lbId";
            lbId.Size = new Size(18, 15);
            lbId.TabIndex = 11;
            lbId.Text = "ID";
            lbId.Click += label1_Click;
            // 
            // lbApellido
            // 
            lbApellido.AutoSize = true;
            lbApellido.Location = new Point(33, 65);
            lbApellido.Name = "lbApellido";
            lbApellido.Size = new Size(51, 15);
            lbApellido.TabIndex = 12;
            lbApellido.Text = "Apellido";
            // 
            // lbNombre
            // 
            lbNombre.AutoSize = true;
            lbNombre.Location = new Point(33, 102);
            lbNombre.Name = "lbNombre";
            lbNombre.Size = new Size(51, 15);
            lbNombre.TabIndex = 13;
            lbNombre.Text = "Nombre";
            // 
            // lbDireccion
            // 
            lbDireccion.AutoSize = true;
            lbDireccion.Location = new Point(33, 139);
            lbDireccion.Name = "lbDireccion";
            lbDireccion.Size = new Size(57, 15);
            lbDireccion.TabIndex = 14;
            lbDireccion.Text = "Dirección";
            // 
            // lbEmail
            // 
            lbEmail.AutoSize = true;
            lbEmail.Location = new Point(33, 175);
            lbEmail.Name = "lbEmail";
            lbEmail.Size = new Size(36, 15);
            lbEmail.TabIndex = 15;
            lbEmail.Text = "Email";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(938, 348);
            Controls.Add(lbEmail);
            Controls.Add(lbDireccion);
            Controls.Add(lbNombre);
            Controls.Add(lbApellido);
            Controls.Add(lbId);
            Controls.Add(dgvEmpleados);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnAgregar);
            Controls.Add(btnListar);
            Controls.Add(btnConectar);
            Controls.Add(txtEmail);
            Controls.Add(txtDireccion);
            Controls.Add(txtNombre);
            Controls.Add(txtApellido);
            Controls.Add(txtId);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEmpleados).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtId;
        private TextBox txtApellido;
        private TextBox txtNombre;
        private TextBox txtDireccion;
        private TextBox txtEmail;
        private Button btnConectar;
        private Button btnListar;
        private Button btnAgregar;
        private Button btnActualizar;
        private Button btnEliminar;
        private DataGridView dgvEmpleados;
        private Label lbId;
        private Label lbApellido;
        private Label lbNombre;
        private Label lbDireccion;
        private Label lbEmail;
    }
}
