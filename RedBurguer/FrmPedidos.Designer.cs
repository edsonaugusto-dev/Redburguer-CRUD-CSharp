namespace RedBurguer
{
    partial class FrmPedidos
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }
        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.labelTxtId = new System.Windows.Forms.Label();
            this.TxtId = new System.Windows.Forms.TextBox();
            this.labelTxtUsuarioId = new System.Windows.Forms.Label();
            this.TxtUsuarioId = new System.Windows.Forms.TextBox();
            this.labelTxtCliente = new System.Windows.Forms.Label();
            this.TxtCliente = new System.Windows.Forms.TextBox();
            this.labelComboStatus = new System.Windows.Forms.Label();
            this.ComboStatus = new System.Windows.Forms.ComboBox();
            this.labelTxtData = new System.Windows.Forms.Label();
            this.TxtData = new System.Windows.Forms.TextBox();
            this.labelTxtTotal = new System.Windows.Forms.Label();
            this.TxtTotal = new System.Windows.Forms.TextBox();
            this.labelTxtProdutos = new System.Windows.Forms.Label();
            this.TxtProdutos = new System.Windows.Forms.TextBox();
            this.labelTxtEndereco = new System.Windows.Forms.Label();
            this.TxtEndereco = new System.Windows.Forms.TextBox();
            this.DtgPedidos = new System.Windows.Forms.DataGridView();
            this.BtnAlterar = new System.Windows.Forms.Button();
            this.BtnLimpar = new System.Windows.Forms.Button();
            this.BtnExcluir = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.BtnInicio = new System.Windows.Forms.Button();
            this.BtnUsuarios = new System.Windows.Forms.Button();
            this.BtnEnderecos = new System.Windows.Forms.Button();
            this.BtnProdutos = new System.Windows.Forms.Button();
            this.BtnPedidos = new System.Windows.Forms.Button();
            this.BtnJSON = new System.Windows.Forms.Button();
            this.BtnSair = new System.Windows.Forms.Button();
            this.labelTitulo = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DtgPedidos)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.DtgPedidos);
            this.panel1.Controls.Add(this.BtnAlterar);
            this.panel1.Controls.Add(this.BtnLimpar);
            this.panel1.Controls.Add(this.BtnExcluir);
            this.panel1.Location = new System.Drawing.Point(288, 37);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1218, 714);
            this.panel1.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.labelTxtId);
            this.panel2.Controls.Add(this.TxtId);
            this.panel2.Controls.Add(this.labelTxtUsuarioId);
            this.panel2.Controls.Add(this.TxtUsuarioId);
            this.panel2.Controls.Add(this.labelTxtCliente);
            this.panel2.Controls.Add(this.TxtCliente);
            this.panel2.Controls.Add(this.labelComboStatus);
            this.panel2.Controls.Add(this.ComboStatus);
            this.panel2.Controls.Add(this.labelTxtData);
            this.panel2.Controls.Add(this.TxtData);
            this.panel2.Controls.Add(this.labelTxtTotal);
            this.panel2.Controls.Add(this.TxtTotal);
            this.panel2.Controls.Add(this.labelTxtProdutos);
            this.panel2.Controls.Add(this.TxtProdutos);
            this.panel2.Controls.Add(this.labelTxtEndereco);
            this.panel2.Controls.Add(this.TxtEndereco);
            this.panel2.Location = new System.Drawing.Point(19, 480);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1174, 220);
            this.panel2.TabIndex = 0;
            // 
            // labelTxtId
            // 
            this.labelTxtId.AutoSize = true;
            this.labelTxtId.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.labelTxtId.Location = new System.Drawing.Point(14, 12);
            this.labelTxtId.Name = "labelTxtId";
            this.labelTxtId.Size = new System.Drawing.Size(92, 24);
            this.labelTxtId.TabIndex = 0;
            this.labelTxtId.Text = "ID Pedido";
            // 
            // TxtId
            // 
            this.TxtId.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.TxtId.Location = new System.Drawing.Point(14, 37);
            this.TxtId.Name = "TxtId";
            this.TxtId.ReadOnly = true;
            this.TxtId.Size = new System.Drawing.Size(83, 28);
            this.TxtId.TabIndex = 1;
            // 
            // labelTxtUsuarioId
            // 
            this.labelTxtUsuarioId.AutoSize = true;
            this.labelTxtUsuarioId.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.labelTxtUsuarioId.Location = new System.Drawing.Point(110, 12);
            this.labelTxtUsuarioId.Name = "labelTxtUsuarioId";
            this.labelTxtUsuarioId.Size = new System.Drawing.Size(96, 24);
            this.labelTxtUsuarioId.TabIndex = 2;
            this.labelTxtUsuarioId.Text = "ID Usuário";
            // 
            // TxtUsuarioId
            // 
            this.TxtUsuarioId.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.TxtUsuarioId.Location = new System.Drawing.Point(110, 37);
            this.TxtUsuarioId.Name = "TxtUsuarioId";
            this.TxtUsuarioId.ReadOnly = true;
            this.TxtUsuarioId.Size = new System.Drawing.Size(98, 28);
            this.TxtUsuarioId.TabIndex = 3;
            // 
            // labelTxtCliente
            // 
            this.labelTxtCliente.AutoSize = true;
            this.labelTxtCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.labelTxtCliente.Location = new System.Drawing.Point(224, 12);
            this.labelTxtCliente.Name = "labelTxtCliente";
            this.labelTxtCliente.Size = new System.Drawing.Size(68, 24);
            this.labelTxtCliente.TabIndex = 4;
            this.labelTxtCliente.Text = "Cliente";
            // 
            // TxtCliente
            // 
            this.TxtCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.TxtCliente.Location = new System.Drawing.Point(224, 37);
            this.TxtCliente.Name = "TxtCliente";
            this.TxtCliente.ReadOnly = true;
            this.TxtCliente.Size = new System.Drawing.Size(220, 28);
            this.TxtCliente.TabIndex = 5;
            // 
            // labelComboStatus
            // 
            this.labelComboStatus.AutoSize = true;
            this.labelComboStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.labelComboStatus.Location = new System.Drawing.Point(459, 12);
            this.labelComboStatus.Name = "labelComboStatus";
            this.labelComboStatus.Size = new System.Drawing.Size(60, 24);
            this.labelComboStatus.TabIndex = 6;
            this.labelComboStatus.Text = "Status";
            // 
            // ComboStatus
            // 
            this.ComboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ComboStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.ComboStatus.Items.AddRange(new object[] {
            "Pendente",
            "Em preparo",
            "Enviado",
            "Entregue",
            "Cancelado"});
            this.ComboStatus.Location = new System.Drawing.Point(459, 37);
            this.ComboStatus.Name = "ComboStatus";
            this.ComboStatus.Size = new System.Drawing.Size(184, 30);
            this.ComboStatus.TabIndex = 7;
            // 
            // labelTxtData
            // 
            this.labelTxtData.AutoSize = true;
            this.labelTxtData.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.labelTxtData.Location = new System.Drawing.Point(660, 12);
            this.labelTxtData.Name = "labelTxtData";
            this.labelTxtData.Size = new System.Drawing.Size(102, 24);
            this.labelTxtData.TabIndex = 8;
            this.labelTxtData.Text = "Data (UTC)";
            // 
            // TxtData
            // 
            this.TxtData.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.TxtData.Location = new System.Drawing.Point(660, 37);
            this.TxtData.Name = "TxtData";
            this.TxtData.ReadOnly = true;
            this.TxtData.Size = new System.Drawing.Size(250, 28);
            this.TxtData.TabIndex = 9;
            // 
            // labelTxtTotal
            // 
            this.labelTxtTotal.AutoSize = true;
            this.labelTxtTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.labelTxtTotal.Location = new System.Drawing.Point(932, 12);
            this.labelTxtTotal.Name = "labelTxtTotal";
            this.labelTxtTotal.Size = new System.Drawing.Size(91, 24);
            this.labelTxtTotal.TabIndex = 10;
            this.labelTxtTotal.Text = "Total (R$)";
            // 
            // TxtTotal
            // 
            this.TxtTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.TxtTotal.Location = new System.Drawing.Point(932, 37);
            this.TxtTotal.Name = "TxtTotal";
            this.TxtTotal.ReadOnly = true;
            this.TxtTotal.Size = new System.Drawing.Size(214, 28);
            this.TxtTotal.TabIndex = 11;
            // 
            // labelTxtProdutos
            // 
            this.labelTxtProdutos.AutoSize = true;
            this.labelTxtProdutos.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.labelTxtProdutos.Location = new System.Drawing.Point(14, 104);
            this.labelTxtProdutos.Name = "labelTxtProdutos";
            this.labelTxtProdutos.Size = new System.Drawing.Size(185, 24);
            this.labelTxtProdutos.TabIndex = 12;
            this.labelTxtProdutos.Text = "Produtos comprados";
            // 
            // TxtProdutos
            // 
            this.TxtProdutos.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.TxtProdutos.Location = new System.Drawing.Point(14, 129);
            this.TxtProdutos.Multiline = true;
            this.TxtProdutos.Name = "TxtProdutos";
            this.TxtProdutos.ReadOnly = true;
            this.TxtProdutos.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.TxtProdutos.Size = new System.Drawing.Size(545, 65);
            this.TxtProdutos.TabIndex = 13;
            // 
            // labelTxtEndereco
            // 
            this.labelTxtEndereco.AutoSize = true;
            this.labelTxtEndereco.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.labelTxtEndereco.Location = new System.Drawing.Point(588, 104);
            this.labelTxtEndereco.Name = "labelTxtEndereco";
            this.labelTxtEndereco.Size = new System.Drawing.Size(190, 24);
            this.labelTxtEndereco.TabIndex = 14;
            this.labelTxtEndereco.Text = "Endereço de entrega";
            // 
            // TxtEndereco
            // 
            this.TxtEndereco.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.TxtEndereco.Location = new System.Drawing.Point(588, 129);
            this.TxtEndereco.Multiline = true;
            this.TxtEndereco.Name = "TxtEndereco";
            this.TxtEndereco.ReadOnly = true;
            this.TxtEndereco.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.TxtEndereco.Size = new System.Drawing.Size(558, 65);
            this.TxtEndereco.TabIndex = 15;
            // 
            // DtgPedidos
            // 
            this.DtgPedidos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.DtgPedidos.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.DtgPedidos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DtgPedidos.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.DtgPedidos.Location = new System.Drawing.Point(19, 38);
            this.DtgPedidos.Name = "DtgPedidos";
            this.DtgPedidos.RowHeadersWidth = 51;
            this.DtgPedidos.Size = new System.Drawing.Size(869, 420);
            this.DtgPedidos.TabIndex = 1;
            this.DtgPedidos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DtgPedidos_CellClick);
            // 
            // BtnAlterar
            // 
            this.BtnAlterar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(11)))), ((int)(((byte)(32)))));
            this.BtnAlterar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnAlterar.FlatAppearance.BorderSize = 0;
            this.BtnAlterar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnAlterar.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold);
            this.BtnAlterar.ForeColor = System.Drawing.Color.White;
            this.BtnAlterar.Location = new System.Drawing.Point(960, 38);
            this.BtnAlterar.Name = "BtnAlterar";
            this.BtnAlterar.Size = new System.Drawing.Size(196, 58);
            this.BtnAlterar.TabIndex = 2;
            this.BtnAlterar.Text = "Alterar";
            this.BtnAlterar.UseVisualStyleBackColor = false;
            this.BtnAlterar.Click += new System.EventHandler(this.BtnAlterar_Click);
            // 
            // BtnLimpar
            // 
            this.BtnLimpar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(11)))), ((int)(((byte)(32)))));
            this.BtnLimpar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnLimpar.FlatAppearance.BorderSize = 0;
            this.BtnLimpar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnLimpar.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold);
            this.BtnLimpar.ForeColor = System.Drawing.Color.White;
            this.BtnLimpar.Location = new System.Drawing.Point(960, 122);
            this.BtnLimpar.Name = "BtnLimpar";
            this.BtnLimpar.Size = new System.Drawing.Size(196, 58);
            this.BtnLimpar.TabIndex = 3;
            this.BtnLimpar.Text = "Limpar";
            this.BtnLimpar.UseVisualStyleBackColor = false;
            this.BtnLimpar.Click += new System.EventHandler(this.BtnLimpar_Click);
            // 
            // BtnExcluir
            // 
            this.BtnExcluir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(11)))), ((int)(((byte)(32)))));
            this.BtnExcluir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnExcluir.FlatAppearance.BorderSize = 0;
            this.BtnExcluir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnExcluir.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold);
            this.BtnExcluir.ForeColor = System.Drawing.Color.White;
            this.BtnExcluir.Location = new System.Drawing.Point(960, 206);
            this.BtnExcluir.Name = "BtnExcluir";
            this.BtnExcluir.Size = new System.Drawing.Size(196, 58);
            this.BtnExcluir.TabIndex = 4;
            this.BtnExcluir.Text = "Excluir";
            this.BtnExcluir.UseVisualStyleBackColor = false;
            this.BtnExcluir.Click += new System.EventHandler(this.BtnExcluir_Click);
            // 
            // panel3
            // 
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.panel3.BackColor = System.Drawing.Color.Gainsboro;
            this.panel3.Controls.Add(this.pictureBox1);
            this.panel3.Controls.Add(this.BtnInicio);
            this.panel3.Controls.Add(this.BtnUsuarios);
            this.panel3.Controls.Add(this.BtnEnderecos);
            this.panel3.Controls.Add(this.BtnProdutos);
            this.panel3.Controls.Add(this.BtnPedidos);
            this.panel3.Controls.Add(this.BtnJSON);
            this.panel3.Controls.Add(this.BtnSair);
            this.panel3.Location = new System.Drawing.Point(-3, -2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(266, 968);
            this.panel3.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::RedBurguer.Properties.Resources.logo;
            this.pictureBox1.Location = new System.Drawing.Point(15, 39);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(230, 73);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // BtnInicio
            // 
            this.BtnInicio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(11)))), ((int)(((byte)(32)))));
            this.BtnInicio.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnInicio.FlatAppearance.BorderSize = 0;
            this.BtnInicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnInicio.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold);
            this.BtnInicio.ForeColor = System.Drawing.Color.White;
            this.BtnInicio.Location = new System.Drawing.Point(35, 150);
            this.BtnInicio.Name = "BtnInicio";
            this.BtnInicio.Size = new System.Drawing.Size(192, 47);
            this.BtnInicio.TabIndex = 1;
            this.BtnInicio.Text = "Início";
            this.BtnInicio.UseVisualStyleBackColor = false;
            this.BtnInicio.Click += new System.EventHandler(this.BtnInicio_Click);
            // 
            // BtnUsuarios
            // 
            this.BtnUsuarios.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(11)))), ((int)(((byte)(32)))));
            this.BtnUsuarios.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnUsuarios.FlatAppearance.BorderSize = 0;
            this.BtnUsuarios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnUsuarios.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold);
            this.BtnUsuarios.ForeColor = System.Drawing.Color.White;
            this.BtnUsuarios.Location = new System.Drawing.Point(35, 215);
            this.BtnUsuarios.Name = "BtnUsuarios";
            this.BtnUsuarios.Size = new System.Drawing.Size(192, 47);
            this.BtnUsuarios.TabIndex = 2;
            this.BtnUsuarios.Text = "Usuários";
            this.BtnUsuarios.UseVisualStyleBackColor = false;
            this.BtnUsuarios.Click += new System.EventHandler(this.BtnUsuarios_Click);
            // 
            // BtnEnderecos
            // 
            this.BtnEnderecos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(11)))), ((int)(((byte)(32)))));
            this.BtnEnderecos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnEnderecos.FlatAppearance.BorderSize = 0;
            this.BtnEnderecos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnEnderecos.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold);
            this.BtnEnderecos.ForeColor = System.Drawing.Color.White;
            this.BtnEnderecos.Location = new System.Drawing.Point(35, 280);
            this.BtnEnderecos.Name = "BtnEnderecos";
            this.BtnEnderecos.Size = new System.Drawing.Size(192, 47);
            this.BtnEnderecos.TabIndex = 3;
            this.BtnEnderecos.Text = "Endereços";
            this.BtnEnderecos.UseVisualStyleBackColor = false;
            this.BtnEnderecos.Click += new System.EventHandler(this.BtnEnderecos_Click);
            // 
            // BtnProdutos
            // 
            this.BtnProdutos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(11)))), ((int)(((byte)(32)))));
            this.BtnProdutos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnProdutos.FlatAppearance.BorderSize = 0;
            this.BtnProdutos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnProdutos.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold);
            this.BtnProdutos.ForeColor = System.Drawing.Color.White;
            this.BtnProdutos.Location = new System.Drawing.Point(35, 345);
            this.BtnProdutos.Name = "BtnProdutos";
            this.BtnProdutos.Size = new System.Drawing.Size(192, 47);
            this.BtnProdutos.TabIndex = 4;
            this.BtnProdutos.Text = "Produtos";
            this.BtnProdutos.UseVisualStyleBackColor = false;
            this.BtnProdutos.Click += new System.EventHandler(this.BtnProdutos_Click);
            // 
            // BtnPedidos
            // 
            this.BtnPedidos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(11)))), ((int)(((byte)(32)))));
            this.BtnPedidos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnPedidos.FlatAppearance.BorderSize = 0;
            this.BtnPedidos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnPedidos.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold);
            this.BtnPedidos.ForeColor = System.Drawing.Color.White;
            this.BtnPedidos.Location = new System.Drawing.Point(35, 410);
            this.BtnPedidos.Name = "BtnPedidos";
            this.BtnPedidos.Size = new System.Drawing.Size(192, 47);
            this.BtnPedidos.TabIndex = 5;
            this.BtnPedidos.Text = "Pedidos";
            this.BtnPedidos.UseVisualStyleBackColor = false;
            this.BtnPedidos.Click += new System.EventHandler(this.BtnPedidos_Click);
            // 
            // BtnJSON
            // 
            this.BtnJSON.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(11)))), ((int)(((byte)(32)))));
            this.BtnJSON.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnJSON.FlatAppearance.BorderSize = 0;
            this.BtnJSON.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnJSON.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold);
            this.BtnJSON.ForeColor = System.Drawing.Color.White;
            this.BtnJSON.Location = new System.Drawing.Point(35, 475);
            this.BtnJSON.Name = "BtnJSON";
            this.BtnJSON.Size = new System.Drawing.Size(192, 47);
            this.BtnJSON.TabIndex = 6;
            this.BtnJSON.Text = "Importar JSON";
            this.BtnJSON.UseVisualStyleBackColor = false;
            this.BtnJSON.Click += new System.EventHandler(this.BtnJSON_Click);
            // 
            // BtnSair
            // 
            this.BtnSair.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.BtnSair.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnSair.FlatAppearance.BorderSize = 0;
            this.BtnSair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSair.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold);
            this.BtnSair.ForeColor = System.Drawing.Color.White;
            this.BtnSair.Location = new System.Drawing.Point(35, 675);
            this.BtnSair.Name = "BtnSair";
            this.BtnSair.Size = new System.Drawing.Size(192, 64);
            this.BtnSair.TabIndex = 7;
            this.BtnSair.Text = "Sair";
            this.BtnSair.UseVisualStyleBackColor = false;
            this.BtnSair.Click += new System.EventHandler(this.BtnSair_Click);
            // 
            // labelTitulo
            // 
            this.labelTitulo.AutoSize = true;
            this.labelTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 34.2F, System.Drawing.FontStyle.Bold);
            this.labelTitulo.Location = new System.Drawing.Point(364, -2);
            this.labelTitulo.Name = "labelTitulo";
            this.labelTitulo.Size = new System.Drawing.Size(291, 65);
            this.labelTitulo.TabIndex = 2;
            this.labelTitulo.Text = "PEDIDOS";
            // 
            // FrmPedidos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1518, 763);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.labelTitulo);
            this.Name = "FrmPedidos";
            this.Text = "RedBurguer - PEDIDOS";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmPedidos_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DtgPedidos)).EndInit();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DataGridView DtgPedidos;
        private System.Windows.Forms.Label labelTitulo;
        private System.Windows.Forms.Button BtnInicio;
        private System.Windows.Forms.Button BtnUsuarios;
        private System.Windows.Forms.Button BtnEnderecos;
        private System.Windows.Forms.Button BtnProdutos;
        private System.Windows.Forms.Button BtnPedidos;
        private System.Windows.Forms.Button BtnJSON;
        private System.Windows.Forms.Button BtnSair;
        private System.Windows.Forms.Button BtnAlterar;
        private System.Windows.Forms.Button BtnLimpar;
        private System.Windows.Forms.Button BtnExcluir;
        private System.Windows.Forms.TextBox TxtId;
        private System.Windows.Forms.TextBox TxtUsuarioId;
        private System.Windows.Forms.TextBox TxtCliente;
        private System.Windows.Forms.ComboBox ComboStatus;
        private System.Windows.Forms.TextBox TxtData;
        private System.Windows.Forms.TextBox TxtTotal;
        private System.Windows.Forms.TextBox TxtProdutos;
        private System.Windows.Forms.TextBox TxtEndereco;
        private System.Windows.Forms.Label labelTxtId;
        private System.Windows.Forms.Label labelTxtUsuarioId;
        private System.Windows.Forms.Label labelTxtCliente;
        private System.Windows.Forms.Label labelComboStatus;
        private System.Windows.Forms.Label labelTxtData;
        private System.Windows.Forms.Label labelTxtTotal;
        private System.Windows.Forms.Label labelTxtProdutos;
        private System.Windows.Forms.Label labelTxtEndereco;
    }
}
