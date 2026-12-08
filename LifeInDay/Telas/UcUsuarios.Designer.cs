namespace TelasDesigner
{
    partial class UcUsuarios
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
            this.grade_nome = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grade_email = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grade_cadastro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grade_situacao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grade = new System.Windows.Forms.DataGridView();
            this.lblContagem = new System.Windows.Forms.Label();
            this.pnlFerramentas = new System.Windows.Forms.Panel();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBusca = new System.Windows.Forms.TextBox();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnAlterar = new System.Windows.Forms.Button();
            this.btnExcluir = new System.Windows.Forms.Button();
            this.pnlCabecalho = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.grade)).BeginInit();
            this.SuspendLayout();
            this.pnlFerramentas.SuspendLayout();
            this.pnlCabecalho.SuspendLayout();
            // 
            // UcUsuarios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Padding = new System.Windows.Forms.Padding(32, 28, 32, 16);
            this.Size = new System.Drawing.Size(1000, 700);
            this.Name = "UcUsuarios";
            this.Controls.Add(this.grade);
            this.Controls.Add(this.lblContagem);
            this.Controls.Add(this.pnlFerramentas);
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
                this.grade_nome,
                this.grade_email,
                this.grade_cadastro,
                this.grade_situacao});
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
            // lblContagem
            // 
            this.lblContagem.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblContagem.ForeColor = System.Drawing.Color.FromArgb(91, 102, 117);
            this.lblContagem.Size = new System.Drawing.Size(0, 32);
            this.lblContagem.Text = "";
            this.lblContagem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblContagem.TabIndex = 1;
            this.lblContagem.Name = "lblContagem";
            // 
            // pnlFerramentas
            // 
            this.pnlFerramentas.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFerramentas.Size = new System.Drawing.Size(936, 52);
            this.pnlFerramentas.TabIndex = 2;
            this.pnlFerramentas.Name = "pnlFerramentas";
            this.pnlFerramentas.Controls.Add(this.lblBuscar);
            this.pnlFerramentas.Controls.Add(this.txtBusca);
            this.pnlFerramentas.Controls.Add(this.cboStatus);
            this.pnlFerramentas.Controls.Add(this.btnBuscar);
            this.pnlFerramentas.Controls.Add(this.btnAlterar);
            this.pnlFerramentas.Controls.Add(this.btnExcluir);
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(0, 8);
            this.lblBuscar.Text = "Buscar";
            this.lblBuscar.ForeColor = System.Drawing.Color.FromArgb(91, 102, 117);
            this.lblBuscar.TabIndex = 0;
            this.lblBuscar.Name = "lblBuscar";
            // 
            // txtBusca
            // 
            this.txtBusca.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBusca.Location = new System.Drawing.Point(66, 4);
            this.txtBusca.Size = new System.Drawing.Size(260, 29);
            this.txtBusca.TabIndex = 1;
            this.txtBusca.Name = "txtBusca";
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Location = new System.Drawing.Point(336, 4);
            this.cboStatus.Size = new System.Drawing.Size(130, 29);
            this.cboStatus.Items.AddRange(new object[] {
                        "Todos",
                        "Ativos",
                        "Suspensos"});
            this.cboStatus.SelectedIndex = 0;
            this.cboStatus.TabIndex = 2;
            this.cboStatus.Name = "cboStatus";
            // 
            // btnBuscar
            // 
            this.btnBuscar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.Location = new System.Drawing.Point(476, 0);
            this.btnBuscar.Size = new System.Drawing.Size(90, 40);
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.BackColor = System.Drawing.Color.White;
            this.btnBuscar.ForeColor = System.Drawing.Color.FromArgb(27, 36, 48);
            this.btnBuscar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(213, 218, 225);
            this.btnBuscar.TabIndex = 3;
            this.btnBuscar.Name = "btnBuscar";
            // 
            // btnAlterar
            // 
            this.btnAlterar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAlterar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlterar.Location = new System.Drawing.Point(592, 0);
            this.btnAlterar.Size = new System.Drawing.Size(110, 40);
            this.btnAlterar.Text = "Suspender";
            this.btnAlterar.UseVisualStyleBackColor = false;
            this.btnAlterar.BackColor = System.Drawing.Color.White;
            this.btnAlterar.ForeColor = System.Drawing.Color.FromArgb(27, 36, 48);
            this.btnAlterar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(213, 218, 225);
            this.btnAlterar.TabIndex = 4;
            this.btnAlterar.Name = "btnAlterar";
            // 
            // btnExcluir
            // 
            this.btnExcluir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExcluir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExcluir.Location = new System.Drawing.Point(710, 0);
            this.btnExcluir.Size = new System.Drawing.Size(100, 40);
            this.btnExcluir.Text = "Excluir";
            this.btnExcluir.UseVisualStyleBackColor = false;
            this.btnExcluir.BackColor = System.Drawing.Color.White;
            this.btnExcluir.ForeColor = System.Drawing.Color.FromArgb(180, 35, 24);
            this.btnExcluir.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(228, 180, 174);
            this.btnExcluir.TabIndex = 5;
            this.btnExcluir.Name = "btnExcluir";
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
            this.lblTitulo.Text = "Usuários";
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Name = "lblTitulo";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Location = new System.Drawing.Point(0, 48);
            this.lblSubtitulo.Text = "Contas cadastradas no app. O painel mostra só os dados da conta, nunca o conteúdo dos registros.";
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(91, 102, 117);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Name = "lblSubtitulo";
            // 
            // grade_nome
            // 
            this.grade_nome.HeaderText = "Nome";
            this.grade_nome.MinimumWidth = 6;
            this.grade_nome.Name = "grade_nome";
            this.grade_nome.ReadOnly = true;
            // 
            // grade_email
            // 
            this.grade_email.HeaderText = "E-mail";
            this.grade_email.MinimumWidth = 6;
            this.grade_email.Name = "grade_email";
            this.grade_email.ReadOnly = true;
            // 
            // grade_cadastro
            // 
            this.grade_cadastro.HeaderText = "Cadastro";
            this.grade_cadastro.MinimumWidth = 6;
            this.grade_cadastro.Name = "grade_cadastro";
            this.grade_cadastro.ReadOnly = true;
            // 
            // grade_situacao
            // 
            this.grade_situacao.HeaderText = "Situação";
            this.grade_situacao.MinimumWidth = 6;
            this.grade_situacao.Name = "grade_situacao";
            this.grade_situacao.ReadOnly = true;
            ((System.ComponentModel.ISupportInitialize)(this.grade)).EndInit();
            this.pnlCabecalho.ResumeLayout(false);
            this.pnlCabecalho.PerformLayout();
            this.pnlFerramentas.ResumeLayout(false);
            this.pnlFerramentas.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridViewTextBoxColumn grade_nome;
        private System.Windows.Forms.DataGridViewTextBoxColumn grade_email;
        private System.Windows.Forms.DataGridViewTextBoxColumn grade_cadastro;
        private System.Windows.Forms.DataGridViewTextBoxColumn grade_situacao;
        private System.Windows.Forms.DataGridView grade;
        private System.Windows.Forms.Label lblContagem;
        private System.Windows.Forms.Panel pnlFerramentas;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBusca;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnAlterar;
        private System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.Panel pnlCabecalho;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
    }
}
