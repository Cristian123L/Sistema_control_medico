using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using ControlMaterialMedico.Backend;
using ControlMaterialMedico.Frontend.Admin;

namespace ControlMaterialMedico.Frontend.Main
{
    public class FrmMenuPrincipal : Form
    {
        private Guna2Panel pnlSidebar = null!;
        private Guna2Panel pnlHeader = null!;
        private Panel pnlContenedor = null!;

        private Guna2Button btnInicio = null!;
        private Guna2Button btnInventario = null!;
        private Guna2Button btnReportes = null!;
        private Guna2Button btnUsuarios = null!;
        private Guna2Button btnAuditoria = null!;
        private Guna2Button btnRegresarLogin = null!;

        private Label lblTituloModulo = null!;
        private Label lblUsuarioInfo = null!;
        private Guna2Button? _botonActivo;

        public FrmMenuPrincipal()
        {
            CrearInterfazProgramaticamente();
            AplicarPermisosPorRol();
        }

        private void CrearInterfazProgramaticamente()
        {
            this.Text = "MEDI-STOCK | Sistema de Control de Material Médico";
            this.Size = new Size(1240, 740);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1060, 660);
            this.BackColor = EstiloUI.FondoApp;

            // Barra lateral izquierda
            pnlSidebar = new Guna2Panel
            {
                Dock = DockStyle.Left,
                Width = 250,
                FillColor = EstiloUI.SidebarOscuro
            };

            var lblMarca = new Label
            {
                Text = "✚  MEDI-STOCK",
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = EstiloUI.SidebarOscuro,
                AutoSize = true,
                Location = new Point(22, 24)
            };

            var lblSubMarca = new Label
            {
                Text = "Gestión de Insumos Médicos",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
                ForeColor = Color.FromArgb(94, 234, 212),
                BackColor = EstiloUI.SidebarOscuro,
                AutoSize = true,
                Location = new Point(24, 54)
            };

            var lineaSidebar = new Panel
            {
                Location = new Point(20, 88),
                Size = new Size(210, 1),
                BackColor = Color.FromArgb(51, 65, 85)
            };

            btnInicio = CrearBotonMenu("Inicio", 108);
            btnInicio.Click += (s, e) =>
            {
                MarcarBotonActivo(btnInicio);
                MostrarPantallaInicio();
            };

            btnInventario = CrearBotonMenu("Inventario y Escáner", 160);
            btnInventario.Click += (s, e) =>
            {
                MarcarBotonActivo(btnInventario);
                MostrarModuloPendiente("Inventario y Lector de Código de Barras",
                    "Este módulo está asignado a tu compañero (Frontend/Inventario).\nCuando lo suba a GitHub, solo reemplaza este evento por:\nAbrirFormularioEnPanel(new FrmInventario(), \"Inventario y Escáner\");");
            };

            btnReportes = CrearBotonMenu("Reportes y Alertas", 212);
            btnReportes.Click += (s, e) =>
            {
                MarcarBotonActivo(btnReportes);
                MostrarModuloPendiente("Reportes Avanzados y Caducidades",
                    "Este módulo está asignado a tu compañero (Frontend/Reportes).\nCuando lo suba a GitHub, solo reemplaza este evento por:\nAbrirFormularioEnPanel(new FrmReportes(), \"Reportes y Alertas\");");
            };

            btnUsuarios = CrearBotonMenu("Gestión de Usuarios", 264);
            btnUsuarios.Click += (s, e) =>
            {
                MarcarBotonActivo(btnUsuarios);
                AbrirFormularioEnPanel(new FrmUsuarios(), "Gestión de Usuarios y Roles");
            };

            btnAuditoria = CrearBotonMenu("Bitácora de Auditoría", 316);
            btnAuditoria.Click += (s, e) =>
            {
                MarcarBotonActivo(btnAuditoria);
                AbrirFormularioEnPanel(new FrmAuditoria(), "Bitácora de Auditoría de Base de Datos");
            };

            // Contenedor inferior anclado con Dock.Bottom (siempre visible sin importar el escalado)
            var pnlSidebarFooter = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 76,
                BackColor = EstiloUI.SidebarOscuro,
                Padding = new Padding(20, 14, 20, 18)
            };

