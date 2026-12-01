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
    public partial class FrmUsuarios : Form
    {
        public FrmUsuarios()
        {
            InitializeComponent();
        }

        // Barra da esquerda

        private void BtnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnInicio_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnEnderecos_Click(object sender, EventArgs e)
        {
            FrmEnderecos enderecos = new FrmEnderecos();
            this.Hide();
            enderecos.ShowDialog();
            this.Close();
        }

        private void BtnProdutos_Click(object sender, EventArgs e)
        {
            FrmProdutos produtos = new FrmProdutos();
            this.Hide();
            produtos.ShowDialog();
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

        Usuarios usuario = new Usuarios();


        // Alterando usuários

        private void BtnAlterar_Click(object sender, EventArgs e)
        {
            // Armazenar em variáveis os dados do formulário
            int idUsuario = int.Parse(TxtId.Text);

            string nomeUsuario = TxtNome.Text,
                   senhaUsuario = TxtSenha.Text,
                   emailUsuario = TxtEmail.Text,
                   telefoneUsuario = TxtTelefone.Text;

            // Enviar para os atributos da classe Usuarios pelo método Set
            usuario.SetId(idUsuario);
            usuario.SetNome(nomeUsuario);
            usuario.SetSenha(senhaUsuario);
            usuario.SetEmail(emailUsuario);
            usuario.SetTelefone(telefoneUsuario);

            // Alterando usuário
            usuario.AlterarUsuario();

            MessageBox.Show("Usuário alterado com sucesso!");
            MostrarDadosUsuarios();
            LimparDados();
        }


        // Excluir usuários

        private void BtnExcluir_Click(object sender, EventArgs e)
        {
            int idUsuario = int.Parse(TxtId.Text);

            usuario.SetId(idUsuario);
            usuario.ExcluirUsuario();

            MostrarDadosUsuarios();
            LimparDados();
        }


        // Limpar dados

        private void LimparDados()
        {
            TxtId.Clear();
            TxtNome.Clear();
            TxtSenha.Clear();
            TxtEmail.Clear();
            TxtTelefone.Clear();
        }

        private void BtnLimpar_Click(object sender, EventArgs e)
        {
            LimparDados();
        }


        // Cadastrar usuário

        private void BtnCadastrar_Click(object sender, EventArgs e)
        {
            // Armazenar em variáveis os dados do formulário
            string nomeUsuario = TxtNome.Text,
                   senhaUsuario = TxtSenha.Text,
                   emailUsuario = TxtEmail.Text,
                   telefoneUsuario = TxtTelefone.Text;

            // Enviar para os atributos da classe Usuarios pelo método Set
            usuario.SetNome(nomeUsuario);
            usuario.SetSenha(senhaUsuario);
            usuario.SetEmail(emailUsuario);
            usuario.SetTelefone(telefoneUsuario);

            // Inserindo usuário
            usuario.InserirUsuario();

            MessageBox.Show("Dados do usuário foram inseridos com sucesso!");
            MostrarDadosUsuarios();
            LimparDados();
        }

        private void MostrarDadosUsuarios()
        {
            DtgUsuarios.DataSource = usuario.ListarUsuarios();
        }

        private void FrmUsuarios_Load(object sender, EventArgs e)
        {
            MostrarDadosUsuarios();
        }

        private void DtgUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            TxtId.Text = DtgUsuarios.Rows[e.RowIndex].Cells["id"].Value.ToString();
            TxtNome.Text = DtgUsuarios.Rows[e.RowIndex].Cells["nome"].Value.ToString();
            TxtSenha.Text = DtgUsuarios.Rows[e.RowIndex].Cells["senha"].Value.ToString();
            TxtEmail.Text = DtgUsuarios.Rows[e.RowIndex].Cells["email"].Value.ToString();
            TxtTelefone.Text = DtgUsuarios.Rows[e.RowIndex].Cells["telefone"].Value.ToString();
        }
    }
}
