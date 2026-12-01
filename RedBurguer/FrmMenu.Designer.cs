namespace RedBurguer
{
    partial class FrmMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMenu));
            this.BtnUsuarios = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.BtnSair = new System.Windows.Forms.Button();
            this.BtnJSON = new System.Windows.Forms.Button();
            this.BtnPedidos = new System.Windows.Forms.Button();
            this.BtnProdutos = new System.Windows.Forms.Button();
            this.BtnEnderecos = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // BtnUsuarios
            // 
            this.BtnUsuarios.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(11)))), ((int)(((byte)(32)))));
            this.BtnUsuarios.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnUsuarios.FlatAppearance.BorderSize = 0;
            this.BtnUsuarios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnUsuarios.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnUsuarios.ForeColor = System.Drawing.Color.White;
            this.BtnUsuarios.Location = new System.Drawing.Point(34, 135);
            this.BtnUsuarios.Name = "BtnUsuarios";
            this.BtnUsuarios.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.BtnUsuarios.Size = new System.Drawing.Size(282, 94);
            this.BtnUsuarios.TabIndex = 3;
            this.BtnUsuarios.Text = "Usuários";
            this.BtnUsuarios.UseVisualStyleBackColor = false;
            this.BtnUsuarios.Click += new System.EventHandler(this.BtnUsuarios_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(205, 36);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(544, 36);
            this.label3.TabIndex = 9;
            this.label3.Text = "Bem vindo ao sistema, administrador!";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = global::RedBurguer.Properties.Resources.logo;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pictureBox1.ErrorImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.ErrorImage")));
            this.pictureBox1.Image = global::RedBurguer.Properties.Resources.logo;
            this.pictureBox1.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.InitialImage")));
            this.pictureBox1.Location = new System.Drawing.Point(341, 23);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(349, 121);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.BtnSair);
            this.panel1.Controls.Add(this.BtnJSON);
            this.panel1.Controls.Add(this.BtnPedidos);
            this.panel1.Controls.Add(this.BtnProdutos);
            this.panel1.Controls.Add(this.BtnEnderecos);
            this.panel1.Controls.Add(this.BtnUsuarios);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Location = new System.Drawing.Point(35, 187);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(966, 397);
            this.panel1.TabIndex = 11;
            // 
            // BtnSair
            // 
            this.BtnSair.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.BtnSair.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnSair.FlatAppearance.BorderSize = 0;
            this.BtnSair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSair.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnSair.ForeColor = System.Drawing.Color.White;
            this.BtnSair.Location = new System.Drawing.Point(648, 276);
            this.BtnSair.Name = "BtnSair";
            this.BtnSair.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.BtnSair.Size = new System.Drawing.Size(282, 94);
            this.BtnSair.TabIndex = 14;
            this.BtnSair.Text = "Sair";
            this.BtnSair.UseVisualStyleBackColor = false;
            this.BtnSair.Click += new System.EventHandler(this.BtnSair_Click);
            // 
            // BtnJSON
            // 
            this.BtnJSON.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(11)))), ((int)(((byte)(32)))));
            this.BtnJSON.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnJSON.FlatAppearance.BorderSize = 0;
            this.BtnJSON.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnJSON.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnJSON.ForeColor = System.Drawing.Color.White;
            this.BtnJSON.Location = new System.Drawing.Point(340, 276);
            this.BtnJSON.Name = "BtnJSON";
            this.BtnJSON.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.BtnJSON.Size = new System.Drawing.Size(282, 94);
            this.BtnJSON.TabIndex = 13;
            this.BtnJSON.Text = "Importar Pedidos (JSON)";
            this.BtnJSON.UseVisualStyleBackColor = false;
            this.BtnJSON.Click += new System.EventHandler(this.BtnJSON_Click);
            // 
            // BtnPedidos
            // 
            this.BtnPedidos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(11)))), ((int)(((byte)(32)))));
            this.BtnPedidos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnPedidos.FlatAppearance.BorderSize = 0;
            this.BtnPedidos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnPedidos.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnPedidos.ForeColor = System.Drawing.Color.White;
            this.BtnPedidos.Location = new System.Drawing.Point(34, 276);
            this.BtnPedidos.Name = "BtnPedidos";
            this.BtnPedidos.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.BtnPedidos.Size = new System.Drawing.Size(282, 94);
            this.BtnPedidos.TabIndex = 12;
            this.BtnPedidos.Text = "Pedidos";
            this.BtnPedidos.UseVisualStyleBackColor = false;
            this.BtnPedidos.Click += new System.EventHandler(this.BtnPedidos_Click);
            // 
            // BtnProdutos
            // 
            this.BtnProdutos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(11)))), ((int)(((byte)(32)))));
            this.BtnProdutos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnProdutos.FlatAppearance.BorderSize = 0;
            this.BtnProdutos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnProdutos.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnProdutos.ForeColor = System.Drawing.Color.White;
            this.BtnProdutos.Location = new System.Drawing.Point(648, 135);
            this.BtnProdutos.Name = "BtnProdutos";
            this.BtnProdutos.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.BtnProdutos.Size = new System.Drawing.Size(282, 94);
            this.BtnProdutos.TabIndex = 11;
            this.BtnProdutos.Text = "Produtos";
            this.BtnProdutos.UseVisualStyleBackColor = false;
            this.BtnProdutos.Click += new System.EventHandler(this.BtnProdutos_Click);
            // 
            // BtnEnderecos
            // 
            this.BtnEnderecos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(11)))), ((int)(((byte)(32)))));
            this.BtnEnderecos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnEnderecos.FlatAppearance.BorderSize = 0;
            this.BtnEnderecos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnEnderecos.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnEnderecos.ForeColor = System.Drawing.Color.White;
            this.BtnEnderecos.Location = new System.Drawing.Point(340, 135);
            this.BtnEnderecos.Name = "BtnEnderecos";
            this.BtnEnderecos.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.BtnEnderecos.Size = new System.Drawing.Size(282, 94);
            this.BtnEnderecos.TabIndex = 10;
            this.BtnEnderecos.Text = "Endereços";
            this.BtnEnderecos.UseVisualStyleBackColor = false;
            this.BtnEnderecos.Click += new System.EventHandler(this.BtnEnderecos_Click);
            // 
            // panel2
            // 
            this.panel2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Controls.Add(this.panel1);
            this.panel2.Location = new System.Drawing.Point(114, 35);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1030, 605);
            this.panel2.TabIndex = 12;
            // 
            // FrmMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1262, 673);
            this.Controls.Add(this.panel2);
            this.Name = "FrmMenu";
            this.Text = "FrmMenu";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button BtnUsuarios;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button BtnSair;
        private System.Windows.Forms.Button BtnJSON;
        private System.Windows.Forms.Button BtnPedidos;
        private System.Windows.Forms.Button BtnProdutos;
        private System.Windows.Forms.Button BtnEnderecos;
        private System.Windows.Forms.Panel panel2;
    }
}