using SecuTrack.Services;
using SecuTrack.Utils;

namespace SecuTrack.Forms;

public partial class FormLogin : Form
{
    private readonly IAuthService _auth;

    public FormLogin(IAuthService auth)
    {
        InitializeComponent();
        _auth = auth;
    }

    private void btn_Click1(object sender, EventArgs e)
    {
        var usuario = _auth.Login(textBox1.Text.Trim(), textBox2.Text);

        if (usuario is null)
        {
            label4.Text = "Usuario o contraseña incorrectos.";
            return;
        }

        Sesion.UsuarioActual = usuario;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void FormLogin_Load(object sender, EventArgs e)
    {

    }
}