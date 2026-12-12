namespace LifeInDay.Telas
{
    partial class TelaVisaoGeral
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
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
            pnlTotalUsuarios = new Panel();
            lblTotal = new Label();
            label1 = new Label();
            pnlNovosSemana = new Panel();
            lblNovos = new Label();
            label3 = new Label();
            pnlSuspensos = new Panel();
            lblSuspensos = new Label();
            label4 = new Label();
            label2 = new Label();
            label5 = new Label();
            pnlHabitos = new Panel();
            pnlModulos = new Panel();
            panel1 = new Panel();
            panel2 = new Panel();
            panel3 = new Panel();
            iconPictureBox1 = new FontAwesome.Sharp.IconPictureBox();
            iconPictureBox2 = new FontAwesome.Sharp.IconPictureBox();
            iconPictureBox3 = new FontAwesome.Sharp.IconPictureBox();
            pnlTotalUsuarios.SuspendLayout();
            pnlNovosSemana.SuspendLayout();
            pnlSuspensos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox3).BeginInit();
            SuspendLayout();
            // 
            // pnlTotalUsuarios
            // 
            pnlTotalUsuarios.BackColor = Color.White;
            pnlTotalUsuarios.Controls.Add(iconPictureBox1);
            pnlTotalUsuarios.Controls.Add(panel1);
            pnlTotalUsuarios.Controls.Add(label1);
            pnlTotalUsuarios.Controls.Add(lblTotal);
            pnlTotalUsuarios.Location = new Point(25, 85);
            pnlTotalUsuarios.Margin = new Padding(2);
            pnlTotalUsuarios.Name = "pnlTotalUsuarios";
            pnlTotalUsuarios.Size = new Size(278, 115);
            pnlTotalUsuarios.TabIndex = 0;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(86, 49, 107);
            lblTotal.Location = new Point(70, 40);
            lblTotal.Margin = new Padding(2, 0, 2, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(40, 47);
            lblTotal.TabIndex = 1;
            lblTotal.Text = "0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11.25F);
            label1.ForeColor = Color.FromArgb(101, 65, 125);
            label1.Location = new Point(70, 20);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.No;
            label1.Size = new Size(123, 20);
            label1.TabIndex = 0;
            label1.Text = "Total de Usuarios";
            // 
            // pnlNovosSemana
            // 
            pnlNovosSemana.BackColor = Color.White;
            pnlNovosSemana.Controls.Add(iconPictureBox2);
            pnlNovosSemana.Controls.Add(panel2);
            pnlNovosSemana.Controls.Add(lblNovos);
            pnlNovosSemana.Controls.Add(label3);
            pnlNovosSemana.Location = new Point(318, 85);
            pnlNovosSemana.Margin = new Padding(2);
            pnlNovosSemana.Name = "pnlNovosSemana";
            pnlNovosSemana.Size = new Size(278, 115);
            pnlNovosSemana.TabIndex = 1;
            // 
            // lblNovos
            // 
            lblNovos.AutoSize = true;
            lblNovos.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold);
            lblNovos.ForeColor = Color.FromArgb(86, 49, 107);
            lblNovos.Location = new Point(70, 40);
            lblNovos.Margin = new Padding(2, 0, 2, 0);
            lblNovos.Name = "lblNovos";
            lblNovos.Size = new Size(40, 47);
            lblNovos.TabIndex = 3;
            lblNovos.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F);
            label3.ForeColor = Color.FromArgb(101, 65, 125);
            label3.Location = new Point(70, 20);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(128, 20);
            label3.TabIndex = 2;
            label3.Text = "Novos na Semana";
            // 
            // pnlSuspensos
            // 
            pnlSuspensos.BackColor = Color.White;
            pnlSuspensos.Controls.Add(lblSuspensos);
            pnlSuspensos.Controls.Add(label4);
            pnlSuspensos.Controls.Add(iconPictureBox3);
            pnlSuspensos.Controls.Add(panel3);
            pnlSuspensos.Location = new Point(611, 85);
            pnlSuspensos.Margin = new Padding(2);
            pnlSuspensos.Name = "pnlSuspensos";
            pnlSuspensos.Size = new Size(278, 115);
            pnlSuspensos.TabIndex = 2;
            // 
            // lblSuspensos
            // 
            lblSuspensos.AutoSize = true;
            lblSuspensos.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold);
            lblSuspensos.ForeColor = Color.FromArgb(86, 49, 107);
            lblSuspensos.Location = new Point(70, 40);
            lblSuspensos.Margin = new Padding(2, 0, 2, 0);
            lblSuspensos.Name = "lblSuspensos";
            lblSuspensos.Size = new Size(40, 47);
            lblSuspensos.TabIndex = 5;
            lblSuspensos.Text = "0";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11.25F);
            label4.ForeColor = Color.FromArgb(101, 65, 125);
            label4.Location = new Point(70, 20);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(125, 20);
            label4.TabIndex = 4;
            label4.Text = "Contas Suspensas";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(86, 49, 107);
            label2.Location = new Point(25, 10);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(189, 45);
            label2.TabIndex = 3;
            label2.Text = "Visão Geral";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(120, 101, 130);
            label5.Location = new Point(25, 48);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(222, 17);
            label5.TabIndex = 4;
            label5.Text = "Dados sobre as contas dos usuarios";
            // 
            // pnlHabitos
            // 
            pnlHabitos.BackColor = Color.White;
            pnlHabitos.Location = new Point(25, 220);
            pnlHabitos.Name = "pnlHabitos";
            pnlHabitos.Size = new Size(424, 342);
            pnlHabitos.TabIndex = 5;
            // 
            // pnlModulos
            // 
            pnlModulos.BackColor = Color.White;
            pnlModulos.Location = new Point(465, 220);
            pnlModulos.Name = "pnlModulos";
            pnlModulos.Size = new Size(424, 342);
            pnlModulos.TabIndex = 6;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(149, 101, 181);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(278, 4);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(149, 101, 181);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(278, 4);
            panel2.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(149, 101, 181);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(278, 4);
            panel3.TabIndex = 0;
            // 
            // iconPictureBox1
            // 
            iconPictureBox1.BackColor = Color.FromArgb(243, 229, 252);
            iconPictureBox1.ForeColor = Color.FromArgb(149, 101, 181);
            iconPictureBox1.IconChar = FontAwesome.Sharp.IconChar.Users;
            iconPictureBox1.IconColor = Color.FromArgb(149, 101, 181);
            iconPictureBox1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox1.Location = new Point(14, 20);
            iconPictureBox1.Name = "iconPictureBox1";
            iconPictureBox1.Size = new Size(45, 45);
            iconPictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            iconPictureBox1.TabIndex = 1;
            iconPictureBox1.TabStop = false;
            // 
            // iconPictureBox2
            // 
            iconPictureBox2.BackColor = Color.FromArgb(243, 229, 252);
            iconPictureBox2.ForeColor = Color.FromArgb(149, 101, 181);
            iconPictureBox2.IconChar = FontAwesome.Sharp.IconChar.UserPlus;
            iconPictureBox2.IconColor = Color.FromArgb(149, 101, 181);
            iconPictureBox2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox2.Location = new Point(15, 20);
            iconPictureBox2.Name = "iconPictureBox2";
            iconPictureBox2.Size = new Size(45, 45);
            iconPictureBox2.SizeMode = PictureBoxSizeMode.CenterImage;
            iconPictureBox2.TabIndex = 2;
            iconPictureBox2.TabStop = false;
            // 
            // iconPictureBox3
            // 
            iconPictureBox3.BackColor = Color.FromArgb(243, 229, 252);
            iconPictureBox3.ForeColor = Color.FromArgb(149, 101, 181);
            iconPictureBox3.IconChar = FontAwesome.Sharp.IconChar.UserSlash;
            iconPictureBox3.IconColor = Color.FromArgb(149, 101, 181);
            iconPictureBox3.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox3.Location = new Point(15, 20);
            iconPictureBox3.Name = "iconPictureBox3";
            iconPictureBox3.Size = new Size(45, 45);
            iconPictureBox3.SizeMode = PictureBoxSizeMode.CenterImage;
            iconPictureBox3.TabIndex = 3;
            iconPictureBox3.TabStop = false;
            // 
            // TelaVisaoGeral
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 247, 252);
            Controls.Add(pnlModulos);
            Controls.Add(pnlHabitos);
            Controls.Add(label5);
            Controls.Add(label2);
            Controls.Add(pnlSuspensos);
            Controls.Add(pnlNovosSemana);
            Controls.Add(pnlTotalUsuarios);
            Margin = new Padding(2);
            Name = "TelaVisaoGeral";
            Size = new Size(914, 589);
            Load += TelaVisaoGeral_Load;
            pnlTotalUsuarios.ResumeLayout(false);
            pnlTotalUsuarios.PerformLayout();
            pnlNovosSemana.ResumeLayout(false);
            pnlNovosSemana.PerformLayout();
            pnlSuspensos.ResumeLayout(false);
            pnlSuspensos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlTotalUsuarios;
        private Label lblTotal;
        private Label label1;
        private Panel pnlNovosSemana;
        private Label lblNovos;
        private Label label3;
        private Panel pnlSuspensos;
        private Label lblSuspensos;
        private Label label4;
        private Label label2;
        private Label label5;
        private Panel pnlHabitos;
        private Panel pnlModulos;
        private Panel panel1;
        private Panel panel2;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox1;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox2;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox3;
        private Panel panel3;
    }
}
