namespace Farmácia_comércio
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            string usuario = "Bernardo";
            string senha = "1234";
            frmMenuPrincipal fM = new frmMenuPrincipal();

            if (txtUsuario.Text == usuario && txtSenha.Text == senha)
            {
                this.Visible = false;
                MessageBox.Show("Logado com sucesso");
                fM.ShowDialog();
            }
            else
            {
                MessageBox.Show("Usuário ou senha incorretos. Tente novamente.");
            }

        }

        private void btnPagina_Cadastro_Click(object sender, EventArgs e)
        {
            frmCadastro fC = new frmCadastro();
            fC.ShowDialog();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
