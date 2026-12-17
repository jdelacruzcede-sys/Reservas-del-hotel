namespace Reservas_del_hotel
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblHuesped = new Label();
            txtHuesped = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            lblHabitacion = new Label();
            txtHabitacion = new TextBox();
            lblTipo = new Label();
            cboTipo = new ComboBox();
            lblNoches = new Label();
            txtNoches = new TextBox();
            lblResultado = new Label();
            lblAcumulado = new Label();
            btnRegistrar = new Button();
            btnNuevaReserva = new Button();
            btnSalir = new Button();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lblHuesped
            // 
            lblHuesped.AutoSize = true;
            lblHuesped.Location = new Point(15, 20);
            lblHuesped.Name = "lblHuesped";
            lblHuesped.Size = new Size(87, 25);
            lblHuesped.TabIndex = 0;
            lblHuesped.Text = "Huésped:";
            // 
            // txtHuesped
            // 
            txtHuesped.Location = new Point(104, 17);
            txtHuesped.Name = "txtHuesped";
            txtHuesped.Size = new Size(230, 31);
            txtHuesped.TabIndex = 1;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(340, 20);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(83, 25);
            lblTelefono.TabIndex = 2;
            lblTelefono.Text = "Teléfono:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(429, 17);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(160, 31);
            txtTelefono.TabIndex = 3;
            // 
            // lblHabitacion
            // 
            lblHabitacion.AutoSize = true;
            lblHabitacion.Location = new Point(15, 65);
            lblHabitacion.Name = "lblHabitacion";
            lblHabitacion.Size = new Size(101, 25);
            lblHabitacion.TabIndex = 4;
            lblHabitacion.Text = "Habitación:";
            lblHabitacion.Click += lblHabitacion_Click;
            // 
            // txtHabitacion
            // 
            txtHabitacion.Location = new Point(131, 59);
            txtHabitacion.Name = "txtHabitacion";
            txtHabitacion.Size = new Size(50, 31);
            txtHabitacion.TabIndex = 5;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(182, 62);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(51, 25);
            lblTipo.TabIndex = 6;
            lblTipo.Text = "Tipo:";
            // 
            // cboTipo
            // 
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.Items.AddRange(new object[] { "Sencilla", "Doble", "Suite" });
            cboTipo.Location = new Point(239, 57);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(130, 33);
            cboTipo.TabIndex = 7;
            // 
            // lblNoches
            // 
            lblNoches.AutoSize = true;
            lblNoches.Location = new Point(375, 65);
            lblNoches.Name = "lblNoches";
            lblNoches.Size = new Size(75, 25);
            lblNoches.TabIndex = 8;
            lblNoches.Text = "Noches:";
            // 
            // txtNoches
            // 
            txtNoches.Location = new Point(456, 59);
            txtNoches.Name = "txtNoches";
            txtNoches.Size = new Size(79, 31);
            txtNoches.TabIndex = 9;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblResultado.Location = new Point(15, 129);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(453, 25);
            lblResultado.TabIndex = 10;
            lblResultado.Text = "Importe: RD$ 0.00   ITBIS: RD$ 0.00   Total: RD$ 0.00";
            // 
            // lblAcumulado
            // 
            lblAcumulado.AutoSize = true;
            lblAcumulado.Location = new Point(15, 167);
            lblAcumulado.Name = "lblAcumulado";
            lblAcumulado.Size = new Size(264, 25);
            lblAcumulado.TabIndex = 11;
            lblAcumulado.Text = "Reservas: 0   Ingresos: RD$ 0.00";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(15, 210);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(110, 43);
            btnRegistrar.TabIndex = 12;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnNuevaReserva
            // 
            btnNuevaReserva.Location = new Point(131, 210);
            btnNuevaReserva.Name = "btnNuevaReserva";
            btnNuevaReserva.Size = new Size(124, 43);
            btnNuevaReserva.TabIndex = 13;
            btnNuevaReserva.Text = "Nueva reserva";
            btnNuevaReserva.UseVisualStyleBackColor = true;
            btnNuevaReserva.Click += btnNuevaReserva_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(481, 210);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(117, 43);
            btnSalir.TabIndex = 14;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider1.ContainerControl = this;
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(696, 384);
            Controls.Add(lblHuesped);
            Controls.Add(txtHuesped);
            Controls.Add(lblTelefono);
            Controls.Add(txtTelefono);
            Controls.Add(lblHabitacion);
            Controls.Add(txtHabitacion);
            Controls.Add(lblTipo);
            Controls.Add(cboTipo);
            Controls.Add(lblNoches);
            Controls.Add(txtNoches);
            Controls.Add(lblResultado);
            Controls.Add(lblAcumulado);
            Controls.Add(btnRegistrar);
            Controls.Add(btnNuevaReserva);
            Controls.Add(btnSalir);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hotel Brisas del Este - Reservas (frmReservas)";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblHuesped;
        private System.Windows.Forms.TextBox txtHuesped;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblHabitacion;
        private System.Windows.Forms.TextBox txtHabitacion;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.ComboBox cboTipo;
        private System.Windows.Forms.Label lblNoches;
        private System.Windows.Forms.TextBox txtNoches;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.Label lblAcumulado;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnNuevaReserva;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}