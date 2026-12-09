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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            grade_nome = new DataGridViewTextBoxColumn();
            grade_email = new DataGridViewTextBoxColumn();
            grade_cadastro = new DataGridViewTextBoxColumn();
            grade_situacao = new DataGridViewTextBoxColumn();
            grade = new DataGridView();
            lblContagem = new Label();
            pnlFerramentas = new Panel();
            lblBuscar = new Label();
            txtBusca = new TextBox();
            cboStatus = new ComboBox();
            btnBuscar = new Button();
            btnAlterar = new Button();
            btnExcluir = new Button();
            pnlCabecalho = new Panel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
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
            // grade_email
            // 
            grade_email.HeaderText = "E-mail";
            grade_email.MinimumWidth = 6;
            grade_email.Name = "grade_email";
            grade_email.ReadOnly = true;
            // 
            // grade_cadastro
            // 
            grade_cadastro.HeaderText = "Cadastro";
            grade_cadastro.MinimumWidth = 6;
            grade_cadastro.Name = "grade_cadastro";
            grade_cadastro.ReadOnly = true;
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
            grade.Columns.AddRange(new DataGridViewColumn[] { grade_nome, grade_email, grade_cadastro, grade_situacao });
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
            // lblContagem
            // 
            lblContagem.Dock = DockStyle.Bottom;
            lblContagem.ForeColor = Color.FromArgb(91, 102, 117);
            lblContagem.Location = new Point(32, 652);
            lblContagem.Name = "lblContagem";
            lblContagem.Size = new Size(936, 32);
            lblContagem.TabIndex = 1;
            lblContagem.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlFerramentas
            // 
            pnlFerramentas.Controls.Add(lblBuscar);
            pnlFerramentas.Controls.Add(txtBusca);
            pnlFerramentas.Controls.Add(cboStatus);
            pnlFerramentas.Controls.Add(btnBuscar);
            pnlFerramentas.Controls.Add(btnAlterar);
            pnlFerramentas.Controls.Add(btnExcluir);
            pnlFerramentas.Dock = DockStyle.Top;
            pnlFerramentas.Location = new Point(32, 120);
            pnlFerramentas.Name = "pnlFerramentas";
            pnlFerramentas.Size = new Size(936, 52);
            pnlFerramentas.TabIndex = 2;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.ForeColor = Color.FromArgb(91, 102, 117);
            lblBuscar.Location = new Point(6, 11);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(68, 28);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Buscar";
            // 
            // txtBusca
            // 
            txtBusca.BorderStyle = BorderStyle.FixedSingle;
            txtBusca.Location = new Point(80, 7);
            txtBusca.Name = "txtBusca";
            txtBusca.Size = new Size(252, 34);
            txtBusca.TabIndex = 1;
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.FormattingEnabled = true;
            cboStatus.Items.AddRange(new object[] { "Todos", "Ativos", "Suspensos" });
            cboStatus.Location = new Point(342, 7);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(130, 36);
            cboStatus.TabIndex = 2;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.White;
            btnBuscar.Cursor = Cursors.Hand;
            btnBuscar.FlatAppearance.BorderColor = Color.FromArgb(213, 218, 225);
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.ForeColor = Color.FromArgb(27, 36, 48);
            btnBuscar.Location = new Point(482, 3);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(90, 40);
            btnBuscar.TabIndex = 3;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            // 
            // btnAlterar
            // 
            btnAlterar.BackColor = Color.White;
            btnAlterar.Cursor = Cursors.Hand;
            btnAlterar.FlatAppearance.BorderColor = Color.FromArgb(213, 218, 225);
            btnAlterar.FlatStyle = FlatStyle.Flat;
            btnAlterar.ForeColor = Color.FromArgb(27, 36, 48);
            btnAlterar.Location = new Point(586, 3);
            btnAlterar.Name = "btnAlterar";
            btnAlterar.Size = new Size(122, 40);
            btnAlterar.TabIndex = 4;
            btnAlterar.Text = "Suspender";
            btnAlterar.UseVisualStyleBackColor = false;
            // 
            // btnExcluir
            // 
            btnExcluir.BackColor = Color.White;
            btnExcluir.Cursor = Cursors.Hand;
            btnExcluir.FlatAppearance.BorderColor = Color.FromArgb(228, 180, 174);
            btnExcluir.FlatStyle = FlatStyle.Flat;
            btnExcluir.ForeColor = Color.FromArgb(180, 35, 24);
            btnExcluir.Location = new Point(716, 3);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(100, 40);
            btnExcluir.TabIndex = 5;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = false;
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
            lblTitulo.Size = new Size(165, 48);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Usuários";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.ForeColor = Color.FromArgb(91, 102, 117);
            lblSubtitulo.Location = new Point(0, 48);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(870, 28);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Contas cadastradas no app. O painel mostra só os dados da conta, nunca o conteúdo dos registros";
            // 
            // UcUsuarios
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(246, 247, 249);
            Controls.Add(grade);
            Controls.Add(lblContagem);
            Controls.Add(pnlFerramentas);
            Controls.Add(pnlCabecalho);
            Font = new Font("Segoe UI", 10F);
            Name = "UcUsuarios";
            Padding = new Padding(32, 28, 32, 16);
            Size = new Size(1000, 700);
            ((System.ComponentModel.ISupportInitialize)grade).EndInit();
            pnlFerramentas.ResumeLayout(false);
            pnlFerramentas.PerformLayout();
            pnlCabecalho.ResumeLayout(false);
            pnlCabecalho.PerformLayout();
            ResumeLayout(false);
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
