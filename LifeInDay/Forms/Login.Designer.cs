namespace LifeInDay.Forms
{
    partial class Login
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            label1 = new Label();
            label2 = new Label();
            txtEmail = new TextBox();
            label4 = new Label();
            txtSenha = new TextBox();
            label3 = new Label();
            btnEntrar = new Button();
            picLogo = new PictureBox();
            lblNomeSistema = new Label();
            panelBordaEmail = new Panel();
            panelEmail = new Panel();
            icpEmail = new FontAwesome.Sharp.IconPictureBox();
            panelBordaSenha = new Panel();
            panelSenha = new Panel();
            icbMostrarSenha = new FontAwesome.Sharp.IconButton();
            icpSenha = new FontAwesome.Sharp.IconPictureBox();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            panelBordaEmail.SuspendLayout();
            panelEmail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)icpEmail).BeginInit();
            panelBordaSenha.SuspendLayout();
            panelSenha.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)icpSenha).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(86, 49, 107);
            label1.Location = new Point(40, 160);
            label1.Name = "label1";
            label1.Size = new Size(360, 45);
            label1.TabIndex = 0;
            label1.Text = "BEM VINDO!";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(86, 49, 107);
            label2.Location = new Point(36, 16);
            label2.Name = "label2";
            label2.Size = new Size(52, 20);
            label2.TabIndex = 1;
            label2.Text = "E-mail";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(8, 42);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "\nDigite seu e-mail";
            txtEmail.Size = new Size(347, 25);
            txtEmail.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(86, 49, 107);
            label4.Location = new Point(36, 17);
            label4.Name = "label4";
            label4.Size = new Size(49, 20);
            label4.TabIndex = 4;
            label4.Text = "Senha";
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(8, 42);
            txtSenha.Name = "txtSenha";
            txtSenha.PlaceholderText = "Digite sua senha";
            txtSenha.Size = new Size(347, 25);
            txtSenha.TabIndex = 5;
            txtSenha.UseSystemPasswordChar = true;
            // 
            // label3
            // 
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(120, 101, 130);
            label3.Location = new Point(40, 205);
            label3.Name = "label3";
            label3.Size = new Size(360, 25);
            label3.TabIndex = 6;
            label3.Text = "Acesse sua conta para continuar";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnEntrar
            // 
            btnEntrar.BackColor = Color.FromArgb(149, 101, 181);
            btnEntrar.Cursor = Cursors.Hand;
            btnEntrar.FlatAppearance.BorderSize = 0;
            btnEntrar.FlatAppearance.MouseDownBackColor = Color.FromArgb(86, 49, 107);
            btnEntrar.FlatAppearance.MouseOverBackColor = Color.FromArgb(128, 82, 160);
            btnEntrar.FlatStyle = FlatStyle.Flat;
            btnEntrar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEntrar.ForeColor = Color.White;
            btnEntrar.Location = new Point(40, 488);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(360, 45);
            btnEntrar.TabIndex = 7;
            btnEntrar.Text = "ENTRAR";
            btnEntrar.UseVisualStyleBackColor = false;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(170, 20);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(100, 100);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 8;
            picLogo.TabStop = false;
            // 
            // lblNomeSistema
            // 
            lblNomeSistema.BackColor = Color.Transparent;
            lblNomeSistema.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNomeSistema.ForeColor = Color.FromArgb(149, 101, 181);
            lblNomeSistema.Location = new Point(40, 125);
            lblNomeSistema.Name = "lblNomeSistema";
            lblNomeSistema.Size = new Size(360, 35);
            lblNomeSistema.TabIndex = 9;
            lblNomeSistema.Text = "Life in Day";
            lblNomeSistema.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelBordaEmail
            // 
            panelBordaEmail.BackColor = Color.FromArgb(220, 198, 240);
            panelBordaEmail.Controls.Add(panelEmail);
            panelBordaEmail.Location = new Point(40, 247);
            panelBordaEmail.Name = "panelBordaEmail";
            panelBordaEmail.Padding = new Padding(1);
            panelBordaEmail.Size = new Size(360, 97);
            panelBordaEmail.TabIndex = 10;
            // 
            // panelEmail
            // 
            panelEmail.BackColor = Color.White;
            panelEmail.Controls.Add(icpEmail);
            panelEmail.Controls.Add(txtEmail);
            panelEmail.Controls.Add(label2);
            panelEmail.Dock = DockStyle.Fill;
            panelEmail.Location = new Point(1, 1);
            panelEmail.Name = "panelEmail";
            panelEmail.Size = new Size(358, 95);
            panelEmail.TabIndex = 7;
            // 
            // icpEmail
            // 
            icpEmail.BackColor = Color.Transparent;
            icpEmail.ForeColor = Color.FromArgb(149, 101, 181);
            icpEmail.IconChar = FontAwesome.Sharp.IconChar.Envelope;
            icpEmail.IconColor = Color.FromArgb(149, 101, 181);
            icpEmail.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icpEmail.IconSize = 25;
            icpEmail.Location = new Point(9, 17);
            icpEmail.Name = "icpEmail";
            icpEmail.Size = new Size(25, 25);
            icpEmail.TabIndex = 6;
            icpEmail.TabStop = false;
            // 
            // panelBordaSenha
            // 
            panelBordaSenha.BackColor = Color.FromArgb(220, 198, 240);
            panelBordaSenha.Controls.Add(panelSenha);
            panelBordaSenha.Location = new Point(40, 366);
            panelBordaSenha.Name = "panelBordaSenha";
            panelBordaSenha.Padding = new Padding(1);
            panelBordaSenha.Size = new Size(361, 97);
            panelBordaSenha.TabIndex = 11;
            // 
            // panelSenha
            // 
            panelSenha.BackColor = Color.White;
            panelSenha.Controls.Add(icbMostrarSenha);
            panelSenha.Controls.Add(icpSenha);
            panelSenha.Controls.Add(label4);
            panelSenha.Controls.Add(txtSenha);
            panelSenha.Dock = DockStyle.Fill;
            panelSenha.Location = new Point(1, 1);
            panelSenha.Name = "panelSenha";
            panelSenha.Size = new Size(359, 95);
            panelSenha.TabIndex = 7;
            // 
            // icbMostrarSenha
            // 
            icbMostrarSenha.BackColor = Color.White;
            icbMostrarSenha.Cursor = Cursors.Hand;
            icbMostrarSenha.FlatAppearance.BorderSize = 0;
            icbMostrarSenha.FlatStyle = FlatStyle.Flat;
            icbMostrarSenha.IconChar = FontAwesome.Sharp.IconChar.EyeSlash;
            icbMostrarSenha.IconColor = Color.FromArgb(149, 101, 181);
            icbMostrarSenha.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icbMostrarSenha.IconSize = 20;
            icbMostrarSenha.Location = new Point(320, 41);
            icbMostrarSenha.Name = "icbMostrarSenha";
            icbMostrarSenha.Size = new Size(35, 24);
            icbMostrarSenha.TabIndex = 8;
            icbMostrarSenha.TabStop = false;
            icbMostrarSenha.UseVisualStyleBackColor = false;
            icbMostrarSenha.Click += icbMostrarSenha_Click;
            // 
            // icpSenha
            // 
            icpSenha.BackColor = Color.Transparent;
            icpSenha.ForeColor = Color.FromArgb(149, 101, 181);
            icpSenha.IconChar = FontAwesome.Sharp.IconChar.Lock;
            icpSenha.IconColor = Color.FromArgb(149, 101, 181);
            icpSenha.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icpSenha.IconSize = 25;
            icpSenha.Location = new Point(10, 16);
            icpSenha.Name = "icpSenha";
            icpSenha.Size = new Size(25, 25);
            icpSenha.TabIndex = 7;
            icpSenha.TabStop = false;
            // 
            // Login
            // 
            AcceptButton = btnEntrar;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 247, 252);
            ClientSize = new Size(444, 545);
            Controls.Add(panelBordaSenha);
            Controls.Add(panelBordaEmail);
            Controls.Add(lblNomeSistema);
            Controls.Add(picLogo);
            Controls.Add(btnEntrar);
            Controls.Add(label3);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Life in Day - Login";
            Paint += Login_Paint;
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            panelBordaEmail.ResumeLayout(false);
            panelEmail.ResumeLayout(false);
            panelEmail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)icpEmail).EndInit();
            panelBordaSenha.ResumeLayout(false);
            panelSenha.ResumeLayout(false);
            panelSenha.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)icpSenha).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtEmail;
        private Label label4;
        private TextBox txtSenha;
        private Label label3;
        private Button btnEntrar;
        private PictureBox picLogo;
        private Label lblNomeSistema;
        private Panel panelBordaEmail;
        private FontAwesome.Sharp.IconPictureBox icpEmail;
        private Panel panelEmail;
        private Panel panelBordaSenha;
        private Panel panelSenha;
        private FontAwesome.Sharp.IconPictureBox icpSenha;
        private FontAwesome.Sharp.IconButton icbMostrarSenha;
    }
}