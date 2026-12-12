using BCrypt.Net;
using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace LifeInDay.Forms
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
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

        private void icbMostrarSenha_Click(object sender, EventArgs e)
        {
            txtSenha.UseSystemPasswordChar =
                !txtSenha.UseSystemPasswordChar;

            if (txtSenha.UseSystemPasswordChar)
            {
                icbMostrarSenha.IconChar = IconChar.EyeSlash;
            }
            else
            {
                icbMostrarSenha.IconChar = IconChar.Eye;
            }
        }

            private void Login_Paint(object sender, PaintEventArgs e)
        {
            if (ClientSize.Width == 0 || ClientSize.Height == 0)
                return;

            using (LinearGradientBrush degrade = new LinearGradientBrush(
                ClientRectangle,
                Color.FromArgb(249, 247, 252),
                Color.FromArgb(235, 218, 248),
                LinearGradientMode.ForwardDiagonal))
            {
                e.Graphics.FillRectangle(degrade, ClientRectangle);
            }
        }
    }

}
