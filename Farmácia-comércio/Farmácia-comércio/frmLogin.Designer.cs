namespace Farmácia_comércio
{
    partial class frmLogin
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
            lblTitulo_Login = new Label();
            lblUsuario_Login = new Label();
            txtUsuario = new TextBox();
            lblSenha_Login = new Label();
            txtSenha = new TextBox();
            btnEntrar = new Button();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            btnPagina_Cadastro = new Button();
            btnSair = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo_Login
            // 
            lblTitulo_Login.AutoSize = true;
            lblTitulo_Login.Font = new Font("Arial Narrow", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo_Login.Location = new Point(421, 34);
            lblTitulo_Login.Name = "lblTitulo_Login";
            lblTitulo_Login.Size = new Size(266, 37);
            lblTitulo_Login.TabIndex = 0;
            lblTitulo_Login.Text = "Aplicativo Farmácia";
            // 
            // lblUsuario_Login
            // 
            lblUsuario_Login.AutoSize = true;
            lblUsuario_Login.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsuario_Login.Location = new Point(468, 121);
            lblUsuario_Login.Name = "lblUsuario_Login";
            lblUsuario_Login.Size = new Size(87, 24);
            lblUsuario_Login.TabIndex = 1;
            lblUsuario_Login.Text = "Usuário";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(468, 162);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(163, 23);
            txtUsuario.TabIndex = 2;
            // 
            // lblSenha_Login
            // 
            lblSenha_Login.AutoSize = true;
            lblSenha_Login.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSenha_Login.Location = new Point(468, 217);
            lblSenha_Login.Name = "lblSenha_Login";
            lblSenha_Login.Size = new Size(74, 24);
            lblSenha_Login.TabIndex = 3;
            lblSenha_Login.Text = "Senha";
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(468, 260);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(163, 23);
            txtSenha.TabIndex = 4;
            // 
            // btnEntrar
            // 
            btnEntrar.Font = new Font("Arial Narrow", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEntrar.Location = new Point(455, 306);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(87, 39);
            btnEntrar.TabIndex = 5;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = true;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(91, 34);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(193, 151);
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(454, 361);
            label2.Name = "label2";
            label2.Size = new Size(197, 19);
            label2.TabIndex = 7;
            label2.Text = "Usuário Não Cadastrado";
            // 
            // btnPagina_Cadastro
            // 
            btnPagina_Cadastro.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPagina_Cadastro.Location = new Point(475, 401);
            btnPagina_Cadastro.Name = "btnPagina_Cadastro";
            btnPagina_Cadastro.Size = new Size(156, 37);
            btnPagina_Cadastro.TabIndex = 8;
            btnPagina_Cadastro.Text = "Cadastrar Usuário";
            btnPagina_Cadastro.UseVisualStyleBackColor = true;
            btnPagina_Cadastro.Click += btnPagina_Cadastro_Click;
            // 
            // btnSair
            // 
            btnSair.Font = new Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSair.Location = new Point(568, 307);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(83, 38);
            btnSair.TabIndex = 9;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = true;
            btnSair.Click += btnSair_Click;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSair);
            Controls.Add(btnPagina_Cadastro);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Controls.Add(btnEntrar);
            Controls.Add(txtSenha);
            Controls.Add(lblSenha_Login);
            Controls.Add(txtUsuario);
            Controls.Add(lblUsuario_Login);
            Controls.Add(lblTitulo_Login);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Página Login";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo_Login;
        private Label lblUsuario_Login;
        private TextBox txtUsuario;
        private Label lblSenha_Login;
        private TextBox txtSenha;
        private Button btnEntrar;
        private PictureBox pictureBox1;
        private Label label2;
        private Button btnPagina_Cadastro;
        private Button btnSair;
    }
}
