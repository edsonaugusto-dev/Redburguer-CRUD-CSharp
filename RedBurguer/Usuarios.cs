using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedBurguer
{
    internal class Usuarios
    {
        private string nome, senha, email, telefone;
        private int id;


        // Sets

        public void SetNome(string nome)
        {
            this.nome = nome;
        }

        public void SetSenha(string senha)
        {
            this.senha = senha;
        }

        public void SetTelefone(string telefone)
        {
            this.telefone = telefone;
        }

        public void SetEmail(string email)
        {
            this.email = email;
        }

        public void SetId(int id)
        {
            this.id = id;
        }


        // Gets

        public string GetNome()
        {
            return nome;
        }

        public string GetSenha()
        {
            return senha;
        }

        public string GetEmail()
        {
            return email;
        }

        public string GetTelefone()
        {
            return telefone;
        }

        public int GetId()
        {
            return id;
        }


        // Instanciando a classe Conexao

        Conexao con = new Conexao();


        // Achar o administrador

        public bool PesquisarAdministradores()
        {
            string pesquisa = $"SELECT * FROM administradores WHERE nome = '{this.nome}' AND senha = '{this.senha}';";
            DataTable resultado = con.ExecutarConsulta(pesquisa);

            if (resultado.Rows.Count > 0)
                return true;
            else
                return false;
        }


        // Métodos CRUD

        public void InserirUsuario()
        {
            string inserir = $"INSERT INTO usuarios VALUES (null, '{nome}', '{senha}', '{email}', '{telefone}');";
            con.ExecutarComando(inserir);
        }

        public void AlterarUsuario()
        {
            string alterar = $"UPDATE usuarios SET nome = '{nome}', senha = '{senha}', email = '{email}', telefone = '{telefone}' WHERE id = '{id}';";
            con.ExecutarComando(alterar);
        }


        public void ExcluirUsuario()
        {
            // Excluir pedidos do usuário
            string pedidos = $"DELETE FROM pedidos WHERE usuario_id = '{id}';";
            con.ExecutarComando(pedidos);

            // Excluir endereço do usuário
            string enderecos = $"DELETE FROM enderecos WHERE usuario_id = '{id}';";
            con.ExecutarComando(enderecos);

            // Excluir usuário
            string deletar = $"DELETE FROM usuarios WHERE id = '{id}';";
            con.ExecutarComando(deletar);
        }



        // Método para executar SELECT

        public DataTable ListarUsuarios()
        {
            string listar = "SELECT * FROM usuarios ORDER BY nome;";
            return con.ExecutarConsulta(listar);
        }
    }
}
