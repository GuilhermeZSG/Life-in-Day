namespace TelasDesigner
{
    partial class UcHabitosPadrao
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
            this.grade_tipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grade_unidade = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grade_meta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grade_situacao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grade = new System.Windows.Forms.DataGridView();
            this.lblNota = new System.Windows.Forms.Label();
            this.pnlFerramentas = new System.Windows.Forms.Panel();
            this.btnEditar = new System.Windows.Forms.Button();
            this.pnlCabecalho = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.btnNovo = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.grade)).BeginInit();
            this.SuspendLayout();
            this.pnlFerramentas.SuspendLayout();
            this.pnlCabecalho.SuspendLayout();
            // 
            // UcHabitosPadrao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Padding = new System.Windows.Forms.Padding(32, 28, 32, 16);
            this.Size = new System.Drawing.Size(1000, 700);
            this.Name = "UcHabitosPadrao";
            this.Controls.Add(this.grade);
            this.Controls.Add(this.lblNota);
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
                this.grade_tipo,
                this.grade_unidade,
                this.grade_meta,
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
            // lblNota
            // 
            this.lblNota.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblNota.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNota.ForeColor = System.Drawing.Color.FromArgb(91, 102, 117);
            this.lblNota.Size = new System.Drawing.Size(0, 32);
            this.lblNota.Text = "Os hábitos inativos continuam existindo, mas deixam de ser oferecidos aos usuários.";
            this.lblNota.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblNota.TabIndex = 1;
            this.lblNota.Name = "lblNota";
            // 
            // pnlFerramentas
            // 
            this.pnlFerramentas.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFerramentas.Size = new System.Drawing.Size(936, 52);
            this.pnlFerramentas.TabIndex = 2;
            this.pnlFerramentas.Name = "pnlFerramentas";
            this.pnlFerramentas.Controls.Add(this.btnEditar);
            // 
            // btnEditar
            // 
            this.btnEditar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditar.Location = new System.Drawing.Point(0, 0);
            this.btnEditar.Size = new System.Drawing.Size(100, 40);
            this.btnEditar.Text = "Editar";
            this.btnEditar.UseVisualStyleBackColor = false;
            this.btnEditar.BackColor = System.Drawing.Color.White;
            this.btnEditar.ForeColor = System.Drawing.Color.FromArgb(27, 36, 48);
            this.btnEditar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(213, 218, 225);
            this.btnEditar.TabIndex = 0;
            this.btnEditar.Name = "btnEditar";
            // 
            // pnlCabecalho
            // 
            this.pnlCabecalho.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCabecalho.Size = new System.Drawing.Size(936, 92);
            this.pnlCabecalho.TabIndex = 3;
            this.pnlCabecalho.Name = "pnlCabecalho";
            this.pnlCabecalho.Controls.Add(this.lblTitulo);
            this.pnlCabecalho.Controls.Add(this.lblSubtitulo);
            this.pnlCabecalho.Controls.Add(this.btnNovo);
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(27, 36, 48);
            this.lblTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblTitulo.Text = "Hábitos padrão";
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Name = "lblTitulo";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Location = new System.Drawing.Point(0, 48);
            this.lblSubtitulo.Text = "Hábitos pré-prontos que o usuário pode ativar. Eles só aparecem para ele quando ele escolhe ativá-los.";
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(91, 102, 117);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Name = "lblSubtitulo";
            // 
            // btnNovo
            // 
            this.btnNovo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNovo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNovo.Location = new System.Drawing.Point(774, 4);
            this.btnNovo.Size = new System.Drawing.Size(162, 40);
            this.btnNovo.Text = "Novo hábito padrão";
            this.btnNovo.UseVisualStyleBackColor = false;
            this.btnNovo.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnNovo.ForeColor = System.Drawing.Color.White;
            this.btnNovo.FlatAppearance.BorderSize = 0;
            this.btnNovo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnNovo.TabIndex = 2;
            this.btnNovo.Name = "btnNovo";
            // 
            // grade_nome
            // 
            this.grade_nome.HeaderText = "Nome";
            this.grade_nome.MinimumWidth = 6;
            this.grade_nome.Name = "grade_nome";
            this.grade_nome.ReadOnly = true;
            // 
            // grade_tipo
            // 
            this.grade_tipo.HeaderText = "Tipo";
            this.grade_tipo.MinimumWidth = 6;
            this.grade_tipo.Name = "grade_tipo";
            this.grade_tipo.ReadOnly = true;
            // 
            // grade_unidade
            // 
            this.grade_unidade.HeaderText = "Unidade";
            this.grade_unidade.MinimumWidth = 6;
            this.grade_unidade.Name = "grade_unidade";
            this.grade_unidade.ReadOnly = true;
            // 
            // grade_meta
            // 
            this.grade_meta.HeaderText = "Meta";
            this.grade_meta.MinimumWidth = 6;
            this.grade_meta.Name = "grade_meta";
            this.grade_meta.ReadOnly = true;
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
        private System.Windows.Forms.DataGridViewTextBoxColumn grade_tipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn grade_unidade;
        private System.Windows.Forms.DataGridViewTextBoxColumn grade_meta;
        private System.Windows.Forms.DataGridViewTextBoxColumn grade_situacao;
        private System.Windows.Forms.DataGridView grade;
        private System.Windows.Forms.Label lblNota;
        private System.Windows.Forms.Panel pnlFerramentas;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Panel pnlCabecalho;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Button btnNovo;
    }
}
