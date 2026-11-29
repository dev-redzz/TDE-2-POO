namespace ControleDeLoja
{
    public class Eletronico : Produto
    {
        public int GarantiaMeses { get; private set; }

        public Eletronico(int codigo, string nome, decimal preco, int garantiaMeses)
            : base(codigo, nome, preco)
        {
            if (garantiaMeses < 0)
            {
                throw new ArgumentException("A garantia não pode ser negativa.");
            }
            GarantiaMeses = garantiaMeses;
        }

        public override string Categoria
        {
            get { return "Eletrônico"; }
        }

        public override string DetalheEspecifico
        {
            get { return "Garantia: " + GarantiaMeses + " meses"; }
        }

        public override decimal CalcularDesconto()
        {
            return Preco * 0.10m;
        }
    }
}
