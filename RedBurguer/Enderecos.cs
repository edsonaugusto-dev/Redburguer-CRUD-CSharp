using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedBurguer
{
    internal class Enderecos
    {
        private int id, usuario_id;
        private string cep, rua, numero, complemento, bairro, cidade, uf;


        // Sets

        public void SetId(int id)
        {
            this.id = id;
        }

        public void SetUsuarioId(int usuario_id)
        {
            this.usuario_id = usuario_id;
        }

        public void SetCep(string cep)
        {
            this.cep = cep;
        }

        public void SetRua(string rua)
        {
            this.rua = rua;
        }

        public void SetNumero(string numero)
        {
            this.numero = numero;
        }

        public void SetComplemento(string complemento)
        {
            this.complemento = complemento;
        }

        public void SetBairro(string bairro)
        {
            this.bairro = bairro;
        }

        public void SetCidade(string cidade)
        {
            this.cidade = cidade;
        }

        public void SetUf(string uf)
        {
            this.uf = uf;
        }


        // Gets

        public int GetId()
        {
            return id;
        }

        public int GetUsuarioId()
        {
            return usuario_id;
        }

        public string GetCep()
        {
            return cep;
        }

        public string GetRua()
        {
            return rua;
        }

        public string GetNumero()
        {
            return numero;
        }

        public string GetComplemento()
        {
            return complemento;
        }

        public string GetBairro()
        {
            return bairro;
        }

        public string GetCidade()
        {
            return cidade;
        }

        public string GetUf()
        {
            return uf;
        }


        // Instanciando a classe Conexao

        Conexao con = new Conexao();


        // Métodos CRUD

        public void InserirEndereco()
        {
            string inserir = $"INSERT INTO enderecos (usuario_id, cep, rua, numero, complemento, bairro, cidade, uf) VALUES ('{usuario_id}', '{cep}', '{rua}', '{numero}', '{complemento}', '{bairro}', '{cidade}', '{uf}');";
            con.ExecutarComando(inserir);
        }

        public void AlterarEndereco()
        {
            string alterar = $"UPDATE enderecos SET usuario_id = '{usuario_id}', cep = '{cep}', rua = '{rua}', numero = '{numero}', complemento = '{complemento}', bairro = '{bairro}', cidade = '{cidade}', uf = '{uf}' WHERE id = '{id}';";
            con.ExecutarComando(alterar);
        }

        public void ExcluirEndereco()
        {
            string deletar = $"DELETE FROM enderecos WHERE id = '{id}';";
            con.ExecutarComando(deletar);
        }


        // Método para executar SELECT

        public DataTable ListarEnderecos()
        {
            string listar = "SELECT enderecos.id, enderecos.usuario_id, usuarios.nome AS cliente, enderecos.cep, enderecos.rua, enderecos.numero, enderecos.complemento, enderecos.bairro, enderecos.cidade, enderecos.uf FROM enderecos INNER JOIN usuarios ON enderecos.usuario_id = usuarios.id ORDER BY enderecos.id;";

            return con.ExecutarConsulta(listar);
        }
    }
}
