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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            grade_nome = new DataGridViewTextBoxColumn();
            grade_tipo = new DataGridViewTextBoxColumn();
            grade_unidade = new DataGridViewTextBoxColumn();
            grade_meta = new DataGridViewTextBoxColumn();
            grade_situacao = new DataGridViewTextBoxColumn();
            grade = new DataGridView();
            lblNota = new Label();
            pnlFerramentas = new Panel();
            btnEditar = new Button();
            pnlCabecalho = new Panel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            btnNovo = new Button();
            ((System.ComponentModel.ISupportInitialize)grade).BeginInit();
            pnlFerramentas.SuspendLayout();
            pnlCabecalho.SuspendLayout();
            SuspendLayout();
            // 
            // grade_nome
            // 
            grade_nome.HeaderText = "Nome";
            grade_nome.MinimumWidth = 6;
            grade_nome.Name = "grade_nome";
            grade_nome.ReadOnly = true;
            // 
            // grade_tipo
            // 
            grade_tipo.HeaderText = "Tipo";
            grade_tipo.MinimumWidth = 6;
            grade_tipo.Name = "grade_tipo";
            grade_tipo.ReadOnly = true;
            // 
            // grade_unidade
            // 
            grade_unidade.HeaderText = "Unidade";
            grade_unidade.MinimumWidth = 6;
            grade_unidade.Name = "grade_unidade";
            grade_unidade.ReadOnly = true;
            // 
            // grade_meta
            // 
            grade_meta.HeaderText = "Meta";
            grade_meta.MinimumWidth = 6;
            grade_meta.Name = "grade_meta";
            grade_meta.ReadOnly = true;
            // 
            // grade_situacao
            // 
            grade_situacao.HeaderText = "Situação";
            grade_situacao.MinimumWidth = 6;
            grade_situacao.Name = "grade_situacao";
            grade_situacao.ReadOnly = true;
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
            dataGridViewCellStyle1.BackColor = Color.FromArgb(246, 247, 249);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(91, 102, 117);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(246, 247, 249);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(91, 102, 117);
            grade.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            grade.ColumnHeadersHeight = 38;
            grade.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grade.Columns.AddRange(new DataGridViewColumn[] { grade_nome, grade_tipo, grade_unidade, grade_meta, grade_situacao });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(27, 36, 48);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(230, 244, 241);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(27, 36, 48);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            grade.DefaultCellStyle = dataGridViewCellStyle2;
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
            grade.Size = new Size(936, 480);
            grade.TabIndex = 0;
            // 
            // lblNota
            // 
            lblNota.Dock = DockStyle.Bottom;
            lblNota.Font = new Font("Segoe UI", 9F);
            lblNota.ForeColor = Color.FromArgb(91, 102, 117);
            lblNota.Location = new Point(32, 652);
            lblNota.Name = "lblNota";
            lblNota.Size = new Size(936, 32);
            lblNota.TabIndex = 1;
            lblNota.Text = "Os hábitos inativos continuam existindo, mas deixam de ser oferecidos aos usuários";
            lblNota.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlFerramentas
            // 
            pnlFerramentas.Controls.Add(btnEditar);
            pnlFerramentas.Dock = DockStyle.Top;
            pnlFerramentas.Location = new Point(32, 120);
            pnlFerramentas.Name = "pnlFerramentas";
            pnlFerramentas.Size = new Size(936, 52);
            pnlFerramentas.TabIndex = 2;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.White;
            btnEditar.Cursor = Cursors.Hand;
            btnEditar.FlatAppearance.BorderColor = Color.FromArgb(213, 218, 225);
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.ForeColor = Color.FromArgb(27, 36, 48);
            btnEditar.Location = new Point(3, 2);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(100, 40);
            btnEditar.TabIndex = 0;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            // 
            // pnlCabecalho
            // 
            pnlCabecalho.Controls.Add(lblTitulo);
            pnlCabecalho.Controls.Add(lblSubtitulo);
            pnlCabecalho.Controls.Add(btnNovo);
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
            lblTitulo.Size = new Size(279, 48);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Hábitos padrão";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.ForeColor = Color.FromArgb(91, 102, 117);
            lblSubtitulo.Location = new Point(0, 48);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(904, 28);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Hábitos pré-prontos que o usuário pode ativar. Eles só aparecem para ele quando ele escolhe ativá-los";
            // 
            // btnNovo
            // 
            btnNovo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNovo.BackColor = Color.FromArgb(15, 118, 110);
            btnNovo.Cursor = Cursors.Hand;
            btnNovo.FlatAppearance.BorderSize = 0;
            btnNovo.FlatStyle = FlatStyle.Flat;
            btnNovo.ForeColor = Color.White;
            btnNovo.Location = new Point(774, 4);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(162, 40);
            btnNovo.TabIndex = 2;
            btnNovo.Text = "Novo hábito padrão";
            btnNovo.UseVisualStyleBackColor = false;
            // 
            // UcHabitosPadrao
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(246, 247, 249);
            Controls.Add(grade);
            Controls.Add(lblNota);
            Controls.Add(pnlFerramentas);
            Controls.Add(pnlCabecalho);
            Font = new Font("Segoe UI", 10F);
            Name = "UcHabitosPadrao";
            Padding = new Padding(32, 28, 32, 16);
            Size = new Size(1000, 700);
            ((System.ComponentModel.ISupportInitialize)grade).EndInit();
            pnlFerramentas.ResumeLayout(false);
            pnlCabecalho.ResumeLayout(false);
            pnlCabecalho.PerformLayout();
            ResumeLayout(false);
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
