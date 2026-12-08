namespace TelasDesigner
{
    partial class FormHabito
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
            this.lblNome = new System.Windows.Forms.Label();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.lblTipo = new System.Windows.Forms.Label();
            this.cboTipo = new System.Windows.Forms.ComboBox();
            this.lblUnidade = new System.Windows.Forms.Label();
            this.txtUnidade = new System.Windows.Forms.TextBox();
            this.lblMeta = new System.Windows.Forms.Label();
            this.numMeta = new System.Windows.Forms.NumericUpDown();
            this.chkAtivo = new System.Windows.Forms.CheckBox();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnSalvar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numMeta)).BeginInit();
            this.SuspendLayout();
            // 
            // FormHabito
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(460, 380);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hábito padrão";
            this.AcceptButton = this.btnSalvar;
            this.CancelButton = this.btnCancelar;
            this.Name = "FormHabito";
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.lblTipo);
            this.Controls.Add(this.cboTipo);
            this.Controls.Add(this.lblUnidade);
            this.Controls.Add(this.txtUnidade);
            this.Controls.Add(this.lblMeta);
            this.Controls.Add(this.numMeta);
            this.Controls.Add(this.chkAtivo);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnSalvar);
            // 
            // lblNome
            // 
            this.lblNome.AutoSize = true;
            this.lblNome.Location = new System.Drawing.Point(24, 32);
            this.lblNome.Text = "Nome";
            this.lblNome.ForeColor = System.Drawing.Color.FromArgb(91, 102, 117);
            this.lblNome.TabIndex = 0;
            this.lblNome.Name = "lblNome";
            // 
            // txtNome
            // 
            this.txtNome.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNome.Location = new System.Drawing.Point(170, 28);
            this.txtNome.Size = new System.Drawing.Size(266, 29);
            this.txtNome.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtNome.TabIndex = 1;
            this.txtNome.Name = "txtNome";
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.Location = new System.Drawing.Point(24, 80);
            this.lblTipo.Text = "Tipo";
            this.lblTipo.ForeColor = System.Drawing.Color.FromArgb(91, 102, 117);
            this.lblTipo.TabIndex = 2;
            this.lblTipo.Name = "lblTipo";
            // 
            // cboTipo
            // 
            this.cboTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTipo.FormattingEnabled = true;
            this.cboTipo.Location = new System.Drawing.Point(170, 76);
            this.cboTipo.Size = new System.Drawing.Size(266, 29);
            this.cboTipo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.cboTipo.Items.AddRange(new object[] {
                        "Sim ou não",
                        "Quantidade",
                        "Tempo"});
            this.cboTipo.SelectedIndex = 1;
            this.cboTipo.TabIndex = 3;
            this.cboTipo.Name = "cboTipo";
            // 
            // lblUnidade
            // 
            this.lblUnidade.AutoSize = true;
            this.lblUnidade.Location = new System.Drawing.Point(24, 128);
            this.lblUnidade.Text = "Unidade";
            this.lblUnidade.ForeColor = System.Drawing.Color.FromArgb(91, 102, 117);
            this.lblUnidade.TabIndex = 4;
            this.lblUnidade.Name = "lblUnidade";
            // 
            // txtUnidade
            // 
            this.txtUnidade.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUnidade.Location = new System.Drawing.Point(170, 124);
            this.txtUnidade.Size = new System.Drawing.Size(266, 29);
            this.txtUnidade.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtUnidade.TabIndex = 5;
            this.txtUnidade.Name = "txtUnidade";
            // 
            // lblMeta
            // 
            this.lblMeta.AutoSize = true;
            this.lblMeta.Location = new System.Drawing.Point(24, 176);
            this.lblMeta.Text = "Meta padrão";
            this.lblMeta.ForeColor = System.Drawing.Color.FromArgb(91, 102, 117);
            this.lblMeta.TabIndex = 6;
            this.lblMeta.Name = "lblMeta";
            // 
            // numMeta
            // 
            this.numMeta.DecimalPlaces = 2;
            this.numMeta.Location = new System.Drawing.Point(170, 172);
            this.numMeta.Maximum = new decimal(new int[] {
                        99999999,
                        0,
                        0,
                        0});
            this.numMeta.Size = new System.Drawing.Size(266, 29);
            this.numMeta.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.numMeta.TabIndex = 7;
            this.numMeta.Name = "numMeta";
            // 
            // chkAtivo
            // 
            this.chkAtivo.AutoSize = true;
            this.chkAtivo.Checked = true;
            this.chkAtivo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAtivo.Location = new System.Drawing.Point(170, 224);
            this.chkAtivo.Text = "Disponível para os usuários";
            this.chkAtivo.UseVisualStyleBackColor = true;
            this.chkAtivo.TabIndex = 8;
            this.chkAtivo.Name = "chkAtivo";
            // 
            // btnCancelar
            // 
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Location = new System.Drawing.Point(212, 308);
            this.btnCancelar.Size = new System.Drawing.Size(108, 40);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.BackColor = System.Drawing.Color.White;
            this.btnCancelar.ForeColor = System.Drawing.Color.FromArgb(27, 36, 48);
            this.btnCancelar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(213, 218, 225);
            this.btnCancelar.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.TabIndex = 9;
            this.btnCancelar.Name = "btnCancelar";
            // 
            // btnSalvar
            // 
            this.btnSalvar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSalvar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalvar.Location = new System.Drawing.Point(328, 308);
            this.btnSalvar.Size = new System.Drawing.Size(108, 40);
            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.UseVisualStyleBackColor = false;
            this.btnSalvar.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnSalvar.ForeColor = System.Drawing.Color.White;
            this.btnSalvar.FlatAppearance.BorderSize = 0;
            this.btnSalvar.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnSalvar.TabIndex = 10;
            this.btnSalvar.Name = "btnSalvar";
            ((System.ComponentModel.ISupportInitialize)(this.numMeta)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.ComboBox cboTipo;
        private System.Windows.Forms.Label lblUnidade;
        private System.Windows.Forms.TextBox txtUnidade;
        private System.Windows.Forms.Label lblMeta;
        private System.Windows.Forms.NumericUpDown numMeta;
        private System.Windows.Forms.CheckBox chkAtivo;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnSalvar;
    }
}