            btnRegresarLogin = new Guna2Button
            {
                Text = "←  Regresar al Login",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                FillColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.FromArgb(248, 113, 113),
                BorderColor = Color.FromArgb(127, 29, 29),
                BorderThickness = 1,
                Dock = DockStyle.Fill,
                BorderRadius = 8,
                Cursor = Cursors.Hand
            };
            btnRegresarLogin.HoverState.FillColor = EstiloUI.PeligroRojo;
            btnRegresarLogin.HoverState.ForeColor = Color.White;
            btnRegresarLogin.Click += (s, e) =>
            {
                SesionActual.CerrarSesion();
                this.Close();
            };

            pnlSidebarFooter.Controls.Add(btnRegresarLogin);

            pnlSidebar.Controls.AddRange(new Control[]
            {
                lblMarca, lblSubMarca, lineaSidebar,
                btnInicio, btnInventario, btnReportes, btnUsuarios, btnAuditoria,
                pnlSidebarFooter
            });

            // Barra superior
            pnlHeader = new Guna2Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                FillColor = EstiloUI.BlancoTarjeta
            };

            var lineaHeader = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 1,
                BackColor = EstiloUI.BordeSuave
            };

            lblTituloModulo = new Label
            {
                Text = "Panel Principal",
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = EstiloUI.TextoPrincipal,
                BackColor = EstiloUI.BlancoTarjeta,
                AutoSize = true,
                Location = new Point(24, 18)
            };

            lblUsuarioInfo = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = EstiloUI.PrimarioTeal,
                BackColor = EstiloUI.BlancoTarjeta,
                TextAlign = ContentAlignment.MiddleRight,
                Size = new Size(460, 28),
                Location = new Point(490, 18),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            pnlHeader.Controls.Add(lblTituloModulo);
            pnlHeader.Controls.Add(lblUsuarioInfo);
            pnlHeader.Controls.Add(lineaHeader);

            // Contenedor dinámico central
            pnlContenedor = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(22),
                BackColor = EstiloUI.FondoApp
            };

            this.Controls.Add(pnlContenedor);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlSidebar);
        }

        private Guna2Button CrearBotonMenu(string texto, int posY)
        {
            var btn = new Guna2Button
            {
                Text = texto,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                FillColor = EstiloUI.SidebarBoton,
                ForeColor = Color.FromArgb(226, 232, 240),
                TextAlign = HorizontalAlignment.Left,
                TextOffset = new Point(10, 0),
                Size = new Size(210, 44),
                Location = new Point(20, posY),
                BorderRadius = 8,
                Cursor = Cursors.Hand
            };
            btn.HoverState.FillColor = Color.FromArgb(51, 65, 85);
            btn.HoverState.ForeColor = Color.White;
            return btn;
        }

        private void MarcarBotonActivo(Guna2Button botonSeleccionado)
        {
            if (_botonActivo != null)
            {
                _botonActivo.FillColor = EstiloUI.SidebarBoton;
                _botonActivo.ForeColor = Color.FromArgb(226, 232, 240);
            }

            _botonActivo = botonSeleccionado;
            _botonActivo.FillColor = EstiloUI.PrimarioTeal;
            _botonActivo.ForeColor = Color.White;
        }

        private void AplicarPermisosPorRol()
        {
            var u = SesionActual.Usuario;
            if (u == null) return;

            lblUsuarioInfo.Text = $"{u.NombreCompleto}   •   Rol: {u.Rol}";

            bool esAdmin = SesionActual.EsAdmin();
            btnUsuarios.Visible = esAdmin;
            btnAuditoria.Visible = esAdmin;

            if (SesionActual.EsSoloConsulta())
            {
                btnInventario.Text = "Consultar Inventario";
            }

            MarcarBotonActivo(btnInicio);
            MostrarPantallaInicio();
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

        private void MostrarPantallaInicio()
        {
            var u = SesionActual.Usuario;
            if (u == null) return;

            lblTituloModulo.Text = "Inicio";
            pnlContenedor.Controls.Clear();

            var permisos = new List<(string Modulo, string Descripcion)>();

            if (u.Rol == "ADMIN")
            {
                permisos.Add(("Inventario y Escáner", "Consulta materiales mediante código de barras, registra entradas de nuevos lotes y autoriza salidas de almacén."));
                permisos.Add(("Reportes y Alertas", "Visualiza estadísticas de consumo, materiales próximos a agotarse y alertas de lotes próximos a caducar."));
                permisos.Add(("Gestión de Usuarios", "Crea cuentas nuevas, asigna roles de seguridad, actualiza contraseñas y activa o desactiva accesos."));
                permisos.Add(("Bitácora de Auditoría", "Supervisa el registro automático de inserciones, actualizaciones y eliminaciones capturadas por los triggers."));
            }
            else if (u.Rol == "OPERADOR")
            {
                permisos.Add(("Inventario y Escáner", "Escanea códigos de barras para consultar existencias, registrar ingresos de lotes y dar salida a material médico."));
                permisos.Add(("Reportes y Alertas", "Consulta los reportes de salidas, existencias mínimas y lotes próximos a caducar."));
            }
            else
            {
                permisos.Add(("Consultar Inventario", "Consulta en modo de solo lectura los materiales disponibles, códigos de barras y fechas de caducidad por lote."));
                permisos.Add(("Reportes y Alertas", "Visualiza los reportes de existencias bajas y materiales próximos a vencer."));
            }

            int alturaTarjeta = 175 + (permisos.Count * 58);

            var cardBienvenida = new Guna2Panel
            {
                Location = new Point(10, 10),
                Size = new Size(880, alturaTarjeta),
                FillColor = EstiloUI.BlancoTarjeta,
                BorderColor = EstiloUI.BordeSuave,
                BorderThickness = 1,
                BorderRadius = 12
            };

            var lblSaludo = new Label
            {
                Text = $"Bienvenido(a), {u.NombreCompleto}",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = EstiloUI.TextoPrincipal,
                BackColor = EstiloUI.BlancoTarjeta,
                AutoSize = true,
                Location = new Point(28, 24)
            };

            var lblRolDesc = new Label
            {
                Text = $"Nivel de acceso activo: {u.Rol}  —  Utiliza el menú lateral izquierdo para navegar entre tus módulos autorizados:",
                Font = new Font("Segoe UI", 10f, FontStyle.Regular),
                ForeColor = EstiloUI.TextoSecundario,
                BackColor = EstiloUI.BlancoTarjeta,
                AutoSize = true,
                Location = new Point(30, 62)
            };

            var divisor = new Panel
            {
                Location = new Point(28, 98),
                Size = new Size(820, 1),
                BackColor = EstiloUI.BordeSuave
            };

            cardBienvenida.Controls.AddRange(new Control[] { lblSaludo, lblRolDesc, divisor });

            int posY = 118;
            foreach (var item in permisos)
            {
                var lblMod = new Label
                {
                    Text = $"•  {item.Modulo}:",
                    Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                    ForeColor = EstiloUI.PrimarioTeal,
                    BackColor = EstiloUI.BlancoTarjeta,
                    AutoSize = true,
                    Location = new Point(30, posY)
                };

                var lblDescMod = new Label
                {
                    Text = item.Descripcion,
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                    ForeColor = EstiloUI.TextoPrincipal,
                    BackColor = EstiloUI.BlancoTarjeta,
                    Size = new Size(810, 24),
                    Location = new Point(46, posY + 23)
                };

                cardBienvenida.Controls.Add(lblMod);
                cardBienvenida.Controls.Add(lblDescMod);
                posY += 58;
            }

            pnlContenedor.Controls.Add(cardBienvenida);
        }

        private void MostrarModuloPendiente(string titulo, string detalle)
        {
            lblTituloModulo.Text = titulo;
            pnlContenedor.Controls.Clear();

            var card = new Guna2Panel
            {
                Location = new Point(10, 10),
                Size = new Size(760, 210),
                FillColor = EstiloUI.BlancoTarjeta,
                BorderColor = EstiloUI.BordeSuave,
                BorderThickness = 1,
                BorderRadius = 12
            };

            var lblTit = new Label
            {
                Text = titulo,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = EstiloUI.PrimarioTeal,
                BackColor = EstiloUI.BlancoTarjeta,
                AutoSize = true,
                Location = new Point(25, 25)
            };

            var lblInfo = new Label
            {
                Text = detalle,
                Font = new Font("Segoe UI", 10f, FontStyle.Regular),
                ForeColor = EstiloUI.TextoSecundario,
                BackColor = EstiloUI.BlancoTarjeta,
                Size = new Size(700, 115),
                Location = new Point(25, 65)
            };

            card.Controls.Add(lblTit);
            card.Controls.Add(lblInfo);
            pnlContenedor.Controls.Add(card);
        }
    }
}