namespace ControleDeLoja
{
    partial class FormPrincipal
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
            pnlTopo = new Panel();
            picLogo = new PictureBox();
            lblUsuarioLogado = new Label();
            btnSair = new Button();
            grpCadastro = new GroupBox();
            btnLimpar = new Button();
            btnCadastrar = new Button();
            txtEspecifico = new TextBox();
            lblEspecifico = new Label();
            txtPreco = new TextBox();
            lblPreco = new Label();
            txtNome = new TextBox();
            lblNome = new Label();
            txtCodigo = new TextBox();
            lblCodigo = new Label();
            cmbTipo = new ComboBox();
            lblTipo = new Label();
            grpConsulta = new GroupBox();
            txtResultado = new TextBox();
            btnConsultar = new Button();
            txtConsultaCodigo = new TextBox();
            lblConsultaCodigo = new Label();
            grpProdutos = new GroupBox();
            lblTotalComDesconto = new Label();
            lblTotalSemDesconto = new Label();
            dgvProdutos = new DataGridView();
            pnlTopo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            grpCadastro.SuspendLayout();
            grpConsulta.SuspendLayout();
            grpProdutos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).BeginInit();
            SuspendLayout();
            // 
            // pnlTopo
            // 
            pnlTopo.BackColor = Color.White;
            pnlTopo.Controls.Add(btnSair);
            pnlTopo.Controls.Add(lblUsuarioLogado);
            pnlTopo.Controls.Add(picLogo);
            pnlTopo.Dock = DockStyle.Top;
            pnlTopo.Location = new Point(0, 0);
            pnlTopo.Name = "pnlTopo";
            pnlTopo.Size = new Size(1020, 70);
            pnlTopo.TabIndex = 3;
            // 
            // picLogo
            // 
            picLogo.Location = new Point(12, 9);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(181, 52);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // lblUsuarioLogado
            // 
            lblUsuarioLogado.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUsuarioLogado.ForeColor = Color.FromArgb(11, 31, 68);
            lblUsuarioLogado.Location = new Point(660, 27);
            lblUsuarioLogado.Name = "lblUsuarioLogado";
            lblUsuarioLogado.Size = new Size(250, 15);
            lblUsuarioLogado.TabIndex = 1;
            lblUsuarioLogado.Text = "Usuário:";
            lblUsuarioLogado.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnSair
            // 
            btnSair.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSair.BackColor = Color.White;
            btnSair.Cursor = Cursors.Hand;
            btnSair.FlatAppearance.BorderColor = Color.FromArgb(200, 205, 215);
            btnSair.FlatStyle = FlatStyle.Flat;
            btnSair.ForeColor = Color.FromArgb(11, 31, 68);
            btnSair.Location = new Point(923, 20);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(85, 30);
            btnSair.TabIndex = 2;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;
            btnSair.Click += btnSair_Click;
            // 
            // grpCadastro
            // 
            grpCadastro.Controls.Add(btnLimpar);
            grpCadastro.Controls.Add(btnCadastrar);
            grpCadastro.Controls.Add(txtEspecifico);
            grpCadastro.Controls.Add(lblEspecifico);
            grpCadastro.Controls.Add(txtPreco);
            grpCadastro.Controls.Add(lblPreco);
            grpCadastro.Controls.Add(txtNome);
            grpCadastro.Controls.Add(lblNome);
            grpCadastro.Controls.Add(txtCodigo);
            grpCadastro.Controls.Add(lblCodigo);
            grpCadastro.Controls.Add(cmbTipo);
            grpCadastro.Controls.Add(lblTipo);
            grpCadastro.Location = new Point(12, 82);
            grpCadastro.Name = "grpCadastro";
            grpCadastro.Size = new Size(340, 265);
            grpCadastro.TabIndex = 0;
            grpCadastro.TabStop = false;
            grpCadastro.Text = "Cadastro de produto";
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(15, 32);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(33, 15);
            lblTipo.TabIndex = 0;
            lblTipo.Text = "Tipo:";
            // 
            // cmbTipo
            // 
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Items.AddRange(new object[] { "Eletrônico", "Roupa", "Acessório" });
            cmbTipo.Location = new Point(130, 28);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(190, 23);
            cmbTipo.TabIndex = 1;
            cmbTipo.SelectedIndexChanged += cmbTipo_SelectedIndexChanged;
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(15, 67);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(49, 15);
            lblCodigo.TabIndex = 2;
            lblCodigo.Text = "Código:";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(130, 63);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(190, 23);
            txtCodigo.TabIndex = 3;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(15, 102);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(43, 15);
            lblNome.TabIndex = 4;
            lblNome.Text = "Nome:";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(130, 98);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(190, 23);
            txtNome.TabIndex = 5;
            // 
            // lblPreco
            // 
            lblPreco.AutoSize = true;
            lblPreco.Location = new Point(15, 137);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(40, 15);
            lblPreco.TabIndex = 6;
            lblPreco.Text = "Preço:";
            // 
            // txtPreco
            // 
            txtPreco.Location = new Point(130, 133);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(190, 23);
            txtPreco.TabIndex = 7;
            // 
            // lblEspecifico
            // 
            lblEspecifico.AutoSize = true;
            lblEspecifico.Location = new Point(15, 172);
            lblEspecifico.Name = "lblEspecifico";
            lblEspecifico.Size = new Size(103, 15);
            lblEspecifico.TabIndex = 8;
            lblEspecifico.Text = "Garantia (meses):";
            // 
            // txtEspecifico
            // 
            txtEspecifico.Location = new Point(130, 168);
            txtEspecifico.Name = "txtEspecifico";
            txtEspecifico.Size = new Size(190, 23);
            txtEspecifico.TabIndex = 9;
            // 
            // btnCadastrar
            // 
            btnCadastrar.BackColor = Color.FromArgb(10, 102, 255);
            btnCadastrar.FlatAppearance.BorderSize = 0;
            btnCadastrar.FlatStyle = FlatStyle.Flat;
            btnCadastrar.ForeColor = Color.White;
            btnCadastrar.Location = new Point(130, 210);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(92, 32);
            btnCadastrar.TabIndex = 10;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = false;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(228, 210);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(92, 32);
            btnLimpar.TabIndex = 11;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // grpConsulta
            // 
            grpConsulta.Controls.Add(txtResultado);
            grpConsulta.Controls.Add(btnConsultar);
            grpConsulta.Controls.Add(txtConsultaCodigo);
            grpConsulta.Controls.Add(lblConsultaCodigo);
            grpConsulta.Location = new Point(12, 357);
            grpConsulta.Name = "grpConsulta";
            grpConsulta.Size = new Size(340, 262);
            grpConsulta.TabIndex = 1;
            grpConsulta.TabStop = false;
            grpConsulta.Text = "Consultar produto";
            // 
            // lblConsultaCodigo
            // 
            lblConsultaCodigo.AutoSize = true;
            lblConsultaCodigo.Location = new Point(15, 32);
            lblConsultaCodigo.Name = "lblConsultaCodigo";
            lblConsultaCodigo.Size = new Size(49, 15);
            lblConsultaCodigo.TabIndex = 0;
            lblConsultaCodigo.Text = "Código:";
            // 
            // txtConsultaCodigo
            // 
            txtConsultaCodigo.Location = new Point(130, 28);
            txtConsultaCodigo.Name = "txtConsultaCodigo";
            txtConsultaCodigo.Size = new Size(92, 23);
            txtConsultaCodigo.TabIndex = 1;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(228, 26);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(92, 27);
            btnConsultar.TabIndex = 2;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // txtResultado
            // 
            txtResultado.Location = new Point(15, 65);
            txtResultado.Multiline = true;
            txtResultado.Name = "txtResultado";
            txtResultado.ReadOnly = true;
            txtResultado.Size = new Size(305, 180);
            txtResultado.TabIndex = 3;
            // 
            // grpProdutos
            // 
            grpProdutos.Controls.Add(lblTotalComDesconto);
            grpProdutos.Controls.Add(lblTotalSemDesconto);
            grpProdutos.Controls.Add(dgvProdutos);
            grpProdutos.Location = new Point(364, 82);
            grpProdutos.Name = "grpProdutos";
            grpProdutos.Size = new Size(644, 537);
            grpProdutos.TabIndex = 2;
            grpProdutos.TabStop = false;
            grpProdutos.Text = "Produtos cadastrados";
            // 
            // dgvProdutos
            // 
            dgvProdutos.AllowUserToAddRows = false;
            dgvProdutos.AllowUserToDeleteRows = false;
            dgvProdutos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProdutos.BackgroundColor = SystemColors.Window;
            dgvProdutos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProdutos.Location = new Point(15, 28);
            dgvProdutos.MultiSelect = false;
            dgvProdutos.Name = "dgvProdutos";
            dgvProdutos.ReadOnly = true;
            dgvProdutos.RowHeadersVisible = false;
            dgvProdutos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProdutos.Size = new Size(614, 440);
            dgvProdutos.TabIndex = 0;
            // 
            // lblTotalSemDesconto
            // 
            lblTotalSemDesconto.AutoSize = true;
            lblTotalSemDesconto.Location = new Point(15, 482);
            lblTotalSemDesconto.Name = "lblTotalSemDesconto";
            lblTotalSemDesconto.Size = new Size(160, 15);
            lblTotalSemDesconto.TabIndex = 1;
            lblTotalSemDesconto.Text = "Total sem desconto: R$ 0,00";
            // 
            // lblTotalComDesconto
            // 
            lblTotalComDesconto.AutoSize = true;
            lblTotalComDesconto.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotalComDesconto.Location = new Point(15, 506);
            lblTotalComDesconto.Name = "lblTotalComDesconto";
            lblTotalComDesconto.Size = new Size(170, 15);
            lblTotalComDesconto.TabIndex = 2;
            lblTotalComDesconto.Text = "Total com desconto: R$ 0,00";
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1020, 631);
            Controls.Add(grpProdutos);
            Controls.Add(grpConsulta);
            Controls.Add(grpCadastro);
            Controls.Add(pnlTopo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StockPro - Controle de Loja";
            pnlTopo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            grpCadastro.ResumeLayout(false);
            grpCadastro.PerformLayout();
            grpConsulta.ResumeLayout(false);
            grpConsulta.PerformLayout();
            grpProdutos.ResumeLayout(false);
            grpProdutos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTopo;
        private PictureBox picLogo;
        private Label lblUsuarioLogado;
        private Button btnSair;
        private GroupBox grpCadastro;
        private Label lblTipo;
        private ComboBox cmbTipo;
        private Label lblCodigo;
        private TextBox txtCodigo;
        private Label lblNome;
        private TextBox txtNome;
        private Label lblPreco;
        private TextBox txtPreco;
        private Label lblEspecifico;
        private TextBox txtEspecifico;
        private Button btnCadastrar;
        private Button btnLimpar;
        private GroupBox grpConsulta;
        private Label lblConsultaCodigo;
        private TextBox txtConsultaCodigo;
        private Button btnConsultar;
        private TextBox txtResultado;
        private GroupBox grpProdutos;
        private DataGridView dgvProdutos;
        private Label lblTotalSemDesconto;
        private Label lblTotalComDesconto;
    }
}
