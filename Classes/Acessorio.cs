namespace ControleDeLoja
{
    public class Acessorio : Produto
    {
        public string Material { get; private set; }

        public Acessorio(int codigo, string nome, decimal preco, string material)
            : base(codigo, nome, preco)
        {
            if (string.IsNullOrWhiteSpace(material))
            {
                throw new ArgumentException("Informe o material do acessório.");
            }
            Material = material.Trim();
        }

        public override string Categoria
        {
            get { return "Acessório"; }
        }

        public override string DetalheEspecifico
        {
            get { return "Material: " + Material; }
        }

        public override decimal CalcularDesconto()
        {
            if (Preco >= 100)
            {
                return Preco * 0.15m;
            }
            return Preco * 0.05m;
        }
    }
}
