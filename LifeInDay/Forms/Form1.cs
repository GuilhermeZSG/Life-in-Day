using System.Linq;
using LifeInDay.Telas;
using TelasDesigner;

namespace LifeInDay
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void icbCategorias_Click(object sender, EventArgs e)
        {
            AbrirTela(new CategoriasPadrao());
        }

        private void BtnSair_Click(object sender, EventArgs e)
        {
            var resposta = MessageBox.Show("Deseja sair?", "Sair",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resposta == DialogResult.Yes)
            {
                Application.Restart();
            }
        }

        private void AbrirTela(Control tela)
        {
            foreach (Control c in pnlConteudo.Controls.Cast<Control>().ToList())
                c.Dispose();

            if (tela is Form form)
            {
                form.TopLevel = false;
                form.FormBorderStyle = FormBorderStyle.None;
            }

            tela.Dock = DockStyle.Fill;
            pnlConteudo.Controls.Add(tela);
            tela.Show();
        }

        private void icbVisaoGeral_Click(object sender, EventArgs e)
        {
            AbrirTela(new TelaVisaoGeral());
        }
    }
}
