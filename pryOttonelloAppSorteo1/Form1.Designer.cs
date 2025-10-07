namespace pryOttonelloAppSorteo1
{
    partial class frmAppSorteo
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
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblFechadelSorteo = new Label();
            txtCantidadParticipantes = new TextBox();
            lblCantidadParticipantes = new Label();
            dtpFecha = new DateTimePicker();
            btnRegistrar = new Button();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNombre.Location = new Point(149, 158);
            lblNombre.Margin = new Padding(4, 0, 4, 0);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(221, 25);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre del Participante";
            lblNombre.Click += label1_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(400, 155);
            txtNombre.Margin = new Padding(4, 5, 4, 5);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(327, 31);
            txtNombre.TabIndex = 0;
            // 
            // lblFechadelSorteo
            // 
            lblFechadelSorteo.AutoSize = true;
            lblFechadelSorteo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFechadelSorteo.Location = new Point(210, 255);
            lblFechadelSorteo.Margin = new Padding(4, 0, 4, 0);
            lblFechadelSorteo.Name = "lblFechadelSorteo";
            lblFechadelSorteo.Size = new Size(154, 25);
            lblFechadelSorteo.TabIndex = 2;
            lblFechadelSorteo.Text = "Fecha del Sorteo";
            // 
            // txtCantidadParticipantes
            // 
            txtCantidadParticipantes.Location = new Point(400, 348);
            txtCantidadParticipantes.Margin = new Padding(4, 5, 4, 5);
            txtCantidadParticipantes.Name = "txtCantidadParticipantes";
            txtCantidadParticipantes.Size = new Size(327, 31);
            txtCantidadParticipantes.TabIndex = 2;
            // 
            // lblCantidadParticipantes
            // 
            lblCantidadParticipantes.AutoSize = true;
            lblCantidadParticipantes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCantidadParticipantes.Location = new Point(143, 348);
            lblCantidadParticipantes.Margin = new Padding(4, 0, 4, 0);
            lblCantidadParticipantes.Name = "lblCantidadParticipantes";
            lblCantidadParticipantes.Size = new Size(231, 25);
            lblCantidadParticipantes.TabIndex = 4;
            lblCantidadParticipantes.Text = "Cantidad de Participantes";
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(400, 255);
            dtpFecha.Margin = new Padding(4, 5, 4, 5);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(327, 31);
            dtpFecha.TabIndex = 1;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(615, 425);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(116, 35);
            btnRegistrar.TabIndex = 3;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += button1_Click;
            // 
            // frmAppSorteo
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 750);
            Controls.Add(btnRegistrar);
            Controls.Add(dtpFecha);
            Controls.Add(txtCantidadParticipantes);
            Controls.Add(lblCantidadParticipantes);
            Controls.Add(lblFechadelSorteo);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Margin = new Padding(4, 5, 4, 5);
            Name = "frmAppSorteo";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblFechadelSorteo;
        private TextBox txtCantidadParticipantes;
        private Label lblCantidadParticipantes;
        private DateTimePicker dtpFecha;
        private Button btnRegistrar;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
    }
}
