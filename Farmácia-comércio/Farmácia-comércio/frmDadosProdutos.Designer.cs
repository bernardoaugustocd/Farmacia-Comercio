namespace Farmácia_comércio
{
    partial class frmDadosProdutos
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
            lblTitulo_Dados_Dos_Produtos = new Label();
            SuspendLayout();
            // 
            // lblTitulo_Dados_Dos_Produtos
            // 
            lblTitulo_Dados_Dos_Produtos.AutoSize = true;
            lblTitulo_Dados_Dos_Produtos.Font = new Font("Arial", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo_Dados_Dos_Produtos.Location = new Point(247, 36);
            lblTitulo_Dados_Dos_Produtos.Name = "lblTitulo_Dados_Dos_Produtos";
            lblTitulo_Dados_Dos_Produtos.Size = new Size(326, 37);
            lblTitulo_Dados_Dos_Produtos.TabIndex = 0;
            lblTitulo_Dados_Dos_Produtos.Text = "Dados dos Produtos";
            // 
            // frmDadosProdutos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblTitulo_Dados_Dos_Produtos);
            Name = "frmDadosProdutos";
            Text = "frmDadosProdutos";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo_Dados_Dos_Produtos;
    }
}