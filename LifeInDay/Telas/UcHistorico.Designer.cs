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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            grade_quando = new DataGridViewTextBoxColumn();
            grade_administrador = new DataGridViewTextBoxColumn();
            grade_acao = new DataGridViewTextBoxColumn();
            grade_alvo = new DataGridViewTextBoxColumn();
            grade = new DataGridView();
            pnlRodape = new Panel();
            lblContagem = new Label();
            lblNota = new Label();
            pnlFiltros = new Panel();
            lblAdmin = new Label();
            cboAdmin = new ComboBox();
            lblAcao = new Label();
            cboAcao = new ComboBox();
            lblPeriodo = new Label();
            cboPeriodo = new ComboBox();
            pnlCabecalho = new Panel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            ((System.ComponentModel.ISupportInitialize)grade).BeginInit();
            pnlRodape.SuspendLayout();
            pnlFiltros.SuspendLayout();
            pnlCabecalho.SuspendLayout();
            SuspendLayout();
            // 
            // grade_quando
            // 
            grade_quando.HeaderText = "Data e hora";
            grade_quando.MinimumWidth = 6;
            grade_quando.Name = "grade_quando";
            grade_quando.ReadOnly = true;
            // 
            // grade_administrador
            // 
            grade_administrador.HeaderText = "Administrador";
            grade_administrador.MinimumWidth = 6;
            grade_administrador.Name = "grade_administrador";
            grade_administrador.ReadOnly = true;
            // 
            // grade_acao
            // 
            grade_acao.HeaderText = "Ação";
            grade_acao.MinimumWidth = 6;
            grade_acao.Name = "grade_acao";
            grade_acao.ReadOnly = true;
            // 
            // grade_alvo
            // 
            grade_alvo.HeaderText = "Alvo";
            grade_alvo.MinimumWidth = 6;
            grade_alvo.Name = "grade_alvo";
            grade_alvo.ReadOnly = true;
            // 
            // grade
            // 
            grade.AllowUserToAddRows = false;
            grade.AllowUserToDeleteRows = false;
            grade.AllowUserToResizeRows = false;
            grade.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grade.BackgroundColor = Color.White;
            grade.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grade.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(246, 247, 249);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(91, 102, 117);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(246, 247, 249);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(91, 102, 117);
            grade.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            grade.ColumnHeadersHeight = 38;
            grade.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grade.Columns.AddRange(new DataGridViewColumn[] { grade_quando, grade_administrador, grade_acao, grade_alvo });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(27, 36, 48);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(230, 244, 241);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(27, 36, 48);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            grade.DefaultCellStyle = dataGridViewCellStyle4;
            grade.Dock = DockStyle.Fill;
            grade.EnableHeadersVisualStyles = false;
            grade.GridColor = Color.FromArgb(226, 230, 236);
            grade.Location = new Point(32, 172);
            grade.MultiSelect = false;
            grade.Name = "grade";
            grade.ReadOnly = true;
            grade.RowHeadersVisible = false;
            grade.RowHeadersWidth = 51;
            grade.RowTemplate.Height = 38;
            grade.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grade.Size = new Size(936, 452);
            grade.TabIndex = 0;
            // 
            // pnlRodape
            // 
            pnlRodape.Controls.Add(lblContagem);
            pnlRodape.Controls.Add(lblNota);
            pnlRodape.Dock = DockStyle.Bottom;
            pnlRodape.Location = new Point(32, 624);
            pnlRodape.Name = "pnlRodape";
            pnlRodape.Size = new Size(936, 60);
            pnlRodape.TabIndex = 1;
            // 
            // lblContagem
            // 
            lblContagem.AutoSize = true;
            lblContagem.ForeColor = Color.FromArgb(91, 102, 117);
            lblContagem.Location = new Point(0, 10);
            lblContagem.Name = "lblContagem";
            lblContagem.Size = new Size(0, 19);
            lblContagem.TabIndex = 0;
            // 
            // lblNota
            // 
            lblNota.AutoSize = true;
            lblNota.Font = new Font("Segoe UI", 9F);
            lblNota.ForeColor = Color.FromArgb(91, 102, 117);
            lblNota.Location = new Point(6, 34);
            lblNota.Name = "lblNota";
            lblNota.Size = new Size(413, 15);
            lblNota.TabIndex = 1;
            lblNota.Text = "O histórico é somente leitura: não pode ser editado nem apagado pelo painel";
            // 
            // pnlFiltros
            // 
            pnlFiltros.Controls.Add(lblAdmin);
            pnlFiltros.Controls.Add(cboAdmin);
            pnlFiltros.Controls.Add(lblAcao);
            pnlFiltros.Controls.Add(cboAcao);
            pnlFiltros.Controls.Add(lblPeriodo);
            pnlFiltros.Controls.Add(cboPeriodo);
            pnlFiltros.Dock = DockStyle.Top;
            pnlFiltros.Location = new Point(32, 120);
            pnlFiltros.Name = "pnlFiltros";
            pnlFiltros.Size = new Size(936, 52);
            pnlFiltros.TabIndex = 2;
            // 
            // lblAdmin
            // 
            lblAdmin.AutoSize = true;
            lblAdmin.ForeColor = Color.FromArgb(91, 102, 117);
            lblAdmin.Location = new Point(11, 8);
            lblAdmin.Name = "lblAdmin";
            lblAdmin.Size = new Size(96, 19);
            lblAdmin.TabIndex = 0;
            lblAdmin.Text = "Administrador";
            // 
            // cboAdmin
            // 
            cboAdmin.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAdmin.FormattingEnabled = true;
            cboAdmin.Items.AddRange(new object[] { "Todos" });
            cboAdmin.Location = new Point(117, 4);
            cboAdmin.Name = "cboAdmin";
            cboAdmin.Size = new Size(170, 25);
            cboAdmin.TabIndex = 1;
            // 
            // lblAcao
            // 
            lblAcao.AutoSize = true;
            lblAcao.ForeColor = Color.FromArgb(91, 102, 117);
            lblAcao.Location = new Point(306, 7);
            lblAcao.Name = "lblAcao";
            lblAcao.Size = new Size(39, 19);
            lblAcao.TabIndex = 2;
            lblAcao.Text = "Ação";
            // 
            // cboAcao
            // 
            cboAcao.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAcao.FormattingEnabled = true;
            cboAcao.Items.AddRange(new object[] { "Todas" });
            cboAcao.Location = new Point(352, 4);
            cboAcao.Name = "cboAcao";
            cboAcao.Size = new Size(230, 25);
            cboAcao.TabIndex = 3;
            // 
            // lblPeriodo
            // 
            lblPeriodo.AutoSize = true;
            lblPeriodo.ForeColor = Color.FromArgb(91, 102, 117);
            lblPeriodo.Location = new Point(602, 8);
            lblPeriodo.Name = "lblPeriodo";
            lblPeriodo.Size = new Size(55, 19);
            lblPeriodo.TabIndex = 4;
            lblPeriodo.Text = "Período";
            // 
            // cboPeriodo
            // 
            cboPeriodo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPeriodo.FormattingEnabled = true;
            cboPeriodo.Items.AddRange(new object[] { "Últimos 7 dias", "Últimos 30 dias", "Últimos 90 dias" });
            cboPeriodo.Location = new Point(668, 4);
            cboPeriodo.Name = "cboPeriodo";
            cboPeriodo.Size = new Size(170, 25);
            cboPeriodo.TabIndex = 5;
            // 
            // pnlCabecalho
            // 
            pnlCabecalho.Controls.Add(lblTitulo);
            pnlCabecalho.Controls.Add(lblSubtitulo);
            pnlCabecalho.Dock = DockStyle.Top;
            pnlCabecalho.Location = new Point(32, 28);
            pnlCabecalho.Name = "pnlCabecalho";
            pnlCabecalho.Size = new Size(936, 92);
            pnlCabecalho.TabIndex = 3;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(27, 36, 48);
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(224, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Histórico de ações";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.ForeColor = Color.FromArgb(91, 102, 117);
            lblSubtitulo.Location = new Point(4, 48);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(307, 19);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Tudo o que os administradores fizeram no painel";
            // 
            // UcHistorico
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(246, 247, 249);
            Controls.Add(grade);
            Controls.Add(pnlRodape);
            Controls.Add(pnlFiltros);
            Controls.Add(pnlCabecalho);
            Font = new Font("Segoe UI", 10F);
            Name = "UcHistorico";
            Padding = new Padding(32, 28, 32, 16);
            Size = new Size(1000, 700);
            ((System.ComponentModel.ISupportInitialize)grade).EndInit();
            pnlRodape.ResumeLayout(false);
            pnlRodape.PerformLayout();
            pnlFiltros.ResumeLayout(false);
            pnlFiltros.PerformLayout();
            pnlCabecalho.ResumeLayout(false);
            pnlCabecalho.PerformLayout();
            ResumeLayout(false);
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
