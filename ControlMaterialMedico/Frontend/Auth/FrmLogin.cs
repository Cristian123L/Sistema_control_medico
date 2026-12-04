using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using ControlMaterialMedico.Backend;
using ControlMaterialMedico.DataBase;
using ControlMaterialMedico.Frontend.Main;

namespace ControlMaterialMedico.Frontend.Auth
{
    public class FrmLogin : Form
    {
        private Guna2Panel pnlContenedor = null!;
        private Guna2Panel pnlBarraSuperior = null!;
        private Guna2TextBox txtUsuario = null!;
        private Guna2TextBox txtPassword = null!;
        private Guna2Button btnVerPassword = null!;
        private Guna2Button btnIngresar = null!;
        private Label lblEstado = null!;
        private bool _mostrarPassword = false;

        private readonly UsuarioRepository _usuarioRepo = new UsuarioRepository();

        public FrmLogin()
        {
            CrearInterfazProgramaticamente();
        }

        private void CrearInterfazProgramaticamente()
        {
            this.Text = "MEDI-STOCK | Inicio de Sesión";
            this.Size = new Size(440, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = EstiloUI.BordeSuave; 

            pnlContenedor = new Guna2Panel
            {
                Location = new Point(1, 1),
                Size = new Size(438, 538),
                FillColor = EstiloUI.BlancoTarjeta
            };

            pnlBarraSuperior = new Guna2Panel
            {
                Dock = DockStyle.Top,
                Height = 125,
                FillColor = EstiloUI.SidebarOscuro
            };

            var btnCerrar = new Guna2Button
            {
                Text = "✕",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                FillColor = EstiloUI.SidebarOscuro,
                ForeColor = Color.FromArgb(148, 163, 184),
                Size = new Size(36, 32),
                Location = new Point(394, 8),
                BorderRadius = 6,
                Cursor = Cursors.Hand
            };
            btnCerrar.HoverState.FillColor = EstiloUI.PeligroRojo;
            btnCerrar.HoverState.ForeColor = Color.White;
            btnCerrar.Click += (s, e) => Application.Exit();

            var lblBadge = new Label
            {
                Text = "✚  SISTEMA HOSPITALARIO",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(94, 234, 212),
                BackColor = EstiloUI.SidebarOscuro,
                AutoSize = true,
                Location = new Point(35, 24)
            };

            var lblTitulo = new Label
            {
                Text = "Control de Material Médico",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = EstiloUI.SidebarOscuro,
                AutoSize = true,
                Location = new Point(33, 48)
            };

            pnlBarraSuperior.Controls.AddRange(new Control[] { btnCerrar, lblBadge, lblTitulo });

            var lblUser = new Label
            {
                Text = "Nombre de usuario",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = EstiloUI.TextoPrincipal,
                BackColor = EstiloUI.BlancoTarjeta,
                AutoSize = true,
                Location = new Point(40, 155)
            };

            txtUsuario = new Guna2TextBox
            {
                PlaceholderText = "Ej. admin, operador, consulta",
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = EstiloUI.TextoPrincipal,
                FillColor = Color.FromArgb(248, 250, 252),
                BorderColor = EstiloUI.BordeSuave,
                Size = new Size(358, 42),
                Location = new Point(40, 180),
                BorderRadius = 8
            };
            txtUsuario.FocusedState.BorderColor = EstiloUI.PrimarioTeal;

            var lblPass = new Label
            {
                Text = "Contraseña",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = EstiloUI.TextoPrincipal,
                BackColor = EstiloUI.BlancoTarjeta,
                AutoSize = true,
                Location = new Point(40, 240)
            };

            txtPassword = new Guna2TextBox
            {
                PlaceholderText = "Ingresa tu contraseña",
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = EstiloUI.TextoPrincipal,
                FillColor = Color.FromArgb(248, 250, 252),
                BorderColor = EstiloUI.BordeSuave,
                Size = new Size(288, 42),
                Location = new Point(40, 265),
                BorderRadius = 8,
                PasswordChar = '●',
                UseSystemPasswordChar = true
            };
            txtPassword.FocusedState.BorderColor = EstiloUI.PrimarioTeal;
            txtPassword.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    IntentarLogin();
                }
            };

            btnVerPassword = new Guna2Button
            {
                Text = "Ver",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                FillColor = Color.FromArgb(241, 245, 249),
                ForeColor = EstiloUI.TextoSecundario,
                BorderColor = EstiloUI.BordeSuave,
                BorderThickness = 1,
                Size = new Size(64, 42),
                Location = new Point(334, 265),
                BorderRadius = 8,
                Cursor = Cursors.Hand
            };
            btnVerPassword.Click += (s, e) =>
            {
                _mostrarPassword = !_mostrarPassword;
                txtPassword.UseSystemPasswordChar = !_mostrarPassword;
                txtPassword.PasswordChar = _mostrarPassword ? '\0' : '●';
                btnVerPassword.Text = _mostrarPassword ? "Ocultar" : "Ver";
            };

            lblEstado = new Label
            {
                Text = string.Empty,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = EstiloUI.PeligroRojo,
                BackColor = EstiloUI.BlancoTarjeta,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(358, 45),
                Location = new Point(40, 320)
            };

            btnIngresar = new Guna2Button
            {
                Text = "Ingresar al Sistema",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                FillColor = EstiloUI.PrimarioTeal,
                ForeColor = Color.White,
                Size = new Size(358, 46),
                Location = new Point(40, 370),
                BorderRadius = 8,
                Cursor = Cursors.Hand
            };
            btnIngresar.HoverState.FillColor = EstiloUI.PrimarioHover;
            btnIngresar.Click += (s, e) => IntentarLogin();

            pnlContenedor.Controls.AddRange(new Control[]
            {
                pnlBarraSuperior, lblUser, txtUsuario, lblPass, txtPassword,
                btnVerPassword, lblEstado, btnIngresar
            });

            this.Controls.Add(pnlContenedor);

            EstiloUI.HabilitarArrastre(this, pnlBarraSuperior, lblBadge, lblTitulo, pnlContenedor);
        }

        private void IntentarLogin()
        {
            lblEstado.Text = string.Empty;

            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblEstado.Text = "Por favor, completa ambos campos para continuar.";
                return;
            }

            try
            {
                btnIngresar.Enabled = false;
                btnIngresar.Text = "Verificando...";

                string hash = SeguridadService.EncriptarSHA256(txtPassword.Text);
                var usuario = _usuarioRepo.ValidarLogin(txtUsuario.Text, hash, out string error);

                if (usuario == null)
                {
                    lblEstado.Text = error;
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                SesionActual.IniciarSesion(usuario);

                var menu = new FrmMenuPrincipal();
                menu.FormClosed += (s, args) =>
                {
                    if (!SesionActual.HaySesionActiva)
                    {
                        txtPassword.Clear();
                        lblEstado.Text = string.Empty;
                        this.Show();
                        txtUsuario.Focus();
                    }
                    else
                    {
                        Application.Exit();
                    }
                };

                this.Hide();
                menu.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo conectar con la base de datos:\n" + ex.Message,
                    "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnIngresar.Enabled = true;
                btnIngresar.Text = "Ingresar al Sistema";
            }
        }
    }
}