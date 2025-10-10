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
            lblCantidadParticipantes = new Label();
            dtpFecha = new DateTimePicker();
            btnRegistrar = new Button();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            gpbSorteo = new GroupBox();
            btnBorrar = new Button();
            mtbCantidaddeParticipantes = new MaskedTextBox();
            gpbResultados = new GroupBox();
            lblResultados = new Label();
            gpbSorteo.SuspendLayout();
            gpbResultados.SuspendLayout();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNombre.Location = new Point(57, 52);
            lblNombre.Margin = new Padding(4, 0, 4, 0);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(221, 25);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre del Participante";
            lblNombre.Click += label1_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(308, 49);
            txtNombre.Margin = new Padding(4, 5, 4, 5);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(327, 31);
            txtNombre.TabIndex = 0;
            txtNombre.TextChanged += txtNombre_TextChanged;
            // 
            // lblFechadelSorteo
            // 
            lblFechadelSorteo.AutoSize = true;
            lblFechadelSorteo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFechadelSorteo.Location = new Point(118, 149);
            lblFechadelSorteo.Margin = new Padding(4, 0, 4, 0);
            lblFechadelSorteo.Name = "lblFechadelSorteo";
            lblFechadelSorteo.Size = new Size(154, 25);
            lblFechadelSorteo.TabIndex = 2;
            lblFechadelSorteo.Text = "Fecha del Sorteo";
            // 
            // lblCantidadParticipantes
            // 
            lblCantidadParticipantes.AutoSize = true;
            lblCantidadParticipantes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCantidadParticipantes.Location = new Point(51, 242);
            lblCantidadParticipantes.Margin = new Padding(4, 0, 4, 0);
            lblCantidadParticipantes.Name = "lblCantidadParticipantes";
            lblCantidadParticipantes.Size = new Size(231, 25);
            lblCantidadParticipantes.TabIndex = 4;
            lblCantidadParticipantes.Text = "Cantidad de Participantes";
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(308, 149);
            dtpFecha.Margin = new Padding(4, 5, 4, 5);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(327, 31);
            dtpFecha.TabIndex = 1;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(523, 319);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(116, 35);
            btnRegistrar.TabIndex = 3;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += button1_Click;
            // 
            // gpbSorteo
            // 
            gpbSorteo.BackColor = SystemColors.Control;
            gpbSorteo.BackgroundImageLayout = ImageLayout.None;
            gpbSorteo.Controls.Add(btnBorrar);
            gpbSorteo.Controls.Add(mtbCantidaddeParticipantes);
            gpbSorteo.Controls.Add(btnRegistrar);
            gpbSorteo.Controls.Add(lblNombre);
            gpbSorteo.Controls.Add(dtpFecha);
            gpbSorteo.Controls.Add(txtNombre);
            gpbSorteo.Controls.Add(lblFechadelSorteo);
            gpbSorteo.Controls.Add(lblCantidadParticipantes);
            gpbSorteo.Location = new Point(99, 114);
            gpbSorteo.Name = "gpbSorteo";
            gpbSorteo.Size = new Size(698, 374);
            gpbSorteo.TabIndex = 5;
            gpbSorteo.TabStop = false;
            gpbSorteo.Text = "Ingrese Participante";
            // 
            // btnBorrar
            // 
            btnBorrar.Location = new Point(401, 319);
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Size = new Size(116, 35);
            btnBorrar.TabIndex = 7;
            btnBorrar.Text = "Borrar";
            btnBorrar.TextAlign = ContentAlignment.TopCenter;
            btnBorrar.UseVisualStyleBackColor = true;
            btnBorrar.Click += btnBorrar_Click;
            // 
            // mtbCantidaddeParticipantes
            // 
            mtbCantidaddeParticipantes.Location = new Point(308, 242);
            mtbCantidaddeParticipantes.Mask = "99";
            mtbCantidaddeParticipantes.Name = "mtbCantidaddeParticipantes";
            mtbCantidaddeParticipantes.Size = new Size(97, 31);
            mtbCantidaddeParticipantes.TabIndex = 6;
            mtbCantidaddeParticipantes.ValidatingType = typeof(int);
            mtbCantidaddeParticipantes.MaskInputRejected += mtbCantidaddeParticipantes_MaskInputRejected;
            // 
            // gpbResultados
            // 
            gpbResultados.Controls.Add(lblResultados);
            gpbResultados.Location = new Point(819, 114);
            gpbResultados.Name = "gpbResultados";
            gpbResultados.Size = new Size(300, 374);
            gpbResultados.TabIndex = 6;
            gpbResultados.TabStop = false;
            gpbResultados.Text = "Resultados";
            // 
            // lblResultados
            // 
            lblResultados.BorderStyle = BorderStyle.Fixed3D;
            lblResultados.Location = new Point(20, 51);
            lblResultados.Name = "lblResultados";
            lblResultados.Size = new Size(257, 216);
            lblResultados.TabIndex = 0;
            // 
            // frmAppSorteo
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1385, 750);
            Controls.Add(gpbResultados);
            Controls.Add(gpbSorteo);
            Margin = new Padding(4, 5, 4, 5);
            Name = "frmAppSorteo";
            Text = "frmAppSorteo";
            Load += frmAppSorteo_Load;
            gpbSorteo.ResumeLayout(false);
            gpbSorteo.PerformLayout();
            gpbResultados.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblFechadelSorteo;
        private Label lblCantidadParticipantes;
        private DateTimePicker dtpFecha;
        private Button btnRegistrar;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private GroupBox gpbSorteo;
        private MaskedTextBox mtbCantidaddeParticipantes;
        private Button btnBorrar;
        private GroupBox gpbResultados;
        private Label lblResultados;
    }
}
