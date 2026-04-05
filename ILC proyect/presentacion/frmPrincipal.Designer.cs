namespace ILC_project.presentacion
{
    partial class frmPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private Button SubBtn(string texto, EventHandler handler)
        {
            var b = new Button();
            b.Text = "   " + texto;
            b.Dock = DockStyle.Top;
            b.Height = 38;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = System.Drawing.Color.FromArgb(18, 35, 70);
            b.ForeColor = System.Drawing.Color.FromArgb(180, 200, 230);
            b.Font = new System.Drawing.Font("Arial", 9F);
            b.TextAlign = ContentAlignment.MiddleLeft;
            b.Cursor = Cursors.Hand;
            b.Click += handler;
            return b;
        }

        private Panel SubPanel(params Button[] botones)
        {
            var p = new Panel();
            p.Dock = DockStyle.Top;
            p.BackColor = System.Drawing.Color.FromArgb(18, 35, 70);
            p.Visible = false;
            p.Height = botones.Length * 38;
            for (int i = botones.Length - 1; i >= 0; i--)
                p.Controls.Add(botones[i]);
            return p;
        }

        private Button MainBtn(string texto, EventHandler handler)
        {
            var b = new Button();
            b.Text = texto;
            b.Dock = DockStyle.Top;
            b.Height = 50;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = System.Drawing.Color.FromArgb(25, 47, 90);
            b.ForeColor = System.Drawing.Color.White;
            b.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            b.TextAlign = ContentAlignment.MiddleLeft;
            b.Padding = new Padding(20, 0, 0, 0);
            b.Cursor = Cursors.Hand;
            b.Click += handler;
            return b;
        }

        private void InitializeComponent()
        {
            panelLateral = new Panel();
            panelprincipal = new Panel();
            pnlLogo = new Panel();
            lblI = new Label();
            lblL = new Label();
            lblC = new Label();

            btnUsuarios = new Button();
            pnlUsuarios = new Panel();
            btnCrearUsuario = new Button();
            btnAsignarRol = new Button();
            btnDesactivarUsuario = new Button();
            btnCambiarContrasena = new Button();
            btnConsultarBitacora = new Button();

            btnAcademico = new Button();
            pnlAcademico = new Panel();
            btnEstudiantes = new Button();
            btnCursosNiveles = new Button();
            btnInscripcion = new Button();
            btnCalificaciones = new Button();
            btnAsistencia = new Button();
            btnHistorialAcad = new Button();

            btnFinanciero = new Button();
            pnlFinanciero = new Panel();
            btnCobros = new Button();
            btnCuentasCobrar = new Button();
            btnCierreCaja = new Button();
            btnHistorialPagos = new Button();

            panelLateral.SuspendLayout();
            SuspendLayout();

            // ── Logo ──────────────────────────────
            lblI.Text = "I";
            lblI.Font = new System.Drawing.Font("Times New Roman", 26F, System.Drawing.FontStyle.Bold);
            lblI.BackColor = System.Drawing.Color.Blue;
            lblI.ForeColor = System.Drawing.Color.White;
            lblI.AutoSize = true;
            lblI.Location = new System.Drawing.Point(20, 18);

            lblL.Text = "L";
            lblL.Font = new System.Drawing.Font("Times New Roman", 26F, System.Drawing.FontStyle.Bold);
            lblL.BackColor = System.Drawing.Color.Lime;
            lblL.ForeColor = System.Drawing.Color.White;
            lblL.AutoSize = true;
            lblL.Location = new System.Drawing.Point(72, 18);

            lblC.Text = "C";
            lblC.Font = new System.Drawing.Font("Times New Roman", 26F, System.Drawing.FontStyle.Bold);
            lblC.BackColor = System.Drawing.Color.Red;
            lblC.ForeColor = System.Drawing.Color.White;
            lblC.AutoSize = true;
            lblC.Location = new System.Drawing.Point(124, 18);

            pnlLogo.Dock = DockStyle.Top;
            pnlLogo.Height = 90;
            pnlLogo.BackColor = System.Drawing.Color.FromArgb(25, 47, 90);
            pnlLogo.Controls.Add(lblC);
            pnlLogo.Controls.Add(lblL);
            pnlLogo.Controls.Add(lblI);

            // ── Submenú USUARIOS ──────────────────
            btnCrearUsuario = SubBtn("Crear Usuario", btnCrearUsuario_Click);
            btnAsignarRol = SubBtn("Asignar Rol y Permisos", btnAsignarRol_Click);
            btnDesactivarUsuario = SubBtn("Desactivar Usuario", btnDesactivarUsuario_Click);
            btnCambiarContrasena = SubBtn("Cambiar Contraseña", btnCambiarContrasena_Click);
            btnConsultarBitacora = SubBtn("Consultar Bitácora", btnConsultarBitacora_Click);
            pnlUsuarios = SubPanel(btnCrearUsuario, btnAsignarRol,
                                   btnDesactivarUsuario, btnCambiarContrasena,
                                   btnConsultarBitacora);
            btnUsuarios = MainBtn("  USUARIOS", btnUsuarios_Click);

            // ── Submenú ACADÉMICO ─────────────────
            btnEstudiantes = SubBtn("Estudiantes", btnEstudiantes_Click);
            btnCursosNiveles = SubBtn("Cursos y Niveles", btnCursosNiveles_Click);
            btnInscripcion = SubBtn("Inscripción", btnInscripcion_Click);
            btnCalificaciones = SubBtn("Calificaciones", btnCalificaciones_Click);
            btnAsistencia = SubBtn("Asistencia", btnAsistencia_Click);
            btnHistorialAcad = SubBtn("Historial Académico", btnHistorialAcad_Click);
            pnlAcademico = SubPanel(btnEstudiantes, btnCursosNiveles,
                                    btnInscripcion, btnCalificaciones,
                                    btnAsistencia, btnHistorialAcad);
            btnAcademico = MainBtn("  ACADÉMICO", btnAcademico_Click);

            // ── Submenú FINANCIERO ────────────────
            btnCobros = SubBtn("Cobros", btnCobros_Click);
            btnCuentasCobrar = SubBtn("Cuentas por Cobrar", btnCuentasCobrar_Click);
            btnCierreCaja = SubBtn("Cierre de Caja", btnCierreCaja_Click);
            btnHistorialPagos = SubBtn("Historial de Pagos", btnHistorialPagos_Click);
            pnlFinanciero = SubPanel(btnCobros, btnCuentasCobrar,
                                     btnCierreCaja, btnHistorialPagos);
            btnFinanciero = MainBtn("  FINANCIERO", btnFinanciero_Click);

            // ── Panel lateral ─────────────────────
            panelLateral.Controls.Add(pnlFinanciero);
            panelLateral.Controls.Add(btnFinanciero);
            panelLateral.Controls.Add(pnlAcademico);
            panelLateral.Controls.Add(btnAcademico);
            panelLateral.Controls.Add(pnlUsuarios);
            panelLateral.Controls.Add(btnUsuarios);
            panelLateral.Controls.Add(pnlLogo);
            panelLateral.Dock = DockStyle.Left;
            panelLateral.Width = 240;
            panelLateral.BackColor = System.Drawing.Color.FromArgb(25, 47, 90);
            panelLateral.AutoScroll = true;

            // ── Panel principal ───────────────────
            panelprincipal.Dock = DockStyle.Fill;

            // ── Formulario ────────────────────────
            ClientSize = new System.Drawing.Size(1200, 700);
            Controls.Add(panelprincipal);
            Controls.Add(panelLateral);
            Text = "ILC - Sistema Académico";
            Load += frmPrincipal_Load;

            panelLateral.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel panelLateral, panelprincipal, pnlLogo;
        private Label lblI, lblL, lblC;

        private Button btnUsuarios;
        private Panel pnlUsuarios;
        private Button btnCrearUsuario, btnAsignarRol, btnDesactivarUsuario,
                       btnCambiarContrasena, btnConsultarBitacora;

        private Button btnAcademico;
        private Panel pnlAcademico;
        private Button btnEstudiantes, btnCursosNiveles, btnInscripcion,
                       btnCalificaciones, btnAsistencia, btnHistorialAcad;

        private Button btnFinanciero;
        private Panel pnlFinanciero;
        private Button btnCobros, btnCuentasCobrar, btnCierreCaja, btnHistorialPagos;
    }
}