namespace ControleDeLoja
{
    public partial class FormLogin : Form
    {
        private List<Usuario> usuarios = new List<Usuario>();
        private int tentativas = 0;

        public Usuario UsuarioLogado { get; private set; }

        public FormLogin()
        {
            InitializeComponent();
            CarregarLogo();

            usuarios.Add(new Usuario("admin", "1234", "Administrador"));
            usuarios.Add(new Usuario("vendedor", "1234", "Vendedor"));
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

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrEmpty(txtSenha.Text))
            {
                MessageBox.Show("Preencha o usuário e a senha.", "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (Usuario usuario in usuarios)
            {
                if (usuario.ValidarAcesso(txtUsuario.Text, txtSenha.Text))
                {
                    UsuarioLogado = usuario;
                    DialogResult = DialogResult.OK;
                    return;
                }
            }

            tentativas++;
            if (tentativas >= 3)
            {
                MessageBox.Show("Você errou a senha 3 vezes. O sistema será fechado.", "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            MessageBox.Show("Usuário ou senha incorretos. Tentativa " + tentativas + " de 3.", "Login",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtSenha.Clear();
            txtSenha.Focus();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
