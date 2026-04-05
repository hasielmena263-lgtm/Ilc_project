using System;
using System.Windows.Forms;

namespace ILC_project.presentacion
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            Application.Exit();
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            // Ocultar todo primero
            btnUsuarios.Visible = false;
            btnAcademico.Visible = false;
            btnFinanciero.Visible = false;

            switch (Sesion.Rol)
            {
                case "Admin":
                    btnUsuarios.Visible = true;
                    btnAcademico.Visible = true;
                    btnFinanciero.Visible = true;
                    break;
                case "Docente":
                    btnAcademico.Visible = true;
                    break;
                case "Cajero":
                    btnFinanciero.Visible = true;
                    break;
                case "Director":
                    btnAcademico.Visible = true;
                    btnFinanciero.Visible = true;
                    break;
            }
        }

        // ── USUARIOS (solo Admin) ─────────────────
        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            pnlUsuarios.Visible = !pnlUsuarios.Visible;
        }

        private void btnCrearUsuario_Click(object sender, EventArgs e)
        {
            new frmCrearUsuario().Show();
        }

        private void btnAsignarRol_Click(object sender, EventArgs e)
        {
            new frmAsignarRol().Show();
        }

        private void btnDesactivarUsuario_Click(object sender, EventArgs e)
        {
            new frmDesactivarUsuario().Show();
        }

        private void btnCambiarContrasena_Click(object sender, EventArgs e)
        {
            new frmCambiarContrasena().Show();
        }

        private void btnConsultarBitacora_Click(object sender, EventArgs e)
        {
            new frmBitacora().Show();
        }

        // ── ACADÉMICO ─────────────────────────────
        private void btnAcademico_Click(object sender, EventArgs e)
        {
            pnlAcademico.Visible = !pnlAcademico.Visible;
        }

        private void btnEstudiantes_Click(object sender, EventArgs e)
        {
            new frmEstudiantes().Show();
        }

        private void btnCursosNiveles_Click(object sender, EventArgs e)
        {
            new frmCursosNiveles().Show();
        }

        private void btnInscripcion_Click(object sender, EventArgs e)
        {
            new frmInscripcion().Show();
        }

        private void btnCalificaciones_Click(object sender, EventArgs e)
        {
            new frmCalificaciones().Show();
        }

        private void btnAsistencia_Click(object sender, EventArgs e)
        {
            new frmAsistencia().Show();
        }

        private void btnHistorialAcad_Click(object sender, EventArgs e)
        {
            new frmHistorialAcad().Show();
        }

        // ── FINANCIERO ────────────────────────────
        private void btnFinanciero_Click(object sender, EventArgs e)
        {
            pnlFinanciero.Visible = !pnlFinanciero.Visible;
        }

        private void btnCobros_Click(object sender, EventArgs e)
        {
            new frmCobros().Show();
        }

        private void btnCuentasCobrar_Click(object sender, EventArgs e)
        {
            new frmCuentasCobrar().Show();
        }

        private void btnCierreCaja_Click(object sender, EventArgs e)
        {
            new frmCierreCaja().Show();
        }

        private void btnHistorialPagos_Click(object sender, EventArgs e)
        {
            new frmHistorialPagos().Show();
        }
    }
}