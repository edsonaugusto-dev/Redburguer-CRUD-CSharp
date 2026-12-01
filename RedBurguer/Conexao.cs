using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Collections;

namespace RedBurguer
{
    internal class Conexao
    {
        MySqlConnection conn;

        private void Conectar()
        {
            try
            {
                string dadosConexao = "Persist security info = false; server = localhost; database = redburguer; uid = root; pwd=";
                conn = new MySqlConnection(dadosConexao);
                conn.Open();
            }
            catch (MySqlException ex)
            {
                throw new Exception("Conexão não estabelecida. " + ex.Message);
            }
        }

        //Método que executa instruções que não retornam valor: INSERT, UPDATE e DELETE

        public void ExecutarComando(string sql)
        {
            Conectar();

            try
            {
                MySqlCommand comando = new MySqlCommand(sql, conn);
                comando.ExecuteNonQuery();
            }
            catch (MySqlException ex)
            {
                throw new Exception("Instrução não executada. " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }



        //Método que executa instruções SELECT (retorna valor - DataTable)

        public DataTable ExecutarConsulta(string query)
        {
            Conectar();

            try
            {
                DataTable dt = new DataTable();

                MySqlCommand comando = new MySqlCommand(query, conn);
                MySqlDataAdapter dados = new MySqlDataAdapter(comando);

                dados.Fill(dt);

                return dt;
            }
            catch (MySqlException ex)
            {
                throw new Exception("Erro ao executar comando SELECT: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

    }
}
