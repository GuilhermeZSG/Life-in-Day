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
            pnlMenu = new Panel();
            btnSair = new Button();
            label3 = new Label();
            icbHistorico = new FontAwesome.Sharp.IconButton();
            icbCategorias = new FontAwesome.Sharp.IconButton();
            icbHabitos = new FontAwesome.Sharp.IconButton();
            icbUsuarios = new FontAwesome.Sharp.IconButton();
            icbVisaoGeral = new FontAwesome.Sharp.IconButton();
            label2 = new Label();
            label1 = new Label();
            notifyIcon1 = new NotifyIcon(components);
            panel2 = new Panel();
            pnlConteudo = new Panel();
            pnlLogo = new Panel();
            pnlPerfil = new Panel();
            pnlMenu.SuspendLayout();
            panel2.SuspendLayout();
            pnlLogo.SuspendLayout();
            pnlPerfil.SuspendLayout();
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
            pnlMenu.Size = new Size(239, 589);
            pnlMenu.TabIndex = 0;
            // 
            // btnSair
            // 
            btnSair.Location = new Point(77, 51);
            btnSair.Margin = new Padding(2);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(78, 20);
            btnSair.TabIndex = 18;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = true;
            btnSair.Click += btnSair_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(58, 18);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(120, 21);
            label3.TabIndex = 17;
            label3.Text = "Administrador";
            // 
            // icbHistorico
            // 
            icbHistorico.FlatAppearance.BorderSize = 0;
            icbHistorico.FlatStyle = FlatStyle.Flat;
            icbHistorico.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            icbHistorico.IconChar = FontAwesome.Sharp.IconChar.Eye;
            icbHistorico.IconColor = Color.Black;
            icbHistorico.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icbHistorico.IconSize = 25;
            icbHistorico.ImageAlign = ContentAlignment.MiddleRight;
            icbHistorico.Location = new Point(3, 265);
            icbHistorico.Name = "icbHistorico";
            icbHistorico.Size = new Size(235, 38);
            icbHistorico.TabIndex = 16;
            icbHistorico.Text = "Historico";
            icbHistorico.TextImageRelation = TextImageRelation.TextBeforeImage;
            icbHistorico.UseVisualStyleBackColor = false;
            // 
            // icbCategorias
            // 
            icbCategorias.FlatAppearance.BorderSize = 0;
            icbCategorias.FlatStyle = FlatStyle.Flat;
            icbCategorias.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            icbCategorias.IconChar = FontAwesome.Sharp.IconChar.Clipboard;
            icbCategorias.IconColor = Color.Black;
            icbCategorias.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icbCategorias.IconSize = 25;
            icbCategorias.ImageAlign = ContentAlignment.MiddleRight;
            icbCategorias.Location = new Point(3, 222);
            icbCategorias.Name = "icbCategorias";
            icbCategorias.Size = new Size(235, 38);
            icbCategorias.TabIndex = 15;
            icbCategorias.Text = "Categorias";
            icbCategorias.TextImageRelation = TextImageRelation.TextBeforeImage;
            icbCategorias.UseVisualStyleBackColor = false;
            icbCategorias.Click += icbCategorias_Click;
            // 
            // icbHabitos
            // 
            icbHabitos.FlatAppearance.BorderSize = 0;
            icbHabitos.FlatStyle = FlatStyle.Flat;
            icbHabitos.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            icbHabitos.IconChar = FontAwesome.Sharp.IconChar.Leaf;
            icbHabitos.IconColor = Color.Black;
            icbHabitos.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icbHabitos.IconSize = 25;
            icbHabitos.ImageAlign = ContentAlignment.MiddleRight;
            icbHabitos.Location = new Point(3, 176);
            icbHabitos.Name = "icbHabitos";
            icbHabitos.Size = new Size(235, 38);
            icbHabitos.TabIndex = 14;
            icbHabitos.Text = "Habitos";
            icbHabitos.TextImageRelation = TextImageRelation.TextBeforeImage;
            icbHabitos.UseVisualStyleBackColor = false;
            // 
            // icbUsuarios
            // 
            icbUsuarios.FlatAppearance.BorderSize = 0;
            icbUsuarios.FlatStyle = FlatStyle.Flat;
            icbUsuarios.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            icbUsuarios.IconChar = FontAwesome.Sharp.IconChar.User;
            icbUsuarios.IconColor = Color.Black;
            icbUsuarios.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icbUsuarios.IconSize = 25;
            icbUsuarios.ImageAlign = ContentAlignment.MiddleRight;
            icbUsuarios.Location = new Point(4, 132);
            icbUsuarios.Name = "icbUsuarios";
            icbUsuarios.Size = new Size(235, 38);
            icbUsuarios.TabIndex = 13;
            icbUsuarios.Text = "Usuarios";
            icbUsuarios.TextImageRelation = TextImageRelation.TextBeforeImage;
            icbUsuarios.UseVisualStyleBackColor = false;
            // 
            // icbVisaoGeral
            // 
            icbVisaoGeral.FlatAppearance.BorderSize = 0;
            icbVisaoGeral.FlatStyle = FlatStyle.Flat;
            icbVisaoGeral.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            icbVisaoGeral.IconChar = FontAwesome.Sharp.IconChar.ChartLine;
            icbVisaoGeral.IconColor = Color.Black;
            icbVisaoGeral.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icbVisaoGeral.IconSize = 25;
            icbVisaoGeral.ImageAlign = ContentAlignment.MiddleRight;
            icbVisaoGeral.Location = new Point(3, 87);
            icbVisaoGeral.Name = "icbVisaoGeral";
            icbVisaoGeral.Size = new Size(236, 38);
            icbVisaoGeral.TabIndex = 12;
            icbVisaoGeral.Text = "Visão Geral";
            icbVisaoGeral.TextAlign = ContentAlignment.MiddleRight;
            icbVisaoGeral.TextImageRelation = TextImageRelation.TextBeforeImage;
            icbVisaoGeral.UseVisualStyleBackColor = false;
            icbVisaoGeral.Click += icbVisaoGeral_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Light", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 39);
            label2.Name = "label2";
            label2.Size = new Size(98, 13);
            label2.TabIndex = 2;
            label2.Text = "Painel administrativo";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(117, 30);
            label1.TabIndex = 1;
            label1.Text = "Life in Day";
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
            panel2.Location = new Point(239, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(914, 589);
            panel2.TabIndex = 1;
            // 
            // pnlConteudo
            // 
            pnlConteudo.Dock = DockStyle.Fill;
            pnlConteudo.Location = new Point(0, 0);
            pnlConteudo.Margin = new Padding(2);
            pnlConteudo.Name = "pnlConteudo";
            pnlConteudo.Size = new Size(914, 589);
            pnlConteudo.TabIndex = 0;
            // 
            // pnlLogo
            // 
            pnlLogo.Controls.Add(label1);
            pnlLogo.Controls.Add(label2);
            pnlLogo.Location = new Point(0, 0);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(239, 74);
            pnlLogo.TabIndex = 19;
            // 
            // pnlPerfil
            // 
            pnlPerfil.Controls.Add(label3);
            pnlPerfil.Controls.Add(btnSair);
            pnlPerfil.Location = new Point(0, 498);
            pnlPerfil.Name = "pnlPerfil";
            pnlPerfil.Size = new Size(239, 91);
            pnlPerfil.TabIndex = 20;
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
            panel2.ResumeLayout(false);
            pnlLogo.ResumeLayout(false);
            pnlLogo.PerformLayout();
            pnlPerfil.ResumeLayout(false);
            pnlPerfil.PerformLayout();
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
    }
}
