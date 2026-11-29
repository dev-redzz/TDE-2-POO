namespace ControleDeLoja
{
    public class ProdutoNaoEncontradoException : Exception
    {
        public ProdutoNaoEncontradoException(int codigo)
            : base("Nenhum produto encontrado com o código " + codigo + ".")
        {
        }
    }
}
