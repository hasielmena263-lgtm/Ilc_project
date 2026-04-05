using System;
using System.Data;
using System.Windows.Forms;
using ILC_project.negocio;

namespace ILC_project.presentacion
{
    public partial class frmLogin : Form
    {
        private UsuarioNegocio negocio = new UsuarioNegocio();

        public frmLogin()
        {
            InitializeComponent();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Por favor complete todos los campos.",
                    "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRow usuario;
            ResultadoLogin resultado = negocio.Autenticar(
                textBox1.Text.Trim(),
                textBox2.Text,
                out usuario);

            switch (resultado)
            {
                case ResultadoLogin.Exitoso:
                    Sesion.UsuarioId = Convert.ToInt32(usuario["ID_Usuario"]);
                    Sesion.NombreUsuario = usuario["NombreUsuario"].ToString();
                    Sesion.Rol = usuario["NombreRol"].ToString();

                    string bienvenida = Sesion.EsAdmin
                        ? $"Bienvenido {Sesion.NombreUsuario} — Administrador"
                        : $"Bienvenido {Sesion.NombreUsuario} — {Sesion.Rol}";

                    MessageBox.Show(bienvenida, "Acceso correcto",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    frmPrincipal principal = new frmPrincipal();
                    principal.Show();
                    this.Hide();
                    break;

                case ResultadoLogin.UsuarioNoExiste:
                    MessageBox.Show("El usuario no existe en el sistema.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;

                case ResultadoLogin.ContrasenaIncorrecta:
                    MessageBox.Show("Contraseña incorrecta. La cuenta se bloqueará tras 3 intentos.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBox2.Clear();
                    textBox2.Focus();
                    break;

                case ResultadoLogin.CuentaBloqueada:
                    MessageBox.Show("Cuenta bloqueada. Contacte al administrador.",
                        "Bloqueado", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    button1.Enabled = false;
                    textBox1.Enabled = false;
                    textBox2.Enabled = false;
                    break;

                case ResultadoLogin.ErrorConexion:
                    MessageBox.Show("No se pudo conectar al servidor. Verifique la red.",
                        "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.button1.Click += new System.EventHandler(this.button1_Click);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}