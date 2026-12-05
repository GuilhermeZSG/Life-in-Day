using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace LifeInDay.Telas
{
    public partial class TelaVisaoGeral : UserControl
    {
        public TelaVisaoGeral()
        {
            InitializeComponent();
        }

        private void TelaVisaoGeral_Load(object sender, EventArgs e)
        {
            try
            {
                using var db = new LifeInDay.Data.BancoContext();
                var semana = DateTime.Now.AddDays(-7);

                lblTotal.Text = db.ControleUsuarios.Count().ToString();
                lblNovos.Text = db.ControleUsuarios.Count(u => u.CriadoEm >= semana).ToString();
                lblSuspensos.Text = db.ControleUsuarios.Count(u => u.Status == "suspenso").ToString();

                var habitos = db.Database.SqlQueryRaw<ItemGrafico>(
                 @"SELECT nome AS Nome, COUNT(DISTINCT usuario_id) AS Total
                 FROM habitos WHERE arquivado = 0
                 GROUP BY nome ORDER BY Total DESC LIMIT 5").ToList();

                var modulos = db.Database.SqlQueryRaw<ItemGrafico>(
                 @"SELECT CAST(modulo AS CHAR) AS Nome, COUNT(*) AS Total
                 FROM modulos_usuario WHERE ativo = 1
                 GROUP BY modulo ORDER BY Total DESC LIMIT 5").ToList();

                DesenharBarras(pnlHabitos, "Hábitos mais usados", habitos, Color.FromArgb(255, 20, 147));
                DesenharBarras(pnlModulos, "Módulos mais ligados", modulos, Color.FromArgb(155, 48, 255));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private class ItemGrafico
        {
            public string Nome { get; set; } = "";
            public long Total { get; set; }
        }

        private void DesenharBarras(Panel quadro, string titulo, List<ItemGrafico> itens, Color cor)
        {
            quadro.RightToLeft = RightToLeft.No;
            quadro.Controls.Clear();
            int largura = quadro.Width - 40;

            quadro.Controls.Add(new Label
            {
                Text = titulo,
                Location = new Point(20, 15),
                Size = new Size(largura, 30),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.Black
            });

            if (itens.Count == 0)
            {
                quadro.Controls.Add(new Label
                {
                    Text = "Sem dados ainda",
                    Location = new Point(20, 60),
                    AutoSize = true,
                    ForeColor = Color.Gray
                });
                return;
            }

            long maior = itens.Max(i => i.Total);
            int y = 60;

            foreach (var item in itens)
            {
                quadro.Controls.Add(new Label
                {
                    Text = item.Nome,
                    Location = new Point(20, y),
                    Size = new Size(largura / 2, 25),
                    ForeColor = Color.Black
                });
                quadro.Controls.Add(new Label
                {
                    Text = $"{item.Total} usuários",
                    Location = new Point(20 + largura / 2, y),
                    Size = new Size(largura / 2, 25),
                    TextAlign = ContentAlignment.TopRight,
                    ForeColor = Color.Gray
                });

                var fundo = new Panel
                {
                    Location = new Point(20, y + 28),
                    Size = new Size(largura, 8),
                    BackColor = Color.FromArgb(235, 235, 240)
                };
                fundo.Controls.Add(new Panel
                {
                    Size = new Size((int)(largura * item.Total / maior), 8),
                    BackColor = cor
                });
                quadro.Controls.Add(fundo);

                y += 53;
            }
        }
    }
}
