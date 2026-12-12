namespace LifeInDay
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pnlMenu = new Panel();
            pnlPerfil = new Panel();
            label3 = new Label();
            btnSair = new Button();
            pnlLogo = new Panel();
            picLogo = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            icbHistorico = new FontAwesome.Sharp.IconButton();
            icbCategorias = new FontAwesome.Sharp.IconButton();
            icbHabitos = new FontAwesome.Sharp.IconButton();
            icbUsuarios = new FontAwesome.Sharp.IconButton();
            icbVisaoGeral = new FontAwesome.Sharp.IconButton();
            notifyIcon1 = new NotifyIcon(components);
            panel2 = new Panel();
            pnlConteudo = new Panel();
            pnlMenu.SuspendLayout();
            pnlPerfil.SuspendLayout();
            pnlLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(220, 198, 240);
            pnlMenu.Controls.Add(pnlPerfil);
            pnlMenu.Controls.Add(pnlLogo);
            pnlMenu.Controls.Add(icbHistorico);
            pnlMenu.Controls.Add(icbCategorias);
            pnlMenu.Controls.Add(icbHabitos);
            pnlMenu.Controls.Add(icbUsuarios);
            pnlMenu.Controls.Add(icbVisaoGeral);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(240, 589);
            pnlMenu.TabIndex = 0;
            pnlMenu.Paint += pnlMenu_Paint;
            pnlMenu.Resize += pnlMenu_Resize;
            // 
            // pnlPerfil
            // 
            pnlPerfil.BackColor = Color.FromArgb(89, 49, 107);
            pnlPerfil.Controls.Add(label3);
            pnlPerfil.Controls.Add(btnSair);
            pnlPerfil.Dock = DockStyle.Bottom;
            pnlPerfil.Location = new Point(0, 489);
            pnlPerfil.Name = "pnlPerfil";
            pnlPerfil.Size = new Size(240, 100);
            pnlPerfil.TabIndex = 20;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(58, 18);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(120, 21);
            label3.TabIndex = 17;
            label3.Text = "Administrador";
            // 
            // btnSair
            // 
            btnSair.BackColor = Color.FromArgb(149, 101, 181);
            btnSair.Cursor = Cursors.Hand;
            btnSair.FlatAppearance.BorderColor = Color.FromArgb(220, 198, 240);
            btnSair.FlatStyle = FlatStyle.Flat;
            btnSair.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSair.ForeColor = Color.White;
            btnSair.Location = new Point(14, 47);
            btnSair.Margin = new Padding(2);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(210, 35);
            btnSair.TabIndex = 18;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;
            // 
            // pnlLogo
            // 
            pnlLogo.BackColor = Color.FromArgb(86, 49, 107);
            pnlLogo.Controls.Add(picLogo);
            pnlLogo.Controls.Add(label1);
            pnlLogo.Controls.Add(label2);
            pnlLogo.Dock = DockStyle.Top;
            pnlLogo.Location = new Point(0, 0);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(240, 120);
            pnlLogo.TabIndex = 19;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(10, 24);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(65, 65);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 3;
            picLogo.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(81, 33);
            label1.Name = "label1";
            label1.Size = new Size(135, 32);
            label1.TabIndex = 1;
            label1.Text = "Life in Day";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(89, 65);
            label2.Name = "label2";
            label2.Size = new Size(118, 15);
            label2.TabIndex = 2;
            label2.Text = "Painel administrativo";
            label2.Click += label2_Click;
            // 
            // icbHistorico
            // 
            icbHistorico.BackColor = Color.Transparent;
            icbHistorico.Cursor = Cursors.Hand;
            icbHistorico.FlatAppearance.BorderSize = 0;
            icbHistorico.FlatAppearance.MouseDownBackColor = Color.FromArgb(149, 101, 181);
            icbHistorico.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 198, 240);
            icbHistorico.FlatStyle = FlatStyle.Flat;
            icbHistorico.Font = new Font("Segoe UI", 11.25F);
            icbHistorico.ForeColor = Color.FromArgb(86, 49, 107);
            icbHistorico.IconChar = FontAwesome.Sharp.IconChar.Eye;
            icbHistorico.IconColor = Color.Black;
            icbHistorico.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icbHistorico.IconSize = 25;
            icbHistorico.ImageAlign = ContentAlignment.MiddleRight;
            icbHistorico.Location = new Point(4, 302);
            icbHistorico.Name = "icbHistorico";
            icbHistorico.Padding = new Padding(15, 0, 0, 0);
            icbHistorico.Size = new Size(235, 38);
            icbHistorico.TabIndex = 16;
            icbHistorico.Text = "Historico";
            icbHistorico.TextAlign = ContentAlignment.MiddleLeft;
            icbHistorico.TextImageRelation = TextImageRelation.TextBeforeImage;
            icbHistorico.UseVisualStyleBackColor = false;
            icbHistorico.Click += icbHistorico_Click;
            // 
            // icbCategorias
            // 
            icbCategorias.BackColor = Color.Transparent;
            icbCategorias.Cursor = Cursors.Hand;
            icbCategorias.FlatAppearance.BorderSize = 0;
            icbCategorias.FlatAppearance.MouseDownBackColor = Color.FromArgb(149, 101, 181);
            icbCategorias.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 198, 240);
            icbCategorias.FlatStyle = FlatStyle.Flat;
            icbCategorias.Font = new Font("Segoe UI", 11.25F);
            icbCategorias.ForeColor = Color.FromArgb(86, 49, 107);
            icbCategorias.IconChar = FontAwesome.Sharp.IconChar.Clipboard;
            icbCategorias.IconColor = Color.Black;
            icbCategorias.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icbCategorias.IconSize = 25;
            icbCategorias.ImageAlign = ContentAlignment.MiddleRight;
            icbCategorias.Location = new Point(3, 258);
            icbCategorias.Name = "icbCategorias";
            icbCategorias.Padding = new Padding(15, 0, 0, 0);
            icbCategorias.Size = new Size(235, 38);
            icbCategorias.TabIndex = 15;
            icbCategorias.Text = "Categorias";
            icbCategorias.TextAlign = ContentAlignment.MiddleLeft;
            icbCategorias.TextImageRelation = TextImageRelation.TextBeforeImage;
            icbCategorias.UseVisualStyleBackColor = false;
            icbCategorias.Click += icbCategorias_Click;
            // 
            // icbHabitos
            // 
            icbHabitos.BackColor = Color.Transparent;
            icbHabitos.Cursor = Cursors.Hand;
            icbHabitos.FlatAppearance.BorderSize = 0;
            icbHabitos.FlatAppearance.MouseDownBackColor = Color.FromArgb(149, 101, 181);
            icbHabitos.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 198, 240);
            icbHabitos.FlatStyle = FlatStyle.Flat;
            icbHabitos.Font = new Font("Segoe UI", 11.25F);
            icbHabitos.ForeColor = Color.FromArgb(86, 49, 107);
            icbHabitos.IconChar = FontAwesome.Sharp.IconChar.Leaf;
            icbHabitos.IconColor = Color.Black;
            icbHabitos.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icbHabitos.IconSize = 25;
            icbHabitos.ImageAlign = ContentAlignment.MiddleRight;
            icbHabitos.Location = new Point(3, 214);
            icbHabitos.Name = "icbHabitos";
            icbHabitos.Padding = new Padding(15, 0, 0, 0);
            icbHabitos.Size = new Size(235, 38);
            icbHabitos.TabIndex = 14;
            icbHabitos.Text = "Habitos";
            icbHabitos.TextAlign = ContentAlignment.MiddleLeft;
            icbHabitos.TextImageRelation = TextImageRelation.TextBeforeImage;
            icbHabitos.UseVisualStyleBackColor = false;
            icbHabitos.Click += icbHabitos_Click;
            // 
            // icbUsuarios
            // 
            icbUsuarios.BackColor = Color.Transparent;
            icbUsuarios.Cursor = Cursors.Hand;
            icbUsuarios.FlatAppearance.BorderSize = 0;
            icbUsuarios.FlatAppearance.MouseDownBackColor = Color.FromArgb(149, 101, 181);
            icbUsuarios.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 198, 240);
            icbUsuarios.FlatStyle = FlatStyle.Flat;
            icbUsuarios.Font = new Font("Segoe UI", 11.25F);
            icbUsuarios.ForeColor = Color.FromArgb(86, 49, 107);
            icbUsuarios.IconChar = FontAwesome.Sharp.IconChar.User;
            icbUsuarios.IconColor = Color.Black;
            icbUsuarios.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icbUsuarios.IconSize = 25;
            icbUsuarios.ImageAlign = ContentAlignment.MiddleRight;
            icbUsuarios.Location = new Point(3, 170);
            icbUsuarios.Name = "icbUsuarios";
            icbUsuarios.Padding = new Padding(15, 0, 0, 0);
            icbUsuarios.Size = new Size(235, 38);
            icbUsuarios.TabIndex = 13;
            icbUsuarios.Text = "Usuarios";
            icbUsuarios.TextAlign = ContentAlignment.MiddleLeft;
            icbUsuarios.TextImageRelation = TextImageRelation.TextBeforeImage;
            icbUsuarios.UseVisualStyleBackColor = false;
            icbUsuarios.Click += icbUsuarios_Click;
            // 
            // icbVisaoGeral
            // 
            icbVisaoGeral.BackColor = Color.Transparent;
            icbVisaoGeral.Cursor = Cursors.Hand;
            icbVisaoGeral.FlatAppearance.BorderSize = 0;
            icbVisaoGeral.FlatAppearance.MouseDownBackColor = Color.FromArgb(149, 101, 181);
            icbVisaoGeral.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 198, 240);
            icbVisaoGeral.FlatStyle = FlatStyle.Flat;
            icbVisaoGeral.Font = new Font("Segoe UI", 11.25F);
            icbVisaoGeral.ForeColor = Color.FromArgb(86, 49, 107);
            icbVisaoGeral.IconChar = FontAwesome.Sharp.IconChar.ChartLine;
            icbVisaoGeral.IconColor = Color.Black;
            icbVisaoGeral.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icbVisaoGeral.IconSize = 25;
            icbVisaoGeral.ImageAlign = ContentAlignment.MiddleRight;
            icbVisaoGeral.Location = new Point(1, 126);
            icbVisaoGeral.Name = "icbVisaoGeral";
            icbVisaoGeral.Padding = new Padding(15, 0, 0, 0);
            icbVisaoGeral.Size = new Size(236, 38);
            icbVisaoGeral.TabIndex = 12;
            icbVisaoGeral.Text = "Visão Geral";
            icbVisaoGeral.TextAlign = ContentAlignment.MiddleLeft;
            icbVisaoGeral.TextImageRelation = TextImageRelation.TextBeforeImage;
            icbVisaoGeral.UseVisualStyleBackColor = false;
            icbVisaoGeral.Click += icbVisaoGeral_Click;
            // 
            // notifyIcon1
            // 
            notifyIcon1.Text = "notifyIcon1";
            notifyIcon1.Visible = true;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(pnlConteudo);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(240, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(913, 589);
            panel2.TabIndex = 1;
            // 
            // pnlConteudo
            // 
            pnlConteudo.BackColor = Color.FromArgb(249, 247, 252);
            pnlConteudo.Dock = DockStyle.Fill;
            pnlConteudo.Location = new Point(0, 0);
            pnlConteudo.Margin = new Padding(2);
            pnlConteudo.Name = "pnlConteudo";
            pnlConteudo.Size = new Size(913, 589);
            pnlConteudo.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1153, 589);
            Controls.Add(panel2);
            Controls.Add(pnlMenu);
            Name = "Form1";
            RightToLeft = RightToLeft.Yes;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Life in Day";
            pnlMenu.ResumeLayout(false);
            pnlPerfil.ResumeLayout(false);
            pnlPerfil.PerformLayout();
            pnlLogo.ResumeLayout(false);
            pnlLogo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private Label label2;
        private Label label1;
        private NotifyIcon notifyIcon1;
        private Panel panel2;
        private FontAwesome.Sharp.IconButton icbVisaoGeral;
        private FontAwesome.Sharp.IconButton icbUsuarios;
        private FontAwesome.Sharp.IconButton icbHistorico;
        private FontAwesome.Sharp.IconButton icbCategorias;
        private FontAwesome.Sharp.IconButton icbHabitos;
        private Button btnSair;
        private Label label3;
        private Panel pnlConteudo;
        private Panel pnlLogo;
        private Panel pnlPerfil;
        private PictureBox picLogo;
    }
}
