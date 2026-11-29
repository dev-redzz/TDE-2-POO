namespace ControleDeLoja
{
    public class Usuario
    {
        private string senha;

        public string Login { get; private set; }
        public string Nome { get; private set; }

        public Usuario(string login, string senha, string nome)
        {
            Login = login;
            this.senha = senha;
            Nome = nome;
        }

        public bool ValidarAcesso(string login, string senha)
        {
            return Login == login.Trim().ToLower() && this.senha == senha;
        }
    }
}
