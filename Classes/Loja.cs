namespace ControleDeLoja
{
    public class Loja
    {
        private List<Produto> produtos = new List<Produto>();

        public int Quantidade
        {
            get { return produtos.Count; }
        }

        public void CadastrarProduto(Produto produto)
        {
            foreach (Produto p in produtos)
            {
                if (p.Codigo == produto.Codigo)
                {
                    throw new ArgumentException("Já existe um produto com o código " + produto.Codigo + ".");
                }
            }
            produtos.Add(produto);
        }

        public Produto BuscarPorCodigo(int codigo)
        {
            foreach (Produto p in produtos)
            {
                if (p.Codigo == codigo)
                {
                    return p;
                }
            }
            throw new ProdutoNaoEncontradoException(codigo);
        }

        public List<Produto> ListarProdutos()
        {
            return new List<Produto>(produtos);
        }

        public decimal CalcularTotalSemDesconto()
        {
            decimal total = 0;
            foreach (Produto p in produtos)
            {
                total += p.Preco;
            }
            return total;
        }

        public decimal CalcularTotalComDesconto()
        {
            decimal total = 0;
            foreach (Produto p in produtos)
            {
                total += p.CalcularPrecoFinal();
            }
            return total;
        }
    }
}
