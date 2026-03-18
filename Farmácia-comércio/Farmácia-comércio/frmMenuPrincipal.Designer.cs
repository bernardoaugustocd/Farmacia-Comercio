namespace Farmácia_comércio
{
    partial class frmMenuPrincipal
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
            lblTitulo_Menu_Principal = new Label();
            btnCadastro_Produtos = new Button();
            btnPagina_Dados_Produtos = new Button();
            btnTarefas_Produtos = new Button();
            SuspendLayout();
            // 
            // lblTitulo_Menu_Principal
            // 
            lblTitulo_Menu_Principal.AutoSize = true;
            lblTitulo_Menu_Principal.Font = new Font("Arial", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo_Menu_Principal.Location = new Point(261, 23);
            lblTitulo_Menu_Principal.Name = "lblTitulo_Menu_Principal";
            lblTitulo_Menu_Principal.Size = new Size(284, 44);
            lblTitulo_Menu_Principal.TabIndex = 0;
            lblTitulo_Menu_Principal.Text = "Menu Principal";
            // 
            // btnCadastro_Produtos
            // 
            btnCadastro_Produtos.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCadastro_Produtos.Location = new Point(279, 116);
            btnCadastro_Produtos.Name = "btnCadastro_Produtos";
            btnCadastro_Produtos.Size = new Size(251, 31);
            btnCadastro_Produtos.TabIndex = 1;
            btnCadastro_Produtos.Text = "Cadastro De Produtos";
            btnCadastro_Produtos.UseVisualStyleBackColor = true;
            btnCadastro_Produtos.Click += btnCadastro_Produtos_Click;
            // 
            // btnPagina_Dados_Produtos
            // 
            btnPagina_Dados_Produtos.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPagina_Dados_Produtos.Location = new Point(279, 187);
            btnPagina_Dados_Produtos.Name = "btnPagina_Dados_Produtos";
            btnPagina_Dados_Produtos.Size = new Size(251, 34);
            btnPagina_Dados_Produtos.TabIndex = 2;
            btnPagina_Dados_Produtos.Text = "Dados Produtos";
            btnPagina_Dados_Produtos.UseVisualStyleBackColor = true;
            btnPagina_Dados_Produtos.Click += btnPagina_Dados_Produtos_Click;
            // 
            // btnTarefas_Produtos
            // 
            btnTarefas_Produtos.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTarefas_Produtos.Location = new Point(279, 265);
            btnTarefas_Produtos.Name = "btnTarefas_Produtos";
            btnTarefas_Produtos.Size = new Size(251, 34);
            btnTarefas_Produtos.TabIndex = 3;
            btnTarefas_Produtos.Text = "Tarefas De Produtos";
            btnTarefas_Produtos.UseVisualStyleBackColor = true;
            // 
            // frmMenuPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnTarefas_Produtos);
            Controls.Add(btnPagina_Dados_Produtos);
            Controls.Add(btnCadastro_Produtos);
            Controls.Add(lblTitulo_Menu_Principal);
            Name = "frmMenuPrincipal";
            Text = "frmMenuPrincipal";
            FormClosed += frmMenuPrincipal_FormClosed;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo_Menu_Principal;
        private Button btnCadastro_Produtos;
        private Button btnPagina_Dados_Produtos;
        private Button btnTarefas_Produtos;
    }
}