using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedBurguer
{
    internal class Pedidos
    {
        private int id;
        private string status;


        // Sets

        public void SetId(int id)
        {
            this.id = id;
        }

        public void SetStatus(string status)
        {
            this.status = status;
        }


        // Instanciando a classe Conexao

        Conexao con = new Conexao();


        // Métodos CRUD

        public void AlterarStatus()
        {
            string alterar = $"UPDATE pedidos SET status = '{status}' WHERE id = '{id}';";
            con.ExecutarComando(alterar);
        }

        public void ExcluirPedido()
        {
            string deletar = $"DELETE FROM pedidos WHERE id = '{id}' AND status = 'Cancelado';";
            con.ExecutarComando(deletar);
        }


        // Método para executar SELECT

        public DataTable ListarPedidos()
        {
            string listar = "SELECT pedidos.*, usuarios.nome AS cliente FROM pedidos INNER JOIN usuarios ON pedidos.usuario_id = usuarios.id ORDER BY pedidos.id DESC;";
            return con.ExecutarConsulta(listar);
        }
    }
}
