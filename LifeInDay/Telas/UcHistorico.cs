using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using LifeInDay.Data;

namespace TelasDesigner
{
    public partial class UcHistorico : UserControl
    {
        private class ItemCombo
        {
            public string? Codigo { get; set; }
            public string Texto { get; set; } = "";
            public override string ToString() => Texto;
        }

        private class RegistroHistorico
        {
            public DateTime Quando { get; set; }
            public string Administrador { get; set; } = "";
            public string Acao { get; set; } = "";
            public string? Entidade { get; set; }
            public long? EntidadeId { get; set; }
            public string? Detalhes { get; set; }
        }

        private class LinhaHistorico
        {
            public DateTime DataHora { get; set; }
            public string Administrador { get; set; } = "";
            public string Acao { get; set; } = "";
            public string Alvo { get; set; } = "";
        }

        private static readonly int?[] Periodos = { 7, 30, 90, null };

        private static readonly Dictionary<string, string> NomesAcoes = new()
        {
            ["suspender_usuario"] = "Suspender usuário",
            ["reativar_usuario"] = "Reativar usuário",
            ["excluir_usuario"] = "Excluir usuário",
            ["criar_habito_padrao"] = "Criar hábito padrão",
            ["editar_habito_padrao"] = "Editar hábito padrão"
        };

        private bool _pronto = false;

        private bool EmDesign =>
            DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

        public UcHistorico()
        {
            InitializeComponent();

            cboAdmin.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAcao.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPeriodo.DropDownStyle = ComboBoxStyle.DropDownList;

            ConfigurarGrade();

            cboAdmin.SelectedIndexChanged += (s, e) => Carregar();
            cboAcao.SelectedIndexChanged += (s, e) => Carregar();
            cboPeriodo.SelectedIndexChanged += (s, e) => Carregar();

            Load += (s, e) => Iniciar();
        }

        private void ConfigurarGrade()
        {
            grade.AutoGenerateColumns = false;
            grade.Columns.Clear();
            grade.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DataHora",
                HeaderText = "Data e hora",
                FillWeight = 20,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            });
            grade.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Administrador", HeaderText = "Administrador", FillWeight = 22 });
            grade.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Acao", HeaderText = "Ação", FillWeight = 22 });
            grade.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Alvo", HeaderText = "Alvo", FillWeight = 36 });

            grade.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grade.ReadOnly = true;
            grade.AllowUserToAddRows = false;
            grade.AllowUserToDeleteRows = false;
            grade.RowHeadersVisible = false;
            grade.MultiSelect = false;
            grade.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private static string TextoAcao(string codigo)
        {
            if (NomesAcoes.TryGetValue(codigo, out var texto)) return texto;
            var limpo = codigo.Replace('_', ' ');
            return limpo.Length == 0 ? codigo : char.ToUpper(limpo[0]) + limpo.Substring(1);
        }

        private void Iniciar()
        {
            if (EmDesign) return;

            try
            {
                using var db = new BancoContext();

                // Administradores
                cboAdmin.Items.Clear();
                cboAdmin.Items.Add(new ItemCombo { Codigo = null, Texto = "Todos" });
                var admins = db.ControleUsuarios
                    .Where(u => u.Perfil == "admin")
                    .OrderBy(u => u.Nome)
                    .Select(u => new { u.IdUsuario, u.Nome })
                    .ToList();
                foreach (var a in admins)
                    cboAdmin.Items.Add(new ItemCombo { Codigo = a.IdUsuario.ToString(), Texto = a.Nome });
                cboAdmin.SelectedIndex = 0;

                // Ações (as conhecidas + as que já existem no histórico)
                var acoes = new HashSet<string>(NomesAcoes.Keys);
                foreach (var a in db.Database
                    .SqlQueryRaw<string>("SELECT DISTINCT acao AS Value FROM historico_admin")
                    .ToList())
                    acoes.Add(a);

                cboAcao.Items.Clear();
                cboAcao.Items.Add(new ItemCombo { Codigo = null, Texto = "Todas" });
                foreach (var a in acoes.OrderBy(TextoAcao))
                    cboAcao.Items.Add(new ItemCombo { Codigo = a, Texto = TextoAcao(a) });
                cboAcao.SelectedIndex = 0;

                // Período
                cboPeriodo.Items.Clear();
                cboPeriodo.Items.AddRange(new object[]
                {
                    "Últimos 7 dias", "Últimos 30 dias", "Últimos 90 dias", "Todo o período"
                });
                cboPeriodo.SelectedIndex = 1;

                _pronto = true;
                Carregar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void Carregar()
        {
            if (EmDesign || !_pronto) return;

            try
            {
                string sql = @"
                    SELECT h.criado_em AS Quando,
                           COALESCE(u.nome, 'Administrador removido') AS Administrador,
                           h.acao AS Acao,
                           h.entidade AS Entidade,
                           CAST(h.entidade_id AS SIGNED) AS EntidadeId,
                           CAST(h.detalhes AS CHAR) AS Detalhes
                    FROM historico_admin h
                    LEFT JOIN usuarios u ON u.id = h.admin_id
                    WHERE 1 = 1";

                var parametros = new List<object>();

                int? dias = Periodos[Math.Max(0, cboPeriodo.SelectedIndex)];
                if (dias != null)
                {
                    sql += " AND h.criado_em >= {" + parametros.Count + "}";
                    parametros.Add(DateTime.Today.AddDays(-dias.Value));
                }

                if (cboAdmin.SelectedItem is ItemCombo admin && admin.Codigo != null)
                {
                    sql += " AND h.admin_id = {" + parametros.Count + "}";
                    parametros.Add(uint.Parse(admin.Codigo));
                }

                if (cboAcao.SelectedItem is ItemCombo acao && acao.Codigo != null)
                {
                    sql += " AND h.acao = {" + parametros.Count + "}";
                    parametros.Add(acao.Codigo);
                }

                sql += " ORDER BY h.criado_em DESC LIMIT 500";

                using var db = new BancoContext();
                var registros = db.Database
                    .SqlQueryRaw<RegistroHistorico>(sql, parametros.ToArray())
                    .ToList();

                grade.DataSource = registros.Select(r => new LinhaHistorico
                {
                    DataHora = r.Quando,
                    Administrador = r.Administrador,
                    Acao = TextoAcao(r.Acao),
                    Alvo = MontarAlvo(r)
                }).ToList();

                grade.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private static string MontarAlvo(RegistroHistorico r)
        {
            string? detalhe = null;

            if (!string.IsNullOrWhiteSpace(r.Detalhes))
            {
                try
                {
                    using var doc = JsonDocument.Parse(r.Detalhes);
                    foreach (var chave in new[] { "email", "nome" })
                    {
                        if (doc.RootElement.TryGetProperty(chave, out var valor))
                        {
                            detalhe = valor.GetString();
                            break;
                        }
                    }
                }
                catch (JsonException) { }
            }

            string tipo = r.Entidade switch
            {
                "usuario" => "Usuário",
                "habito_modelo" => "Hábito padrão",
                "categoria" => "Categoria",
                null => "—",
                _ => r.Entidade
            };

            if (!string.IsNullOrEmpty(detalhe)) return $"{tipo}: {detalhe}";
            return r.EntidadeId != null ? $"{tipo} #{r.EntidadeId}" : tipo;
        }
    }
}