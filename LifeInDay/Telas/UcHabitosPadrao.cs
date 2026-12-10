using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using LifeInDay;
using LifeInDay.Data;
using LifeInDay.Models;

namespace TelasDesigner
{
    public partial class UcHabitosPadrao : UserControl
    {
        private class LinhaHabito
        {
            public uint Id { get; set; }
            public string Nome { get; set; } = "";
            public string Tipo { get; set; } = "";
            public string? Unidade { get; set; }
            public decimal? Meta { get; set; }
            public string Situacao { get; set; } = "";
        }

        private class DadosHabito
        {
            public string Nome { get; set; } = "";
            public string Tipo { get; set; } = "sim_nao";
            public string? Unidade { get; set; }
            public decimal? Meta { get; set; }
            public bool Ativo { get; set; } = true;
        }

        private static readonly string[] TiposBanco = { "sim_nao", "quantidade", "tempo" };
        private static readonly string[] TiposTela = { "Sim/Não", "Quantidade", "Tempo" };

        private bool EmDesign =>
            DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

        public UcHabitosPadrao()
        {
            InitializeComponent();
            ConfigurarGrade();

            btnNovo.Click += (s, e) => NovoHabito();
            btnEditar.Click += (s, e) => EditarHabito();
            grade.SelectionChanged += (s, e) => AtualizarBotoes();
            grade.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) EditarHabito();
            };

