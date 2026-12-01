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
    public partial class FrmProdutos : Form
    {
        public FrmProdutos()
        {
            InitializeComponent();
        }


        // Barra da esquerda

        private void BtnInicio_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnUsuarios_Click(object sender, EventArgs e)
        {
            FrmUsuarios usuarios = new FrmUsuarios();
            this.Hide();
            usuarios.ShowDialog();
            this.Close();
        }

        private void BtnEnderecos_Click(object sender, EventArgs e)
        {
            FrmEnderecos enderecos = new FrmEnderecos();
            this.Hide();
            enderecos.ShowDialog();
            this.Close();
        }

        private void BtnPedidos_Click(object sender, EventArgs e)
        {
            FrmPedidos pedidos = new FrmPedidos();
            this.Hide();
            pedidos.ShowDialog();
            this.Close();
        }


        // Botões

        Produtos produto = new Produtos();


        // Alterar produto

        private void BtnAlterar_Click(object sender, EventArgs e)
        {
            // Armazenar em variáveis os dados do formulário

            int idProduto = int.Parse(TxtId.Text);

            string nomeProduto = TxtNome.Text,
                   categoriaProduto = TxtTotal.Text;

            decimal precoProduto = decimal.Parse(TxtPreco.Text.Replace(".", ",")),
                    avaliacaoProduto = decimal.Parse(TxtQuantidade.Text.Replace(".", ","));


            // Enviar para os atributos da classe Produtos pelo método Set

            produto.SetId(idProduto);
            produto.SetNome(nomeProduto);
            produto.SetPreco(precoProduto);
            produto.SetAvaliacao(avaliacaoProduto);
            produto.SetCategoria(categoriaProduto);

            // Alterando produto

            produto.AlterarProduto();

            MessageBox.Show("Produto alterado com sucesso!");
            MostrarProdutos();
            LimparDados();
        }


        // Excluir produto

        private void BtnExcluir_Click(object sender, EventArgs e)
        {
            int idProduto = int.Parse(TxtId.Text);

            produto.SetId(idProduto);
            produto.ExcluirProduto();

            MessageBox.Show("Produto excluído com sucesso!");
            MostrarProdutos();
            LimparDados();
        }


        // Limpar dados

        private void LimparDados()
        {
            TxtId.Clear();
            TxtNome.Clear();
            TxtPreco.Clear();
            TxtQuantidade.Clear();
            TxtTotal.Clear();
        }

        private void BtnLimpar_Click(object sender, EventArgs e)
        {
            LimparDados();
        }


        // Mostrar produtos

        private void MostrarProdutos()
        {
            DtgUsuarios.DataSource = produto.ListarProdutos();
        }

        private void FrmProdutos_Load(object sender, EventArgs e)
        {
            MostrarProdutos();
            LimparDados();
        }


        // Selecionar produto na tabela

        private void DtgUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            TxtId.Text = DtgUsuarios.Rows[e.RowIndex].Cells["id"].Value.ToString();
            TxtNome.Text = DtgUsuarios.Rows[e.RowIndex].Cells["nome"].Value.ToString();
            TxtPreco.Text = DtgUsuarios.Rows[e.RowIndex].Cells["preco"].Value.ToString();
            TxtQuantidade.Text = DtgUsuarios.Rows[e.RowIndex].Cells["avaliacao"].Value.ToString();
            TxtTotal.Text = DtgUsuarios.Rows[e.RowIndex].Cells["categoria"].Value.ToString();
        }
    }
}
