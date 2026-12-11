using System;
using System.Linq;
using System.Windows.Forms;
using TelasDesigner;
using System.Drawing.Drawing2D;
using FontAwesome.Sharp;

namespace LifeInDay
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            icbVisaoGeral.Click += (s, e) => AbrirTela(new UcVisaoGeral());
            icbUsuarios.Click += (s, e) => AbrirTela(new UcUsuarios());
            icbHistorico.Click += (s, e) => AbrirTela(new UcHistorico());
            icbHabitos.Click += (s, e) => AbrirTela(new UcHabitosPadrao());
            icbCategorias.Click += (s, e) => AbrirTela(new UcCategoriasPadrao());

            btnSair.Click += (s, e) =>
            {
                var resposta = MessageBox.Show("Deseja sair?", "Sair",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resposta == DialogResult.Yes)
                    Application.Restart();
            };

            AbrirTela(new UcVisaoGeral());
        }

        private void AbrirTela(Control tela)
        {
            foreach (Control c in pnlConteudo.Controls.Cast<Control>().ToList())
                c.Dispose();

            tela.Dock = DockStyle.Fill;
            pnlConteudo.Controls.Add(tela);
        }

        private void pnlMenu_Paint(object sender, PaintEventArgs e)
        {
            if (pnlMenu.Width == 0 || pnlMenu.Height == 0)
                return;

            using (LinearGradientBrush degrade = new LinearGradientBrush(
                pnlMenu.ClientRectangle,
                Color.FromArgb(243, 229, 252),
                Color.FromArgb(211, 180, 232),
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(
                    degrade,
                    pnlMenu.ClientRectangle
                );
            }
        }

        private void pnlMenu_Resize(object sender, EventArgs e)
        {
            pnlMenu.Invalidate();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void SelecionarBotao(IconButton botaoSelecionado)
        {
            foreach (Control controle in pnlMenu.Controls)
            {
                if (controle is IconButton botao)
                {
                    botao.BackColor = Color.Transparent;
                    botao.ForeColor = Color.FromArgb(86, 49, 107);
                    botao.IconColor = Color.FromArgb(86, 49, 107);
                }
            }

            botaoSelecionado.BackColor = Color.FromArgb(149, 101, 181);
            botaoSelecionado.ForeColor = Color.White;
            botaoSelecionado.IconColor = Color.White;
        }

        private void icbVisaoGeral_Click(object sender, EventArgs e)
        {
            SelecionarBotao((IconButton)sender);
        }

        private void icbUsuarios_Click(object sender, EventArgs e)
        {
            SelecionarBotao((IconButton)sender);
        }

        private void icbHabitos_Click(object sender, EventArgs e)
        {
            SelecionarBotao((IconButton)sender);
        }

        private void icbCategorias_Click(object sender, EventArgs e)
        {
            SelecionarBotao((IconButton)sender);
        }

        private void icbHistorico_Click(object sender, EventArgs e)
        {
            SelecionarBotao((IconButton)sender);
        }
    }



}

