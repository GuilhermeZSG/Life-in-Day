namespace TelasDesigner
{
    partial class UcHistorico
    {
        /// <summary>Variável de designer necessária.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Limpar os recursos que estão sendo usados.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle estiloColumngrade = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloDefaulgrade = new System.Windows.Forms.DataGridViewCellStyle();
            this.grade_quando = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grade_administrador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grade_acao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grade_alvo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grade = new System.Windows.Forms.DataGridView();
            this.pnlRodape = new System.Windows.Forms.Panel();
            this.lblContagem = new System.Windows.Forms.Label();
            this.lblNota = new System.Windows.Forms.Label();
            this.pnlFiltros = new System.Windows.Forms.Panel();
            this.lblAdmin = new System.Windows.Forms.Label();
            this.cboAdmin = new System.Windows.Forms.ComboBox();
            this.lblAcao = new System.Windows.Forms.Label();
            this.cboAcao = new System.Windows.Forms.ComboBox();
            this.lblPeriodo = new System.Windows.Forms.Label();
            this.cboPeriodo = new System.Windows.Forms.ComboBox();
            this.pnlCabecalho = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.grade)).BeginInit();
            this.SuspendLayout();
            this.pnlRodape.SuspendLayout();
            this.pnlFiltros.SuspendLayout();
            this.pnlCabecalho.SuspendLayout();
            // 
            // UcHistorico
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Padding = new System.Windows.Forms.Padding(32, 28, 32, 16);
            this.Size = new System.Drawing.Size(1000, 700);
            this.Name = "UcHistorico";
            this.Controls.Add(this.grade);
            this.Controls.Add(this.pnlRodape);
            this.Controls.Add(this.pnlFiltros);
            this.Controls.Add(this.pnlCabecalho);
            // 
            // grade
            // 
            estiloColumngrade.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            estiloColumngrade.ForeColor = System.Drawing.Color.FromArgb(91, 102, 117);
            estiloColumngrade.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            estiloColumngrade.SelectionBackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            estiloColumngrade.SelectionForeColor = System.Drawing.Color.FromArgb(91, 102, 117);
            this.grade.ColumnHeadersDefaultCellStyle = estiloColumngrade;
            estiloDefaulgrade.ForeColor = System.Drawing.Color.FromArgb(27, 36, 48);
            estiloDefaulgrade.SelectionBackColor = System.Drawing.Color.FromArgb(230, 244, 241);
            estiloDefaulgrade.SelectionForeColor = System.Drawing.Color.FromArgb(27, 36, 48);
            this.grade.DefaultCellStyle = estiloDefaulgrade;
            this.grade.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.grade_quando,
                this.grade_administrador,
                this.grade_acao,
                this.grade_alvo});
            this.grade.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grade.ReadOnly = true;
            this.grade.AllowUserToAddRows = false;
            this.grade.AllowUserToDeleteRows = false;
            this.grade.RowHeadersWidth = 51;
            this.grade.RowTemplate.Height = 38;
            this.grade.AllowUserToResizeRows = false;
            this.grade.RowHeadersVisible = false;
            this.grade.MultiSelect = false;
            this.grade.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grade.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grade.BackgroundColor = System.Drawing.Color.White;
            this.grade.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grade.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.grade.GridColor = System.Drawing.Color.FromArgb(226, 230, 236);
            this.grade.EnableHeadersVisualStyles = false;
            this.grade.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.grade.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grade.ColumnHeadersHeight = 38;
            this.grade.TabIndex = 0;
            this.grade.Name = "grade";
            // 
            // pnlRodape
            // 
            this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlRodape.Size = new System.Drawing.Size(936, 60);
            this.pnlRodape.TabIndex = 1;
            this.pnlRodape.Name = "pnlRodape";
            this.pnlRodape.Controls.Add(this.lblContagem);
            this.pnlRodape.Controls.Add(this.lblNota);
            // 
            // lblContagem
            // 
            this.lblContagem.AutoSize = true;
            this.lblContagem.ForeColor = System.Drawing.Color.FromArgb(91, 102, 117);
            this.lblContagem.Location = new System.Drawing.Point(0, 10);
            this.lblContagem.Text = "";
            this.lblContagem.TabIndex = 0;
            this.lblContagem.Name = "lblContagem";
            // 
            // lblNota
            // 
            this.lblNota.AutoSize = true;
            this.lblNota.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNota.ForeColor = System.Drawing.Color.FromArgb(91, 102, 117);
            this.lblNota.Location = new System.Drawing.Point(0, 34);
            this.lblNota.Text = "O histórico é somente leitura: não pode ser editado nem apagado pelo painel.";
            this.lblNota.TabIndex = 1;
            this.lblNota.Name = "lblNota";
            // 
            // pnlFiltros
            // 
            this.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltros.Size = new System.Drawing.Size(936, 52);
            this.pnlFiltros.TabIndex = 2;
            this.pnlFiltros.Name = "pnlFiltros";
            this.pnlFiltros.Controls.Add(this.lblAdmin);
            this.pnlFiltros.Controls.Add(this.cboAdmin);
            this.pnlFiltros.Controls.Add(this.lblAcao);
            this.pnlFiltros.Controls.Add(this.cboAcao);
            this.pnlFiltros.Controls.Add(this.lblPeriodo);
            this.pnlFiltros.Controls.Add(this.cboPeriodo);
            // 
            // lblAdmin
            // 
            this.lblAdmin.AutoSize = true;
            this.lblAdmin.Location = new System.Drawing.Point(0, 8);
            this.lblAdmin.Text = "Administrador";
            this.lblAdmin.ForeColor = System.Drawing.Color.FromArgb(91, 102, 117);
            this.lblAdmin.TabIndex = 0;
            this.lblAdmin.Name = "lblAdmin";
            // 
            // cboAdmin
            // 
            this.cboAdmin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAdmin.FormattingEnabled = true;
            this.cboAdmin.Location = new System.Drawing.Point(116, 4);
            this.cboAdmin.Size = new System.Drawing.Size(170, 29);
            this.cboAdmin.Items.AddRange(new object[] {
                        "Todos"});
            this.cboAdmin.SelectedIndex = 0;
            this.cboAdmin.TabIndex = 1;
            this.cboAdmin.Name = "cboAdmin";
            // 
            // lblAcao
            // 
            this.lblAcao.AutoSize = true;
            this.lblAcao.Location = new System.Drawing.Point(304, 8);
            this.lblAcao.Text = "Ação";
            this.lblAcao.ForeColor = System.Drawing.Color.FromArgb(91, 102, 117);
            this.lblAcao.TabIndex = 2;
            this.lblAcao.Name = "lblAcao";
            // 
            // cboAcao
            // 
            this.cboAcao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAcao.FormattingEnabled = true;
            this.cboAcao.Location = new System.Drawing.Point(350, 4);
            this.cboAcao.Size = new System.Drawing.Size(230, 29);
            this.cboAcao.Items.AddRange(new object[] {
                        "Todas"});
            this.cboAcao.SelectedIndex = 0;
            this.cboAcao.TabIndex = 3;
            this.cboAcao.Name = "cboAcao";
            // 
            // lblPeriodo
            // 
            this.lblPeriodo.AutoSize = true;
            this.lblPeriodo.Location = new System.Drawing.Point(600, 8);
            this.lblPeriodo.Text = "Período";
            this.lblPeriodo.ForeColor = System.Drawing.Color.FromArgb(91, 102, 117);
            this.lblPeriodo.TabIndex = 4;
            this.lblPeriodo.Name = "lblPeriodo";
            // 
            // cboPeriodo
            // 
            this.cboPeriodo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPeriodo.FormattingEnabled = true;
            this.cboPeriodo.Location = new System.Drawing.Point(666, 4);
            this.cboPeriodo.Size = new System.Drawing.Size(170, 29);
            this.cboPeriodo.Items.AddRange(new object[] {
                        "Últimos 7 dias",
                        "Últimos 30 dias",
                        "Últimos 90 dias"});
            this.cboPeriodo.SelectedIndex = 1;
            this.cboPeriodo.TabIndex = 5;
            this.cboPeriodo.Name = "cboPeriodo";
            // 
            // pnlCabecalho
            // 
            this.pnlCabecalho.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCabecalho.Size = new System.Drawing.Size(936, 92);
            this.pnlCabecalho.TabIndex = 3;
            this.pnlCabecalho.Name = "pnlCabecalho";
            this.pnlCabecalho.Controls.Add(this.lblTitulo);
            this.pnlCabecalho.Controls.Add(this.lblSubtitulo);
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(27, 36, 48);
            this.lblTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblTitulo.Text = "Histórico de ações";
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Name = "lblTitulo";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Location = new System.Drawing.Point(0, 48);
            this.lblSubtitulo.Text = "Tudo o que os administradores fizeram no painel.";
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(91, 102, 117);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Name = "lblSubtitulo";
            // 
            // grade_quando
            // 
            this.grade_quando.HeaderText = "Data e hora";
            this.grade_quando.MinimumWidth = 6;
            this.grade_quando.Name = "grade_quando";
            this.grade_quando.ReadOnly = true;
            // 
            // grade_administrador
            // 
            this.grade_administrador.HeaderText = "Administrador";
            this.grade_administrador.MinimumWidth = 6;
            this.grade_administrador.Name = "grade_administrador";
            this.grade_administrador.ReadOnly = true;
            // 
            // grade_acao
            // 
            this.grade_acao.HeaderText = "Ação";
            this.grade_acao.MinimumWidth = 6;
            this.grade_acao.Name = "grade_acao";
            this.grade_acao.ReadOnly = true;
            // 
            // grade_alvo
            // 
            this.grade_alvo.HeaderText = "Alvo";
            this.grade_alvo.MinimumWidth = 6;
            this.grade_alvo.Name = "grade_alvo";
            this.grade_alvo.ReadOnly = true;
            ((System.ComponentModel.ISupportInitialize)(this.grade)).EndInit();
            this.pnlCabecalho.ResumeLayout(false);
            this.pnlCabecalho.PerformLayout();
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            this.pnlRodape.ResumeLayout(false);
            this.pnlRodape.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridViewTextBoxColumn grade_quando;
        private System.Windows.Forms.DataGridViewTextBoxColumn grade_administrador;
        private System.Windows.Forms.DataGridViewTextBoxColumn grade_acao;
        private System.Windows.Forms.DataGridViewTextBoxColumn grade_alvo;
        private System.Windows.Forms.DataGridView grade;
        private System.Windows.Forms.Panel pnlRodape;
        private System.Windows.Forms.Label lblContagem;
        private System.Windows.Forms.Label lblNota;
        private System.Windows.Forms.Panel pnlFiltros;
        private System.Windows.Forms.Label lblAdmin;
        private System.Windows.Forms.ComboBox cboAdmin;
        private System.Windows.Forms.Label lblAcao;
        private System.Windows.Forms.ComboBox cboAcao;
        private System.Windows.Forms.Label lblPeriodo;
        private System.Windows.Forms.ComboBox cboPeriodo;
        private System.Windows.Forms.Panel pnlCabecalho;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
    }
}
