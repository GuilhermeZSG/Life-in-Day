using System;
using System.Linq;
using System.Windows.Forms;
using TelasDesigner;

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
    }
}