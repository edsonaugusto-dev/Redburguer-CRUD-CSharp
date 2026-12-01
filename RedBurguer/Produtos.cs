using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedBurguer
{
    internal class Produtos
    {
        private string nome, categoria;
        private int id;
        private decimal preco, avaliacao;


        // Sets

        public void SetId(int id)
        {
            this.id = id;
        }

        public void SetNome(string nome)
        {
            this.nome = nome;
        }

        public void SetPreco(decimal preco)
        {
            this.preco = preco;
        }

        public void SetAvaliacao(decimal avaliacao)
        {
            this.avaliacao = avaliacao;
        }

        public void SetCategoria(string categoria)
        {
            this.categoria = categoria;
        }


        // Gets

        public int GetId()
        {
            return id;
        }

        public string GetNome()
        {
            return nome;
        }

        public decimal GetPreco()
        {
            return preco;
        }

        public decimal GetAvaliacao()
        {
            return avaliacao;
        }

        public string GetCategoria()
        {
            return categoria;
        }


        // Instanciando a classe Conexao

        Conexao con = new Conexao();


        // Métodos CRUD

        public void AlterarProduto()
        {
            string alterar = $"UPDATE produtos SET nome = '{nome}', preco = '{preco.ToString(System.Globalization.CultureInfo.InvariantCulture)}', avaliacao = '{avaliacao.ToString(System.Globalization.CultureInfo.InvariantCulture)}', categoria = '{categoria}' WHERE id = '{id}';";
            con.ExecutarComando(alterar);
        }

        public void ExcluirProduto()
        {
            string deletar = $"DELETE FROM produtos WHERE id = '{id}';";
            con.ExecutarComando(deletar);
        }


        // Método para executar SELECT

        public DataTable ListarProdutos()
        {
            string listar = "SELECT id, nome, preco, avaliacao, categoria FROM produtos ORDER BY id;";
            return con.ExecutarConsulta(listar);
        }
    }
}
