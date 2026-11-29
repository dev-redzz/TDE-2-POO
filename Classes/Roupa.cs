namespace ControleDeLoja
{
    public class Roupa : Produto
    {
        public string Tamanho { get; private set; }

        public Roupa(int codigo, string nome, decimal preco, string tamanho)
            : base(codigo, nome, preco)
        {
            if (string.IsNullOrWhiteSpace(tamanho))
            {
                throw new ArgumentException("Informe o tamanho da roupa.");
            }
            Tamanho = tamanho.Trim().ToUpper();
        }

        public override string Categoria
        {
            get { return "Roupa"; }
        }

        public override string DetalheEspecifico
        {
            get { return "Tamanho: " + Tamanho; }
        }

        public override decimal CalcularDesconto()
        {
            return Preco * 0.20m;
        }
    }
}
