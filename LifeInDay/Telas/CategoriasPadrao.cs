using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace TelasDesigner
{
    /// <summary>Somente o visual: edite no designer (clique duas vezes neste arquivo no Gerenciador de Soluções).</summary>
    public partial class CategoriasPadrao : UserControl
    {
        private List<Categoria> categorias = new List<Categoria>();
        private object dgvCategorias;

        public CategoriasPadrao()
        {
            InitializeComponent();
        }

        private void btnNovaCategoria_Click(object sender, EventArgs e)
        {
            Categoria nova = PedirCategoria();

            if (nova == null) return; // o usuário cancelou

            if (nova.Nome == "")
            {
                MessageBox.Show("Digite um nome para a categoria.");
                return;
            }

            if (categorias.Any(c => c.Nome.Equals(nova.Nome, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Essa categoria já existe.");
                return;
            }

            categorias.Add(nova);
            grade.Rows.Add(nova.Nome, nova.Tipo); // mostra na tabela
        }

        private Categoria PedirCategoria()
        {
            using (var janela = new Form { Text = "Nova categoria", ClientSize = new Size(300, 125), StartPosition = FormStartPosition.CenterParent })
            {
                var txtNome = new TextBox { Left = 15, Top = 15, Width = 270 };
                var cmbTipo = new ComboBox { Left = 15, Top = 50, Width = 270, DropDownStyle = ComboBoxStyle.DropDownList };
                cmbTipo.Items.AddRange(new object[] { "Lazer", "Despesa", "Outros" });
                cmbTipo.SelectedIndex = 0;

                var btnOk = new Button { Text = "Salvar", Left = 210, Top = 85, DialogResult = DialogResult.OK };

                janela.Controls.AddRange(new Control[] { txtNome, cmbTipo, btnOk });
                janela.AcceptButton = btnOk;

                if (janela.ShowDialog(this) != DialogResult.OK) return null;

                return new Categoria { Nome = txtNome.Text.Trim(), Tipo = cmbTipo.Text };
            }
        }
    }

    public class Categoria
    {
        public string Nome { get; set; }
        public string Tipo { get; set; }
    }
}