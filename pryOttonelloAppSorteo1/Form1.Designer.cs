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
            btmRegistrar = new Button();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNombre.Location = new Point(137, 99);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(143, 15);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre del Participante";
            lblNombre.Click += label1_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(280, 93);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(230, 23);
            txtNombre.TabIndex = 1;
            // 
            // lblFechadelSorteo
            // 
            lblFechadelSorteo.AutoSize = true;
            lblFechadelSorteo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFechadelSorteo.Location = new Point(180, 157);
            lblFechadelSorteo.Name = "lblFechadelSorteo";
            lblFechadelSorteo.Size = new Size(100, 15);
            lblFechadelSorteo.TabIndex = 2;
            lblFechadelSorteo.Text = "Fecha del Sorteo";
            // 
            // txtCantidadParticipantes
            // 
            txtCantidadParticipantes.Location = new Point(280, 209);
            txtCantidadParticipantes.Name = "txtCantidadParticipantes";
            txtCantidadParticipantes.Size = new Size(230, 23);
            txtCantidadParticipantes.TabIndex = 5;
            // 
            // lblCantidadParticipantes
            // 
            lblCantidadParticipantes.AutoSize = true;
            lblCantidadParticipantes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCantidadParticipantes.Location = new Point(133, 213);
            lblCantidadParticipantes.Name = "lblCantidadParticipantes";
            lblCantidadParticipantes.Size = new Size(147, 15);
            lblCantidadParticipantes.TabIndex = 4;
            lblCantidadParticipantes.Text = "Cantidad de Participantes";
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(280, 153);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(230, 23);
            dtpFecha.TabIndex = 6;
            // 
            // btmRegistrar
            // 
            btmRegistrar.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btmRegistrar.ForeColor = SystemColors.ActiveCaptionText;
            btmRegistrar.Location = new Point(377, 259);
            btmRegistrar.Name = "btmRegistrar";
            btmRegistrar.Size = new Size(133, 33);
            btmRegistrar.TabIndex = 7;
            btmRegistrar.Text = "Registrar";
            btmRegistrar.UseVisualStyleBackColor = true;
            // 
            // frmAppSorteo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btmRegistrar);
            Controls.Add(dtpFecha);
            Controls.Add(txtCantidadParticipantes);
            Controls.Add(lblCantidadParticipantes);
            Controls.Add(lblFechadelSorteo);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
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
        private Button btmRegistrar;
    }
}
