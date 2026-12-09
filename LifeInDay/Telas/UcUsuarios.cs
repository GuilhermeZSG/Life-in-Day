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

namespace TelasDesigner
{
    public partial class UcUsuarios : UserControl
    {
        private class LinhaUsuario
        {
            public uint Id { get; set; }
            public string Nome { get; set; } = "";
            public string Email { get; set; } = "";
            public DateTime Cadastro { get; set; }
            public string Status { get; set; } = "";
            public string Situacao => Status == "ativo" ? "Ativo" : "Suspenso";
        }

        private bool EmDesign =>
            DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

        public UcUsuarios()
        {
            InitializeComponent();

            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Items.AddRange(new object[] { "Todos", "Ativos", "Suspensos" });
            cboStatus.SelectedIndex = 0;

            ConfigurarGrade();

            btnBuscar.Click += (s, e) => Carregar();
            cboStatus.SelectedIndexChanged += (s, e) => Carregar();
            txtBusca.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    Carregar();
                }
            };
            grade.SelectionChanged += (s, e) => AtualizarBotoes();
            btnAlterar.Click += (s, e) => AlternarStatus();
            btnExcluir.Click += (s, e) => Excluir();

            AtualizarBotoes();
            Load += (s, e) => Carregar();
        }

        private void ConfigurarGrade()
        {
            grade.AutoGenerateColumns = false;
            grade.Columns.Clear();
            grade.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nome", HeaderText = "Nome", FillWeight = 28 });
            grade.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Email", HeaderText = "E-mail", FillWeight = 32 });
            grade.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Cadastro",
                HeaderText = "Cadastro",
                FillWeight = 18,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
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

        private LinhaUsuario? Selecionada() =>
            grade.SelectedRows.Count > 0 ? grade.SelectedRows[0].DataBoundItem as LinhaUsuario : null;

        private void AtualizarBotoes()
        {
            var linha = Selecionada();
            btnAlterar.Enabled = linha != null;
            btnExcluir.Enabled = linha != null;
            btnAlterar.Text = linha != null && linha.Status == "suspenso" ? "Reativar" : "Suspender";
        }

        private void Carregar()
        {
            if (EmDesign) return;

            try
            {
                string busca = txtBusca.Text.Trim();
                int filtro = cboStatus.SelectedIndex;   // 0 todos, 1 ativos, 2 suspensos

                using var db = new BancoContext();
                var q = db.ControleUsuarios.Where(u => u.Perfil == "usuario");

                if (busca != "")
                    q = q.Where(u => u.Nome.Contains(busca) || u.Email.Contains(busca));
                if (filtro == 1)
                    q = q.Where(u => u.Status == "ativo");
                else if (filtro == 2)
                    q = q.Where(u => u.Status == "suspenso");

                grade.DataSource = q.OrderBy(u => u.Nome).ToList().Select(u => new LinhaUsuario
                {
                    Id = u.IdUsuario,
                    Nome = u.Nome,
                    Email = u.Email,
                    Cadastro = u.CriadoEm,
                    Status = u.Status
                }).ToList();

                grade.ClearSelection();
                AtualizarBotoes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void AlternarStatus()
        {
            var linha = Selecionada();
            if (linha == null)
            {
                MessageBox.Show("Selecione um usuário na tabela.");
                return;
            }

            try
            {
                using var db = new BancoContext();
                var u = db.ControleUsuarios.Find(linha.Id);
                if (u == null) return;

                bool suspender = u.Status == "ativo";
                u.Status = suspender ? "suspenso" : "ativo";
                db.SaveChanges();

                Registrar(db, suspender ? "suspender_usuario" : "reativar_usuario", u.IdUsuario, u.Email);
                Carregar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void Excluir()
        {
            var linha = Selecionada();
            if (linha == null)
            {
                MessageBox.Show("Selecione um usuário na tabela.");
                return;
            }

            var resposta = MessageBox.Show(
                $"Excluir a conta de {linha.Nome}?\n\n" +
                "Isso apaga todos os dados dessa conta e não pode ser desfeito. " +
                "A ação fica registrada no histórico de ações.",
                "Excluir conta", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (resposta != DialogResult.Yes) return;

            try
            {
                using var db = new BancoContext();
                var u = db.ControleUsuarios.Find(linha.Id);
                if (u == null) return;

                string email = u.Email;
                uint id = u.IdUsuario;

                db.ControleUsuarios.Remove(u);
                db.SaveChanges();

                Registrar(db, "excluir_usuario", id, email);
                Carregar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void Registrar(BancoContext db, string acao, uint idUsuario, string email)
        {
            uint? admin = Sessao.AdminId == 0 ? null : Sessao.AdminId;
            string detalhes = JsonSerializer.Serialize(new { email });

            db.Database.ExecuteSqlInterpolated($@"
                INSERT INTO historico_admin (admin_id, acao, entidade, entidade_id, detalhes)
                VALUES ({admin}, {acao}, 'usuario', {idUsuario}, {detalhes})");
        }
    }
}