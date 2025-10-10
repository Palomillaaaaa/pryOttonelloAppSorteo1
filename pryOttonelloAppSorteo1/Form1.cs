using System.Numerics;

namespace pryOttonelloAppSorteo1
{
    public partial class frmAppSorteo : Form
    {
        public frmAppSorteo()
        {
            InitializeComponent();
        }

        int indice = 0;
        string[] VecGrabarDatos = new string[0];



        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btmRegistrar_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            VecGrabarDatos[indice] = "datos";
            indice = indice + 1;
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            if (txtNombre.Text == "")
            {
                mtbCantidaddeParticipantes.Enabled = false;
                btnRegistrar.Enabled = false;
                MessageBox.Show("Ingrese un Nombre");
            }

            else
            {
                mtbCantidaddeParticipantes.Enabled = true;
            }

        }

        private void mtbCantidaddeParticipantes_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
            if (!mtbCantidaddeParticipantes.MaskFull)
            {
                btnRegistrar.Enabled = false;
                MessageBox.Show("Ingrese un valor válido");
            }
            else
            {
                btnRegistrar.Enabled = true;
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            txtNombre.Text = string.Empty;
            mtbCantidaddeParticipantes.Text = string.Empty;
        }

        private void frmAppSorteo_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < VecGrabarDatos.Length; i++) ;
                //Mostrar
        }
    }
}
