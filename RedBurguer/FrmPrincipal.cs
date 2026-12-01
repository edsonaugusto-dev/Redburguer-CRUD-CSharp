using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography;

namespace RedBurguer
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void BtnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Instanciar Usuários
        Usuarios usuario = new Usuarios();

        // Procurando o nome e senha para Login do Administrador

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            usuario.SetNome(txtNome.Text);
            usuario.SetSenha(TxtSenha.Text);

            if (usuario.PesquisarAdministradores())
            {
                // Instanciar Menu

                FrmMenu menu = new FrmMenu();

                menu.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Nome ou Senha incorretos!");
            }
        }
    }
}
