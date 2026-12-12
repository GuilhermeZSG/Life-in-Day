using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using LifeInDay.Data;

namespace TelasDesigner
{
    public partial class UcVisaoGeral : UserControl
    {
        private class ItemRanking
        {
            public string Nome { get; set; } = "";
            public long Total { get; set; }
        }

        private static readonly int[] Periodos = { 7, 30, 90 };
        private static readonly Color Rosa = Color.FromArgb(255, 20, 147);
        private static readonly Color Roxo = Color.FromArgb(155, 48, 255);

        private bool EmDesign =>
            DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

        public UcVisaoGeral()
        {
            InitializeComponent();

            cboPeriodo.Items.AddRange(new object[]
            {
                "Últimos 7 dias", "Últimos 30 dias", "Últimos 90 dias"
            });
            cboPeriodo.SelectedIndex = 0;
            cboPeriodo.SelectedIndexChanged += (s, e) => Atualizar();

            Load += (s, e) => Atualizar();
        }

        private void Atualizar()
        {
            if (EmDesign) return;

            try
            {
                int dias = Periodos[cboPeriodo.SelectedIndex];
                DateTime desde = DateTime.Today.AddDays(-dias);

                using var db = new BancoContext();

                long ativos = db.Database.SqlQuery<long>($@"
                    SELECT COUNT(*) AS Value FROM usuarios u
                    WHERE u.perfil = 'usuario' AND (
                        EXISTS (SELECT 1 FROM registros_habito r
                                JOIN habitos h ON h.id = r.habito_id
                                WHERE h.usuario_id = u.id AND r.data >= {desde})
                     OR EXISTS (SELECT 1 FROM registros_diarios d
                                WHERE d.usuario_id = u.id AND d.data >= {desde}))")
                    .ToList().First();

                int novos = db.ControleUsuarios.Count(u => u.Perfil == "usuario" && u.CriadoEm >= desde);
                int total = db.ControleUsuarios.Count(u => u.Perfil == "usuario");
                int suspensas = db.ControleUsuarios.Count(u => u.Perfil == "usuario" && u.Status == "suspenso");

                lblTituloAtivos.Text = $"Usuários ativos ({dias} dias)";
                lblTituloNovos.Text = $"Novos cadastros ({dias} dias)";
                lblValorAtivos.Text = ativos.ToString();
                lblValorNovos.Text = novos.ToString();
                lblValorTotal.Text = total.ToString();
                lblValorSuspensas.Text = suspensas.ToString();

                var habitos = db.Database.SqlQueryRaw<ItemRanking>(
                    @"SELECT nome AS Nome, COUNT(DISTINCT usuario_id) AS Total
                      FROM habitos WHERE arquivado = 0
                      GROUP BY nome ORDER BY Total DESC LIMIT 5").ToList();

                var modulos = db.Database.SqlQueryRaw<ItemRanking>(
                    @"SELECT CAST(modulo AS CHAR) AS Nome, COUNT(*) AS Total
                      FROM modulos_usuario WHERE ativo = 1
                      GROUP BY modulo ORDER BY Total DESC LIMIT 5").ToList();

                PreencherRanking(tlpHabitos, habitos, Rosa);
                PreencherRanking(tlpModulos, modulos, Roxo);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void PreencherRanking(TableLayoutPanel tlp, List<ItemRanking> itens, Color cor)
        {
            tlp.SuspendLayout();

            foreach (Control c in tlp.Controls.Cast<Control>().ToList())
                c.Dispose();
            tlp.Controls.Clear();
            tlp.RowStyles.Clear();
            tlp.ColumnStyles.Clear();

            tlp.RightToLeft = RightToLeft.No;
            tlp.ColumnCount = 2;
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            tlp.RowCount = Math.Max(1, itens.Count * 2);

            if (itens.Count == 0)
            {
                tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                var vazio = new Label
                {
                    Text = "Sem dados ainda",
                    AutoSize = true,
                    ForeColor = Color.Gray,
                    Anchor = AnchorStyles.Left
                };
                tlp.Controls.Add(vazio, 0, 0);
                tlp.SetColumnSpan(vazio, 2);
                tlp.ResumeLayout(true);
                return;
            }

            long maior = itens.Max(i => i.Total);

            for (int i = 0; i < itens.Count; i++)
            {
                var item = itens[i];
                tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));

                tlp.Controls.Add(new Label
                {
                    Text = item.Nome,
                    AutoSize = true,
                    ForeColor = Color.Black,
                    Anchor = AnchorStyles.Left,
                    Margin = new Padding(0, 4, 0, 4)
                }, 0, i * 2);

                tlp.Controls.Add(new Label
                {
                    Text = $"{item.Total} usuários",
                    AutoSize = true,
                    ForeColor = Color.Gray,
                    Anchor = AnchorStyles.Right,
                    Margin = new Padding(0, 4, 0, 4)
                }, 1, i * 2);

                var trilho = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 8,
                    BackColor = Color.FromArgb(235, 235, 240),
                    Margin = new Padding(0, 0, 0, 14)
                };
                var barra = new Panel { Dock = DockStyle.Left, BackColor = cor, Width = 0 };
                trilho.Controls.Add(barra);

                double proporcao = (double)item.Total / maior;
                trilho.SizeChanged += (s, e) => barra.Width = (int)(trilho.Width * proporcao);

                tlp.Controls.Add(trilho, 0, i * 2 + 1);
                tlp.SetColumnSpan(trilho, 2);
            }

            tlp.ResumeLayout(true);
        }

        private void UcVisaoGeral_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}