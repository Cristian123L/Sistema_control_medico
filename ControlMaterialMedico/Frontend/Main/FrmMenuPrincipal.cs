using ControlMaterialMedico.Backend;
using ControlMaterialMedico.Frontend.Admin;
using Guna.UI2.WinForms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ControlMaterialMedico.Frontend.Main
{
    public class FrmMenuPrincipal : Form
    {
        private Guna2Panel pnlSidebar = null!;
        private Guna2Panel pnlHeader = null!;
        private Panel pnlContenedor = null!;

        private Guna2Button btnInventario = null!;
        private Guna2Button btnReportes = null!;
        private Guna2Button btnUsuarios = null!;
        private Guna2Button btnAuditoria = null!;
        private Guna2Button btnCerrarSesion = null!;

        private Label lblTituloModulo = null!;
        private Label lblUsuarioInfo = null!;

        public FrmMenuPrincipal()
        {
            CrearInterfazProgramaticamente();
            AplicarPermisosPorRol();
        }

        private void CrearInterfazProgramaticamente()
        {
            this.Text = "Sistema de Control de Material Médico";
            this.Size = new Size(1400, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1050, 650);
            this.BackColor = Color.FromArgb(240, 244, 248);

            // Barra lateral izquierda
            pnlSidebar = new Guna2Panel
            {
                Dock = DockStyle.Left,
                Width = 240,
                FillColor = Color.FromArgb(15, 76, 129)
            };

            var lblLogo = new Label
            {
                Text = "MEDI-STOCK\nControl Médico",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(240, 90),
                Location = new Point(0, 15)
            };

            btnInventario = CrearBotonMenu("Inventario y Escáner", 125);
            btnInventario.Click += (s, e) => MostrarPlaceholder("Módulo de Inventario y Lector de Código de Barras (En construcción por compañero)");

            btnReportes = CrearBotonMenu("Reportes y Alertas", 180);
            btnReportes.Click += (s, e) => MostrarPlaceholder("Módulo de Reportes Avanzados y Caducidades (En construcción por compañero)");

            btnUsuarios = CrearBotonMenu("Gestión de Usuarios", 235);
            btnUsuarios.Click += (s, e) => AbrirFormularioEnPanel(new FrmUsuarios(), "Gestión de Usuarios y Roles");

            btnAuditoria = CrearBotonMenu("Bitácora de Auditoría", 290);
            btnAuditoria.Click += (s, e) => AbrirFormularioEnPanel(new FrmAuditoria(), "Bitácora de Auditoría de Base de Datos");

            btnCerrarSesion = new Guna2Button
            {
                Text = "Cerrar Sesión",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FillColor = Color.FromArgb(192, 57, 43),
                ForeColor = Color.White,
                Size = new Size(200, 42),
                Location = new Point(20, 610),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                BorderRadius = 8,
                Cursor = Cursors.Hand
            };
            btnCerrarSesion.Click += (s, e) =>
            {
                SesionActual.CerrarSesion();
                this.Close();
            };

            pnlSidebar.Controls.Add(lblLogo);
            pnlSidebar.Controls.Add(btnInventario);
            pnlSidebar.Controls.Add(btnReportes);
            pnlSidebar.Controls.Add(btnUsuarios);
            pnlSidebar.Controls.Add(btnAuditoria);
            pnlSidebar.Controls.Add(btnCerrarSesion);

            // Barra superior
            pnlHeader = new Guna2Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                FillColor = Color.White
            };

            lblTituloModulo = new Label
            {
                Text = "Panel Principal",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 37, 41),
                AutoSize = true,
                Location = new Point(25, 19)
            };

            lblUsuarioInfo = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 76, 129),
                TextAlign = ContentAlignment.MiddleRight,
                Size = new Size(450, 30),
                Location = new Point(480, 18),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            pnlHeader.Controls.Add(lblTituloModulo);
            pnlHeader.Controls.Add(lblUsuarioInfo);

            // Contenedor dinámico donde se cargan los formularios hijos
            pnlContenedor = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = Color.FromArgb(240, 244, 248)
            };

            this.Controls.Add(pnlContenedor);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlSidebar);
        }

        private Guna2Button CrearBotonMenu(string texto, int posY)
        {
            return new Guna2Button
            {
                Text = texto,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                FillColor = Color.FromArgb(22, 92, 153),
                ForeColor = Color.White,
                TextAlign = HorizontalAlignment.Left,
                TextOffset = new Point(12, 0),
                Size = new Size(210, 45),
                Location = new Point(15, posY),
                BorderRadius = 8,
                Cursor = Cursors.Hand
            };
        }

        private void AplicarPermisosPorRol()
        {
            var u = SesionActual.Usuario;
            if (u == null) return;

            lblUsuarioInfo.Text = $"{u.NombreCompleto}  |  Rol: {u.Rol}";

            // Restricción por roles (Punto C de la rúbrica):
            // Solo ADMIN puede gestionar usuarios y revisar auditoría
            bool esAdmin = SesionActual.EsAdmin();
            btnUsuarios.Visible = esAdmin;
            btnAuditoria.Visible = esAdmin;

            // Si es CONSULTA, solo consulta reportes/existencias (no registra entradas/salidas)
            if (SesionActual.EsSoloConsulta())
            {
                btnInventario.Text = "Consultar Inventario";
            }

            MostrarPlaceholder($"Bienvenido(a), {u.NombreCompleto}.\nTu nivel de acceso es: {u.Rol}.");
        }

        public void AbrirFormularioEnPanel(Form formularioHijo, string titulo)
        {
            lblTituloModulo.Text = titulo;
            pnlContenedor.Controls.Clear();

            formularioHijo.TopLevel = false;
            formularioHijo.FormBorderStyle = FormBorderStyle.None;
            formularioHijo.Dock = DockStyle.Fill;

            pnlContenedor.Controls.Add(formularioHijo);
            formularioHijo.Show();
        }

        private void MostrarPlaceholder(string mensaje)
        {
            lblTituloModulo.Text = "Inicio";
            pnlContenedor.Controls.Clear();

            var lbl = new Label
            {
                Text = mensaje,
                Font = new Font("Segoe UI", 13, FontStyle.Regular),
                ForeColor = Color.FromArgb(80, 90, 100),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };
            pnlContenedor.Controls.Add(lbl);
        }
    }
}