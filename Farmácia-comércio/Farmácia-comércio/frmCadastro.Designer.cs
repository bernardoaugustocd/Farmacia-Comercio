namespace Farmácia_comércio
{
    partial class frmCadastro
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
            lblTitulo_Cadastro = new Label();
            lblCadastro_Usuario = new Label();
            txtCadastro_Usuario = new TextBox();
            lblCadastro_Senha = new Label();
            textBox1 = new TextBox();
            btnConfirmar_Cadastro = new Button();
            SuspendLayout();
            // 
            // lblTitulo_Cadastro
            // 
            lblTitulo_Cadastro.AutoSize = true;
            lblTitulo_Cadastro.Font = new Font("Arial", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo_Cadastro.Location = new Point(216, 32);
            lblTitulo_Cadastro.Name = "lblTitulo_Cadastro";
            lblTitulo_Cadastro.Size = new Size(361, 32);
            lblTitulo_Cadastro.TabIndex = 0;
            lblTitulo_Cadastro.Text = "Cadastro de Novo Usuário";
            // 
            // lblCadastro_Usuario
            // 
            lblCadastro_Usuario.AutoSize = true;
            lblCadastro_Usuario.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCadastro_Usuario.Location = new Point(284, 100);
            lblCadastro_Usuario.Name = "lblCadastro_Usuario";
            lblCadastro_Usuario.Size = new Size(221, 19);
            lblCadastro_Usuario.TabIndex = 1;
            lblCadastro_Usuario.Text = "Escolha o Nome de Usuário";
            // 
            // txtCadastro_Usuario
            // 
            txtCadastro_Usuario.Location = new Point(284, 145);
            txtCadastro_Usuario.Name = "txtCadastro_Usuario";
            txtCadastro_Usuario.Size = new Size(221, 23);
            txtCadastro_Usuario.TabIndex = 2;
            // 
            // lblCadastro_Senha
            // 
            lblCadastro_Senha.AutoSize = true;
            lblCadastro_Senha.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCadastro_Senha.Location = new Point(326, 206);
            lblCadastro_Senha.Name = "lblCadastro_Senha";
            lblCadastro_Senha.Size = new Size(137, 19);
            lblCadastro_Senha.TabIndex = 3;
            lblCadastro_Senha.Text = "Escolha a Senha";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(284, 238);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(221, 23);
            textBox1.TabIndex = 4;
            // 
            // btnConfirmar_Cadastro
            // 
            btnConfirmar_Cadastro.Font = new Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConfirmar_Cadastro.Location = new Point(271, 288);
            btnConfirmar_Cadastro.Name = "btnConfirmar_Cadastro";
            btnConfirmar_Cadastro.Size = new Size(246, 39);
            btnConfirmar_Cadastro.TabIndex = 5;
            btnConfirmar_Cadastro.Text = "Confirmar Cadastro";
            btnConfirmar_Cadastro.UseVisualStyleBackColor = true;
            btnConfirmar_Cadastro.Click += btnConfirmar_Cadastro_Click;
            // 
            // frmCadastro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnConfirmar_Cadastro);
            Controls.Add(textBox1);
            Controls.Add(lblCadastro_Senha);
            Controls.Add(txtCadastro_Usuario);
            Controls.Add(lblCadastro_Usuario);
            Controls.Add(lblTitulo_Cadastro);
            Name = "frmCadastro";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Página de Cadastro";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo_Cadastro;
        private Label lblCadastro_Usuario;
        private TextBox txtCadastro_Usuario;
        private Label lblCadastro_Senha;
        private TextBox textBox1;
        private Button btnConfirmar_Cadastro;
    }
}