using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RedBurguer
{
    public partial class FrmMenu : Form
    {
        public FrmMenu()
        {
            InitializeComponent();
        }

        private void BtnUsuarios_Click(object sender, EventArgs e)
        {
            FrmUsuarios usuario = new FrmUsuarios();
            usuario.ShowDialog();
        }

        private void BtnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnEnderecos_Click(object sender, EventArgs e)
        {
            FrmEnderecos endereco = new FrmEnderecos();
            endereco.ShowDialog();
        }

        private void BtnProdutos_Click(object sender, EventArgs e)
        {
            FrmProdutos produtos = new FrmProdutos();
            produtos.ShowDialog();
        }

        private void BtnPedidos_Click(object sender, EventArgs e)
        {
            FrmPedidos pedidos = new FrmPedidos();
            pedidos.ShowDialog();
        }

        // Importar JSON
        private void BtnJSON_Click(object sender, EventArgs e)
        {
            ImportarJSON importar = new ImportarJSON();
            importar.ImportarArquivo();
        }
    }
}
