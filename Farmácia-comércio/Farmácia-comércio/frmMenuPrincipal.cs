using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Farmácia_comércio
{
    public partial class frmMenuPrincipal : Form
    {
        public frmMenuPrincipal()
        {
            InitializeComponent();
        }

        private void btnCadastro_Produtos_Click(object sender, EventArgs e)
        {
            frmCadastroProdutos fCP = new frmCadastroProdutos();
            fCP.ShowDialog();
        }

        private void frmMenuPrincipal_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void btnPagina_Dados_Produtos_Click(object sender, EventArgs e)
        {
            frmDadosProdutos fDP = new frmDadosProdutos();
            fDP.ShowDialog();
        }
    }
}
