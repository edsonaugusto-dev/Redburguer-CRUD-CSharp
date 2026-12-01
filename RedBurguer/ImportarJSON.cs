using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace RedBurguer
{
    // Dados do JSON

    public class DadosPedidoJSON
    {
        public string usuario_nome { get; set; }
        public string usuario_email { get; set; }
        public string produtos_comprados { get; set; }
        public string endereco_entrega { get; set; }
        public string data_hora { get; set; }
        public decimal total { get; set; }
    }


    internal class ImportarJSON
    {
        // Instanciando a classe Conexao

        Conexao con = new Conexao();


        // Escolher arquivo JSON

        public void ImportarArquivo()
        {
            OpenFileDialog arquivo = new OpenFileDialog();

            arquivo.Title = "Escolher pedido do RedBurguer";
            arquivo.Filter = "Arquivos JSON (*.json)|*.json";

            if (arquivo.ShowDialog() == DialogResult.OK)
            {
                string mensagem = Importar(arquivo.FileName);
                MessageBox.Show(mensagem);
            }
        }


        // Importar pedido

        public string Importar(string caminho)
        {
            // Ler arquivo JSON

            string texto = File.ReadAllText(caminho);

            JavaScriptSerializer leitor = new JavaScriptSerializer();

            DadosPedidoJSON dados = leitor.Deserialize<DadosPedidoJSON>(texto);

            if (dados == null)
                return "Arquivo JSON inválido.";


            // Data e valor do pedido

            DateTime data = DateTime.Parse(dados.data_hora).ToUniversalTime();
            string dataPedido = data.ToString("yyyy-MM-dd HH:mm:ss");

            string totalPedido = dados.total.ToString(CultureInfo.InvariantCulture);


            // Procurar usuário no MySQL

            string pesquisar = $"SELECT id FROM usuarios WHERE email = '{dados.usuario_email}';";

            DataTable resultado = con.ExecutarConsulta(pesquisar);

            if (resultado.Rows.Count == 0)
                return "Usuário não encontrado! Cadastre o cliente antes de importar.";

            int idUsuario = Convert.ToInt32(resultado.Rows[0]["id"]);


            // Verificar se o pedido já existe

            string verificar = $"SELECT id FROM pedidos WHERE usuario_id = '{idUsuario}' AND produtos_comprados = '{dados.produtos_comprados}' AND endereco_entrega = '{dados.endereco_entrega}' AND data_hora = '{dataPedido}' AND total = '{totalPedido}';";

            DataTable pedidos = con.ExecutarConsulta(verificar);

            if (pedidos.Rows.Count > 0)
                return "Esse pedido já foi importado!";


            // Inserir pedido no MySQL

            string inserir = $"INSERT INTO pedidos (usuario_id, produtos_comprados, endereco_entrega, data_hora, total) VALUES ('{idUsuario}', '{dados.produtos_comprados}', '{dados.endereco_entrega}', '{dataPedido}', '{totalPedido}');";

            con.ExecutarComando(inserir);

            return "Pedido importado com sucesso!";
        }
    }
}
