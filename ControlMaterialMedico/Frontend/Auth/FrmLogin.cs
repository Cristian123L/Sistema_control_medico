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
        private Guna2Panel pnlCard = null!;
        private Guna2TextBox txtUsuario = null!;
        private Guna2TextBox txtPassword = null!;
        private Guna2Button btnIngresar = null!;
        private Guna2Button btnSalir = null!;
        private Label lblEstado = null!;

        private readonly UsuarioRepository _usuarioRepo = new UsuarioRepository();

        public FrmLogin()
        {
            CrearInterfazProgramaticamente();
        }

        private void CrearInterfazProgramaticamente()
        {
            this.Text = "Control de Material Médico - Inicio de Sesión";
            this.Size = new Size(460, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(15, 76, 129); // Azul médico institucional

            pnlCard = new Guna2Panel
            {
                Size = new Size(380, 440),
                Location = new Point(40, 40),
                FillColor = Color.White,
                BorderRadius = 16
            };

            var lblTitulo = new Label
            {
                Text = "CONTROL DE\nMATERIAL MÉDICO",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 76, 129),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(340, 65),
                Location = new Point(20, 25)
            };

            var lblSubtitulo = new Label
            {
                Text = "Inicia sesión con tus credenciales asignadas",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(340, 25),
                Location = new Point(20, 92)
            };

            txtUsuario = new Guna2TextBox
            {
                PlaceholderText = "Nombre de usuario (ej. admin)",
                Font = new Font("Segoe UI", 10.5f),
                Size = new Size(310, 42),
                Location = new Point(35, 140),
                BorderRadius = 8
            };

            txtPassword = new Guna2TextBox
            {
                PlaceholderText = "Contraseña",
                Font = new Font("Segoe UI", 10.5f),
                Size = new Size(310, 42),
                Location = new Point(35, 198),
                BorderRadius = 8,
                PasswordChar = '●',
                UseSystemPasswordChar = true
            };
            txtPassword.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    IntentarLogin();
                }
            };

            lblEstado = new Label
            {
                Text = string.Empty,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.Crimson,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(310, 40),
                Location = new Point(35, 250)
            };

            btnIngresar = new Guna2Button
            {
                Text = "INICIAR SESIÓN",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                FillColor = Color.FromArgb(15, 76, 129),
                ForeColor = Color.White,
                Size = new Size(310, 45),
                Location = new Point(35, 300),
                BorderRadius = 8,
                Cursor = Cursors.Hand
            };
            btnIngresar.Click += (s, e) => IntentarLogin();

            btnSalir = new Guna2Button
            {
                Text = "Salir del sistema",
                Font = new Font("Segoe UI", 9.5f),
                FillColor = Color.Transparent,
                ForeColor = Color.Gray,
                Size = new Size(310, 35),
                Location = new Point(35, 358),
                BorderRadius = 8,
                Cursor = Cursors.Hand
            };
            btnSalir.Click += (s, e) => Application.Exit();

            pnlCard.Controls.Add(lblTitulo);
            pnlCard.Controls.Add(lblSubtitulo);
            pnlCard.Controls.Add(txtUsuario);
            pnlCard.Controls.Add(txtPassword);
            pnlCard.Controls.Add(lblEstado);
            pnlCard.Controls.Add(btnIngresar);
            pnlCard.Controls.Add(btnSalir);

            this.Controls.Add(pnlCard);
        }

        private void IntentarLogin()
        {
            lblEstado.Text = string.Empty;

            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblEstado.Text = "Ingresa tu usuario y contraseña.";
                return;
            }

            try
            {
                btnIngresar.Enabled = false;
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
                    // Si cerró sesión regresa al login; si cerró la ventana termina la app
                    if (!SesionActual.HaySesionActiva)
                    {
                        txtPassword.Clear();
                        this.Show();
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
                MessageBox.Show("Error de conexión con MySQL:\n" + ex.Message,
                    "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnIngresar.Enabled = true;
            }
        }
    }
}