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
    public partial class FrmEnderecos : Form
    {
        public FrmEnderecos()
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

        private void BtnEnderecos_Click(object sender, EventArgs e)
        {

        }

        private void BtnUsuarios_Click(object sender, EventArgs e)
        {
            FrmUsuarios usuarios = new FrmUsuarios();
            this.Hide();
            usuarios.ShowDialog();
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

        private void BtnJSON_Click(object sender, EventArgs e)
        {
            ImportarJSON importar = new ImportarJSON();
            importar.ImportarArquivo();
        }


        // Botões

        Enderecos endereco = new Enderecos();
        Usuarios usuario = new Usuarios();


        // Cadastrar endereço

        private void BtnCadastrar_Click(object sender, EventArgs e)
        {
            // Armazenar em variáveis os dados do formulário

            int idUsuario = Convert.ToInt32(ComboUsuarios.SelectedValue);

            string cepEndereco = TxtCep.Text,
                   ruaEndereco = TxtRua.Text,
                   numeroEndereco = TxtNumero.Text,
                   complementoEndereco = TxtComplemento.Text,
                   bairroEndereco = TxtBairro.Text,
                   cidadeEndereco = TxtCidade.Text,
                   ufEndereco = TxtUf.Text;

            // Enviar para os atributos da classe Enderecos pelo método Set

            endereco.SetUsuarioId(idUsuario);
            endereco.SetCep(cepEndereco);
            endereco.SetRua(ruaEndereco);
            endereco.SetNumero(numeroEndereco);
            endereco.SetComplemento(complementoEndereco);
            endereco.SetBairro(bairroEndereco);
            endereco.SetCidade(cidadeEndereco);
            endereco.SetUf(ufEndereco);

            // Inserindo endereço

            endereco.InserirEndereco();

            MessageBox.Show("Endereço cadastrado com sucesso!");
            MostrarDadosEnderecos();
            LimparDados();
        }


        // Alterar endereço

        private void BtnAlterar_Click(object sender, EventArgs e)
        {
            // Armazenar em variáveis os dados do formulário

            int idEndereco = int.Parse(TxtId.Text);
            int idUsuario = Convert.ToInt32(ComboUsuarios.SelectedValue);

            string cepEndereco = TxtCep.Text,
                   ruaEndereco = TxtRua.Text,
                   numeroEndereco = TxtNumero.Text,
                   complementoEndereco = TxtComplemento.Text,
                   bairroEndereco = TxtBairro.Text,
                   cidadeEndereco = TxtCidade.Text,
                   ufEndereco = TxtUf.Text;

            // Enviar para os atributos da classe Enderecos pelo método Set

            endereco.SetId(idEndereco);
            endereco.SetUsuarioId(idUsuario);
            endereco.SetCep(cepEndereco);
            endereco.SetRua(ruaEndereco);
            endereco.SetNumero(numeroEndereco);
            endereco.SetComplemento(complementoEndereco);
            endereco.SetBairro(bairroEndereco);
            endereco.SetCidade(cidadeEndereco);
            endereco.SetUf(ufEndereco);

            // Alterando endereço

            endereco.AlterarEndereco();

            MessageBox.Show("Endereço alterado com sucesso!");
            MostrarDadosEnderecos();
            LimparDados();
        }


        // Excluir endereço

        private void BtnExcluir_Click(object sender, EventArgs e)
        {
            int idEndereco = int.Parse(TxtId.Text);

            endereco.SetId(idEndereco);
            endereco.ExcluirEndereco();

            MessageBox.Show("Endereço excluído com sucesso!");
            MostrarDadosEnderecos();
            LimparDados();
        }


        // Limpar dados

        private void LimparDados()
        {
            TxtId.Clear();
            TxtCep.Clear();
            TxtRua.Clear();
            TxtNumero.Clear();
            TxtComplemento.Clear();
            TxtBairro.Clear();
            TxtCidade.Clear();
            TxtUf.Clear();
            ComboUsuarios.SelectedIndex = -1;
        }

        private void BtnLimpar_Click(object sender, EventArgs e)
        {
            LimparDados();
        }


        // Mostrar usuários

        private void MostrarUsuarios()
        {
            ComboUsuarios.DataSource = usuario.ListarUsuarios();
            ComboUsuarios.DisplayMember = "nome";
            ComboUsuarios.ValueMember = "id";
            ComboUsuarios.SelectedIndex = -1;
        }


        // Mostrar endereços

        private void MostrarDadosEnderecos()
        {
            DtgEnderecos.DataSource = endereco.ListarEnderecos();
        }

        private void FrmEnderecos_Load(object sender, EventArgs e)
        {
            MostrarUsuarios();
            MostrarDadosEnderecos();
            LimparDados();
        }


        // Selecionar endereço na tabela

        private void DtgEnderecos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            TxtId.Text = DtgEnderecos.Rows[e.RowIndex].Cells["id"].Value.ToString();

            ComboUsuarios.SelectedValue = Convert.ToInt32(
                DtgEnderecos.Rows[e.RowIndex].Cells["usuario_id"].Value);

            TxtCep.Text = DtgEnderecos.Rows[e.RowIndex].Cells["cep"].Value.ToString();
            TxtRua.Text = DtgEnderecos.Rows[e.RowIndex].Cells["rua"].Value.ToString();
            TxtNumero.Text = DtgEnderecos.Rows[e.RowIndex].Cells["numero"].Value.ToString();
            TxtComplemento.Text = DtgEnderecos.Rows[e.RowIndex].Cells["complemento"].Value.ToString();
            TxtBairro.Text = DtgEnderecos.Rows[e.RowIndex].Cells["bairro"].Value.ToString();
            TxtCidade.Text = DtgEnderecos.Rows[e.RowIndex].Cells["cidade"].Value.ToString();
            TxtUf.Text = DtgEnderecos.Rows[e.RowIndex].Cells["uf"].Value.ToString();
        }
    }
}
