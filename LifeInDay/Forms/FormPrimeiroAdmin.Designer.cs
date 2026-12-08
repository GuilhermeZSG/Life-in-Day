namespace TelasDesigner
{
    partial class FormPrimeiroAdmin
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
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblSenha = new System.Windows.Forms.Label();
            this.txtSenha = new System.Windows.Forms.TextBox();
            this.lblConfirmar = new System.Windows.Forms.Label();
            this.txtConfirmar = new System.Windows.Forms.TextBox();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnCriar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // FormPrimeiroAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(460, 330);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Criar primeiro administrador";
            this.AcceptButton = this.btnCriar;
            this.CancelButton = this.btnCancelar;
            this.Name = "FormPrimeiroAdmin";
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblSenha);
            this.Controls.Add(this.txtSenha);
            this.Controls.Add(this.lblConfirmar);
            this.Controls.Add(this.txtConfirmar);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnCriar);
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
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(24, 80);
            this.lblEmail.Text = "E-mail";
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(91, 102, 117);
            this.lblEmail.TabIndex = 2;
            this.lblEmail.Name = "lblEmail";
            // 
            // txtEmail
            // 
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Location = new System.Drawing.Point(170, 76);
            this.txtEmail.Size = new System.Drawing.Size(266, 29);
            this.txtEmail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtEmail.TabIndex = 3;
            this.txtEmail.Name = "txtEmail";
            // 
            // lblSenha
            // 
            this.lblSenha.AutoSize = true;
            this.lblSenha.Location = new System.Drawing.Point(24, 128);
            this.lblSenha.Text = "Senha";
            this.lblSenha.ForeColor = System.Drawing.Color.FromArgb(91, 102, 117);
            this.lblSenha.TabIndex = 4;
            this.lblSenha.Name = "lblSenha";
            // 
            // txtSenha
            // 
            this.txtSenha.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSenha.Location = new System.Drawing.Point(170, 124);
            this.txtSenha.Size = new System.Drawing.Size(266, 29);
            this.txtSenha.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtSenha.UseSystemPasswordChar = true;
            this.txtSenha.TabIndex = 5;
            this.txtSenha.Name = "txtSenha";
            // 
            // lblConfirmar
            // 
            this.lblConfirmar.AutoSize = true;
            this.lblConfirmar.Location = new System.Drawing.Point(24, 176);
            this.lblConfirmar.Text = "Repetir a senha";
            this.lblConfirmar.ForeColor = System.Drawing.Color.FromArgb(91, 102, 117);
            this.lblConfirmar.TabIndex = 6;
            this.lblConfirmar.Name = "lblConfirmar";
            // 
            // txtConfirmar
            // 
            this.txtConfirmar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtConfirmar.Location = new System.Drawing.Point(170, 172);
            this.txtConfirmar.Size = new System.Drawing.Size(266, 29);
            this.txtConfirmar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtConfirmar.UseSystemPasswordChar = true;
            this.txtConfirmar.TabIndex = 7;
            this.txtConfirmar.Name = "txtConfirmar";
            // 
            // btnCancelar
            // 
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Location = new System.Drawing.Point(212, 258);
            this.btnCancelar.Size = new System.Drawing.Size(108, 40);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.BackColor = System.Drawing.Color.White;
            this.btnCancelar.ForeColor = System.Drawing.Color.FromArgb(27, 36, 48);
            this.btnCancelar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(213, 218, 225);
            this.btnCancelar.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.TabIndex = 8;
            this.btnCancelar.Name = "btnCancelar";
            // 
            // btnCriar
            // 
            this.btnCriar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCriar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCriar.Location = new System.Drawing.Point(328, 258);
            this.btnCriar.Size = new System.Drawing.Size(108, 40);
            this.btnCriar.Text = "Criar";
            this.btnCriar.UseVisualStyleBackColor = false;
            this.btnCriar.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnCriar.ForeColor = System.Drawing.Color.White;
            this.btnCriar.FlatAppearance.BorderSize = 0;
            this.btnCriar.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnCriar.TabIndex = 9;
            this.btnCriar.Name = "btnCriar";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblSenha;
        private System.Windows.Forms.TextBox txtSenha;
        private System.Windows.Forms.Label lblConfirmar;
        private System.Windows.Forms.TextBox txtConfirmar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnCriar;
    }
}
