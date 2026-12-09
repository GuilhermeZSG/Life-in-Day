using BCrypt.Net;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LifeInDay.Forms
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            try
            {
                using var db = new LifeInDay.Data.BancoContext();
                string login = txtEmail.Text.Trim();
                var u = db.ControleUsuarios.FirstOrDefault(x => x.Email == login);

                if (u == null || !BCrypt.Net.BCrypt.Verify(txtSenha.Text, u.SenhaHash))
                {
                    MessageBox.Show("Login ou senha incorretos");
                    return;
                }
                if (u.Status != "ativo")
                {
                    MessageBox.Show("Conta suspensa");
                    return;
                }

                MessageBox.Show($"Bem-vindo, {u.Nome}!");
                Sessao.AdminId = u.IdUsuario;
                DialogResult = DialogResult.OK;   // fecha o login e abre o Form1
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }
    }
}
