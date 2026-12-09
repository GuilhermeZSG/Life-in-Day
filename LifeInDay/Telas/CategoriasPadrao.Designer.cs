namespace TelasDesigner
{
    partial class CategoriasPadrao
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
            grade_nome = new DataGridViewTextBoxColumn();
            grade_tipo = new DataGridViewTextBoxColumn();
            grade = new DataGridView();
            lblNota = new Label();
            pnlFerramentas = new Panel();
            btnEditar = new Button();
            btnRemover = new Button();
            pnlCabecalho = new Panel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            btnNovaCategoria = new Button();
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
            grade.Columns.AddRange(new DataGridViewColumn[] { grade_nome, grade_tipo });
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
            lblNota.Text = "Categorias criadas pelos próprios usuários ficam só na conta deles e não aparecem aqui.";
            lblNota.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlFerramentas
            // 
            pnlFerramentas.Controls.Add(btnEditar);
            pnlFerramentas.Controls.Add(btnRemover);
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
            btnEditar.Location = new Point(0, 0);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(100, 40);
            btnEditar.TabIndex = 0;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            // 
            // btnRemover
            // 
            btnRemover.BackColor = Color.White;
            btnRemover.Cursor = Cursors.Hand;
            btnRemover.FlatAppearance.BorderColor = Color.FromArgb(228, 180, 174);
            btnRemover.FlatStyle = FlatStyle.Flat;
            btnRemover.ForeColor = Color.FromArgb(180, 35, 24);
            btnRemover.Location = new Point(108, 0);
            btnRemover.Name = "btnRemover";
            btnRemover.Size = new Size(110, 40);
            btnRemover.TabIndex = 1;
            btnRemover.Text = "Remover";
            btnRemover.UseVisualStyleBackColor = false;
            // 
            // pnlCabecalho
            // 
            pnlCabecalho.Controls.Add(lblTitulo);
            pnlCabecalho.Controls.Add(lblSubtitulo);
            pnlCabecalho.Controls.Add(btnNovaCategoria);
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
            lblTitulo.Size = new Size(223, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Categorias padrão";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.ForeColor = Color.FromArgb(91, 102, 117);
            lblSubtitulo.Location = new Point(0, 48);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(337, 19);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Categorias de finanças oferecidas a todos os usuários.";
            // 
            // btnNovaCategoria
            // 
            btnNovaCategoria.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNovaCategoria.BackColor = Color.FromArgb(15, 118, 110);
            btnNovaCategoria.Cursor = Cursors.Hand;
            btnNovaCategoria.FlatAppearance.BorderSize = 0;
            btnNovaCategoria.FlatStyle = FlatStyle.Flat;
            btnNovaCategoria.ForeColor = Color.White;
            btnNovaCategoria.Location = new Point(800, 4);
            btnNovaCategoria.Name = "btnNovaCategoria";
            btnNovaCategoria.Size = new Size(136, 40);
            btnNovaCategoria.TabIndex = 2;
            btnNovaCategoria.Text = "Nova categoria";
            btnNovaCategoria.UseVisualStyleBackColor = false;
            btnNovaCategoria.Click += btnNovaCategoria_Click;
            // 
            // UcCategoriasPadrao
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(246, 247, 249);
            Controls.Add(grade);
            Controls.Add(lblNota);
            Controls.Add(pnlFerramentas);
            Controls.Add(pnlCabecalho);
            Font = new Font("Segoe UI", 10F);
            Name = "UcCategoriasPadrao";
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
        private System.Windows.Forms.DataGridView grade;
        private System.Windows.Forms.Label lblNota;
        private System.Windows.Forms.Panel pnlFerramentas;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnRemover;
        private System.Windows.Forms.Panel pnlCabecalho;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Button btnNovaCategoria;
    }
}