            AtualizarBotoes();
            Load += (s, e) => Carregar();
        }

        private void ConfigurarGrade()
        {
            grade.AutoGenerateColumns = false;
            grade.Columns.Clear();
            grade.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nome", HeaderText = "Nome", FillWeight = 30 });
            grade.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Tipo", HeaderText = "Tipo", FillWeight = 18 });
            grade.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Unidade", HeaderText = "Unidade", FillWeight = 18 });
            grade.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Meta",
                HeaderText = "Meta",
                FillWeight = 12,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "0.##" }
            });
            grade.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Situacao", HeaderText = "Situação", FillWeight = 16 });

            grade.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grade.ReadOnly = true;
            grade.AllowUserToAddRows = false;
            grade.AllowUserToDeleteRows = false;
            grade.RowHeadersVisible = false;
            grade.MultiSelect = false;
            grade.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private LinhaHabito? Selecionada() =>
            grade.SelectedRows.Count > 0 ? grade.SelectedRows[0].DataBoundItem as LinhaHabito : null;

        private void AtualizarBotoes()
        {
            btnEditar.Enabled = Selecionada() != null;
        }

        private void Carregar()
        {
            if (EmDesign) return;

            try
            {
                using var db = new BancoContext();
                var dados = db.HabitosModelo.OrderBy(h => h.Nome).ToList();

                grade.DataSource = dados.Select(h => new LinhaHabito
                {
                    Id = h.Id,
                    Nome = h.Nome,
                    Tipo = TiposTela[Math.Max(0, Array.IndexOf(TiposBanco, h.Tipo))],
                    Unidade = h.Unidade,
                    Meta = h.MetaPadrao,
                    Situacao = h.Ativo ? "Ativo" : "Inativo"
                }).ToList();

                grade.ClearSelection();
                AtualizarBotoes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void NovoHabito()
        {
            var dados = PedirDados("Novo hábito padrão", null);
            if (dados == null) return;

            try
            {
                using var db = new BancoContext();
                var h = new HabitoModelo();
                Aplicar(h, dados);
                db.HabitosModelo.Add(h);
                db.SaveChanges();

                Registrar(db, "criar_habito_padrao", h.Id, h.Nome);
                Carregar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void EditarHabito()
        {
            var linha = Selecionada();
            if (linha == null)
            {
                MessageBox.Show("Selecione um hábito na tabela.");
                return;
            }

            try
            {
                using var db = new BancoContext();
                var h = db.HabitosModelo.Find(linha.Id);
                if (h == null) return;

                var dados = PedirDados("Editar hábito: " + h.Nome, new DadosHabito
                {
                    Nome = h.Nome,
                    Tipo = h.Tipo,
                    Unidade = h.Unidade,
                    Meta = h.MetaPadrao,
                    Ativo = h.Ativo
                });
                if (dados == null) return;

                Aplicar(h, dados);
                db.SaveChanges();

                Registrar(db, "editar_habito_padrao", h.Id, h.Nome);
                Carregar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private static void Aplicar(HabitoModelo h, DadosHabito d)
        {
            h.Nome = d.Nome;
            h.Tipo = d.Tipo;
            h.Unidade = d.Unidade;
            h.MetaPadrao = d.Meta;
            h.Ativo = d.Ativo;
        }

        // Janela de cadastro/edição, criada por código
        private DadosHabito? PedirDados(string titulo, DadosHabito? inicial)
        {
            using var f = new Form
            {
                Text = titulo,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                RightToLeft = RightToLeft.No,
                ClientSize = new Size(400, 300),
                BackColor = Color.White
            };

            var txtNome = new TextBox { Location = new Point(20, 38), Width = 360, MaxLength = 80 };
            var cmbTipo = new ComboBox { Location = new Point(20, 95), Width = 360, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTipo.Items.AddRange(TiposTela);
            var txtUnidade = new TextBox { Location = new Point(20, 152), Width = 170, MaxLength = 30 };
            var txtMeta = new TextBox { Location = new Point(210, 152), Width = 170 };
            var chkAtivo = new CheckBox
            {
                Text = "Disponível para os usuários",
                Location = new Point(20, 195),
                AutoSize = true,
                Checked = true
            };

            var btnSalvar = new Button
            {
                Text = "Salvar",
                Location = new Point(20, 240),
                Size = new Size(110, 38),
                BackColor = Color.FromArgb(255, 20, 147),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSalvar.FlatAppearance.BorderSize = 0;

            var btnCancelar = new Button
            {
                Text = "Cancelar",
                Location = new Point(140, 240),
                Size = new Size(110, 38),
                DialogResult = DialogResult.Cancel,
                FlatStyle = FlatStyle.Flat
            };

            f.Controls.AddRange(new Control[]
            {
                new Label { Text = "Nome", Location = new Point(20, 18), AutoSize = true },
                txtNome,
                new Label { Text = "Tipo", Location = new Point(20, 75), AutoSize = true },
                cmbTipo,
                new Label { Text = "Unidade (copos, minutos...)", Location = new Point(20, 132), AutoSize = true },
                txtUnidade,
                new Label { Text = "Meta padrão", Location = new Point(210, 132), AutoSize = true },
                txtMeta,
                chkAtivo,
                btnSalvar,
                btnCancelar
            });
            f.AcceptButton = btnSalvar;
            f.CancelButton = btnCancelar;

            if (inicial != null)
            {
                txtNome.Text = inicial.Nome;
                cmbTipo.SelectedIndex = Math.Max(0, Array.IndexOf(TiposBanco, inicial.Tipo));
                txtUnidade.Text = inicial.Unidade;
                txtMeta.Text = inicial.Meta?.ToString();
                chkAtivo.Checked = inicial.Ativo;
            }
            else
            {
                cmbTipo.SelectedIndex = 0;
            }

            DadosHabito? resultado = null;

            btnSalvar.Click += (s, e) =>
            {
                string nome = txtNome.Text.Trim();
                if (nome == "")
                {
                    MessageBox.Show("Informe o nome do hábito.");
                    return;
                }

                decimal? meta = null;
                if (txtMeta.Text.Trim() != "")
                {
                    if (!decimal.TryParse(txtMeta.Text.Trim(), out var m) || m < 0)
                    {
                        MessageBox.Show("A meta precisa ser um número.");
                        return;
                    }
                    meta = m;
                }

                string unidade = txtUnidade.Text.Trim();
                resultado = new DadosHabito
                {
                    Nome = nome,
                    Tipo = TiposBanco[cmbTipo.SelectedIndex],
                    Unidade = unidade == "" ? null : unidade,
                    Meta = meta,
                    Ativo = chkAtivo.Checked
                };
                f.DialogResult = DialogResult.OK;
            };

            return f.ShowDialog(this) == DialogResult.OK ? resultado : null;
        }

        private void Registrar(BancoContext db, string acao, uint id, string nome)
        {
            uint? admin = Sessao.AdminId == 0 ? null : Sessao.AdminId;
            string detalhes = JsonSerializer.Serialize(new { nome });

            db.Database.ExecuteSqlInterpolated($@"
                INSERT INTO historico_admin (admin_id, acao, entidade, entidade_id, detalhes)
                VALUES ({admin}, {acao}, 'habito_modelo', {id}, {detalhes})");
        }
    }
}