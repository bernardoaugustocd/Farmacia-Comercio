namespace Farmácia_comércio
{
    partial class frmCadastroProdutos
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
            label1 = new Label();
            lblCodigo_Cadastro = new Label();
            txtCodigo_Cadastro = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(254, 25);
            label1.Name = "label1";
            label1.Size = new Size(312, 37);
            label1.TabIndex = 0;
            label1.Text = "Cadastre o Produto";
            // 
            // lblCodigo_Cadastro
            // 
            lblCodigo_Cadastro.AutoSize = true;
            lblCodigo_Cadastro.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCodigo_Cadastro.Location = new Point(308, 92);
            lblCodigo_Cadastro.Name = "lblCodigo_Cadastro";
            lblCodigo_Cadastro.Size = new Size(201, 24);
            lblCodigo_Cadastro.TabIndex = 1;
            lblCodigo_Cadastro.Text = "Código do Produto";
            // 
            // txtCodigo_Cadastro
            // 
            txtCodigo_Cadastro.Location = new Point(308, 131);
            txtCodigo_Cadastro.Name = "txtCodigo_Cadastro";
            txtCodigo_Cadastro.Size = new Size(201, 23);
            txtCodigo_Cadastro.TabIndex = 2;
            // 
            // frmCadastroProdutos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtCodigo_Cadastro);
            Controls.Add(lblCodigo_Cadastro);
            Controls.Add(label1);
            Name = "frmCadastroProdutos";
            Text = "frmCadastroProdutos";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblCodigo_Cadastro;
        private TextBox txtCodigo_Cadastro;
    }
}