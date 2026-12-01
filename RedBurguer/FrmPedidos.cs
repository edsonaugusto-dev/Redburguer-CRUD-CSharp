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
    public partial class FrmPedidos : Form
    {
        public FrmPedidos()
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

        private void BtnPedidos_Click(object sender, EventArgs e)
        {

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

        private void BtnProdutos_Click(object sender, EventArgs e)
        {
            FrmProdutos produtos = new FrmProdutos();
            this.Hide();
            produtos.ShowDialog();
            this.Close();
        }


        // Botões

        Pedidos pedido = new Pedidos();


        // Importar JSON

        private void BtnJSON_Click(object sender, EventArgs e)
        {
            ImportarJSON importar = new ImportarJSON();

            importar.ImportarArquivo();
            MostrarDadosPedidos();
        }


        // Mostrar pedidos

        private void MostrarDadosPedidos()
        {
            DtgPedidos.DataSource = pedido.ListarPedidos();
            DtgPedidos.ReadOnly = true;
            DtgPedidos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void FrmPedidos_Load(object sender, EventArgs e)
        {
            MostrarDadosPedidos();
            LimparDados();
        }


        // Selecionar pedido na tabela

        private void DtgPedidos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow linha = DtgPedidos.Rows[e.RowIndex];

            TxtId.Text = Convert.ToString(linha.Cells["id"].Value);
            TxtUsuarioId.Text = Convert.ToString(linha.Cells["usuario_id"].Value);
            TxtCliente.Text = Convert.ToString(linha.Cells["cliente"].Value);
            TxtProdutos.Text = Convert.ToString(linha.Cells["produtos_comprados"].Value);
            TxtEndereco.Text = Convert.ToString(linha.Cells["endereco_entrega"].Value);
            TxtData.Text = Convert.ToString(linha.Cells["data_hora"].Value);
            TxtTotal.Text = Convert.ToString(linha.Cells["total"].Value);
            ComboStatus.Text = Convert.ToString(linha.Cells["status"].Value);
        }


        // Limpar dados

        private void LimparDados()
        {
            TxtId.Clear();
            TxtUsuarioId.Clear();
            TxtCliente.Clear();
            TxtProdutos.Clear();
            TxtEndereco.Clear();
            TxtData.Clear();
            TxtTotal.Clear();
            ComboStatus.SelectedIndex = -1;
        }

        private void BtnLimpar_Click(object sender, EventArgs e)
        {
            LimparDados();
        }


        // Alterar status do pedido

        private void BtnAlterar_Click(object sender, EventArgs e)
        {
            // Armazenar os dados
            int idPedido = int.Parse(TxtId.Text);
            string statusPedido = ComboStatus.Text;

            // Enviar os dados para a classe Pedidos
            pedido.SetId(idPedido);
            pedido.SetStatus(statusPedido);

            // Alterar no MySQL
            pedido.AlterarStatus();

            MessageBox.Show("Status alterado com sucesso!");
            MostrarDadosPedidos();
            LimparDados();
        }


        // Excluir pedido

        private void BtnExcluir_Click(object sender, EventArgs e)
        {
            int idPedido = int.Parse(TxtId.Text);

            // Confirmar cancelamento
            if (MessageBox.Show("Deseja cancelar e excluir este pedido?",
                "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // Enviar os dados para a classe Pedidos
                pedido.SetId(idPedido);
                pedido.SetStatus("Cancelado");

                // Cancelar e excluir pedido no MySQL
                pedido.AlterarStatus();
                pedido.ExcluirPedido();

                MessageBox.Show("Pedido excluído com sucesso!");
                MostrarDadosPedidos();
                LimparDados();
            }
        }
    }
}