using System.Globalization;

namespace ControleDeLoja
{
    public partial class FormPrincipal : Form
    {
        private Loja loja = new Loja();

        public FormPrincipal(Usuario usuario)
        {
            InitializeComponent();
            CarregarLogo();
            lblUsuarioLogado.Text = "Usuário: " + usuario.Nome;

            ConfigurarTabela();
            cmbTipo.SelectedIndex = 0;
            CarregarExemplos();
            AtualizarTabela();
        }

        private void CarregarLogo()
        {
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);

            string caminho = Path.Combine(Application.StartupPath, "Imagens", "logo.png");
            if (File.Exists(caminho))
            {
                picLogo.Image = Image.FromFile(caminho);
            }
        }

        private void CarregarExemplos()
        {
            loja.CadastrarProduto(new Eletronico(1, "Fone Bluetooth", 199.90m, 12));
            loja.CadastrarProduto(new Roupa(2, "Camiseta Básica", 49.90m, "M"));
            loja.CadastrarProduto(new Acessorio(3, "Relógio de Pulso", 150.00m, "Aço"));
        }

        private void ConfigurarTabela()
        {
            dgvProdutos.Columns.Add("Codigo", "Código");
            dgvProdutos.Columns.Add("Nome", "Nome");
            dgvProdutos.Columns.Add("Categoria", "Categoria");
            dgvProdutos.Columns.Add("Detalhe", "Detalhe");
            dgvProdutos.Columns.Add("Preco", "Preço");
            dgvProdutos.Columns.Add("Desconto", "Desconto");
            dgvProdutos.Columns.Add("PrecoFinal", "Preço final");

            dgvProdutos.Columns["Codigo"].FillWeight = 55;
            dgvProdutos.Columns["Nome"].FillWeight = 150;
            dgvProdutos.Columns["Detalhe"].FillWeight = 140;
        }

        private void AtualizarTabela()
        {
            dgvProdutos.Rows.Clear();

            foreach (Produto p in loja.ListarProdutos())
            {
                dgvProdutos.Rows.Add(
                    p.Codigo,
                    p.Nome,
                    p.Categoria,
                    p.DetalheEspecifico,
                    "R$ " + p.Preco.ToString("N2"),
                    "R$ " + p.CalcularDesconto().ToString("N2"),
                    "R$ " + p.CalcularPrecoFinal().ToString("N2"));
            }

            grpProdutos.Text = "Produtos cadastrados (" + loja.Quantidade + ")";
            lblTotalSemDesconto.Text = "Total sem desconto: R$ " + loja.CalcularTotalSemDesconto().ToString("N2");
            lblTotalComDesconto.Text = "Total com desconto: R$ " + loja.CalcularTotalComDesconto().ToString("N2");
        }

        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTipo.SelectedIndex == 0)
            {
                lblEspecifico.Text = "Garantia (meses):";
            }
            else if (cmbTipo.SelectedIndex == 1)
            {
                lblEspecifico.Text = "Tamanho:";
            }
            else
            {
                lblEspecifico.Text = "Material:";
            }
            txtEspecifico.Clear();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            try
            {
                int codigo = LerInteiro(txtCodigo.Text, "Código");
                decimal preco = LerDecimal(txtPreco.Text, "Preço");
                Produto produto;

                if (cmbTipo.SelectedIndex == 0)
                {
                    int garantia = LerInteiro(txtEspecifico.Text, "Garantia");
                    produto = new Eletronico(codigo, txtNome.Text, preco, garantia);
                }
                else if (cmbTipo.SelectedIndex == 1)
                {
                    produto = new Roupa(codigo, txtNome.Text, preco, txtEspecifico.Text);
                }
                else
                {
                    produto = new Acessorio(codigo, txtNome.Text, preco, txtEspecifico.Text);
                }

                loja.CadastrarProduto(produto);
                AtualizarTabela();
                LimparCampos();
                MessageBox.Show("Produto cadastrado com sucesso!", "Cadastro",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Valor inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Erro no cadastro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            txtResultado.Clear();
            try
            {
                int codigo = LerInteiro(txtConsultaCodigo.Text, "Código");
                Produto produto = loja.BuscarPorCodigo(codigo);
                txtResultado.Text = produto.ExibirInformacoes();
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Valor inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ProdutoNaoEncontradoException ex)
            {
                MessageBox.Show(ex.Message, "Consulta", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            DialogResult resposta = MessageBox.Show("Deseja sair do sistema?", "Sair",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resposta == DialogResult.Yes)
            {
                Close();
            }
        }

        private void LimparCampos()
        {
            txtCodigo.Clear();
            txtNome.Clear();
            txtPreco.Clear();
            txtEspecifico.Clear();
            txtCodigo.Focus();
        }

        private static int LerInteiro(string texto, string campo)
        {
            int valor;
            if (!int.TryParse(texto.Trim(), out valor))
            {
                throw new FormatException("O campo " + campo + " deve ser um número inteiro.");
            }
            return valor;
        }

        private static decimal LerDecimal(string texto, string campo)
        {
            decimal valor;
            string ajustado = texto.Trim().Replace(",", ".");
            if (!decimal.TryParse(ajustado, NumberStyles.Number, CultureInfo.InvariantCulture, out valor))
            {
                throw new FormatException("O campo " + campo + " deve ser um número, por exemplo 49,90.");
            }
            return valor;
        }
    }
}
