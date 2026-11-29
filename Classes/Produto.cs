namespace ControleDeLoja
{
    public abstract class Produto : IDescontavel
    {
        public int Codigo { get; private set; }
        public string Nome { get; private set; }
        public decimal Preco { get; private set; }

        protected Produto(int codigo, string nome, decimal preco)
        {
            if (codigo <= 0)
            {
                throw new ArgumentException("O código deve ser maior que zero.");
            }
            if (string.IsNullOrWhiteSpace(nome))
            {
                throw new ArgumentException("O nome do produto não pode ficar vazio.");
            }
            if (preco <= 0)
            {
                throw new ArgumentException("O preço deve ser maior que zero.");
            }

            Codigo = codigo;
            Nome = nome.Trim();
            Preco = preco;
        }

        public abstract string Categoria { get; }
        public abstract string DetalheEspecifico { get; }

        public abstract decimal CalcularDesconto();

        public decimal CalcularPrecoFinal()
        {
            return Preco - CalcularDesconto();
        }

        public string ExibirInformacoes()
        {
            return "Código: " + Codigo + "\r\n" +
                   "Nome: " + Nome + "\r\n" +
                   "Categoria: " + Categoria + "\r\n" +
                   DetalheEspecifico + "\r\n" +
                   "Preço: R$ " + Preco.ToString("N2") + "\r\n" +
                   "Desconto: R$ " + CalcularDesconto().ToString("N2") + "\r\n" +
                   "Preço final: R$ " + CalcularPrecoFinal().ToString("N2");
        }
    }
}
