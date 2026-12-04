using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using MySqlConnector;
using ControlMaterialMedico.Backend;
using ControlMaterialMedico.DataBase;
using ControlMaterialMedico.Entities;

namespace ControlMaterialMedico.Frontend.Admin
{
    public class FrmUsuarios : Form
    {
        private Guna2TextBox txtNombreCompleto = null!;
        private Guna2TextBox txtUsername = null!;
        private Guna2TextBox txtPassword = null!;
        private Guna2ComboBox cmbRol = null!;
        private Guna2CheckBox chkActivo = null!;
        private Guna2TextBox txtBuscarUsuario = null!;

        private Guna2Button btnGuardar = null!;
        private Guna2Button btnActualizar = null!;
        private Guna2Button btnEliminar = null!;
        private Guna2Button btnLimpiar = null!;
        private Guna2DataGridView dgvUsuarios = null!;

        private readonly UsuarioRepository _usuarioRepo = new UsuarioRepository();
        private List<Usuario> _listaUsuarios = new List<Usuario>();
        private int _idUsuarioSeleccionado = 0;

        public FrmUsuarios()
        {
            CrearInterfazProgramaticamente();
            CargarUsuarios();
        }

        private void CrearInterfazProgramaticamente()
        {
            this.BackColor = EstiloUI.FondoApp;
            this.Padding = new Padding(4);

            // 1. Panel izquierdo fijo: Formulario de captura
            var pnlForm = new Guna2Panel
            {
                Dock = DockStyle.Left,
                Width = 315,
                FillColor = EstiloUI.BlancoTarjeta,
                BorderColor = EstiloUI.BordeSuave,
                BorderThickness = 1,
                BorderRadius = 12
            };

            var lblTitulo = new Label
            {
                Text = "Datos del Usuario",
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = EstiloUI.TextoPrincipal,
                BackColor = EstiloUI.BlancoTarjeta,
                AutoSize = true,
                Location = new Point(20, 16)
            };

            var lblSub = new Label
            {
                Text = "Selecciona una fila para editar o eliminar",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = EstiloUI.TextoSecundario,
                BackColor = EstiloUI.BlancoTarjeta,
                AutoSize = true,
                Location = new Point(20, 42)
            };

            var lblNom = CrearEtiqueta("Nombre completo", 70);
            txtNombreCompleto = CrearCajaTexto("Ej. Dra. Ana Martínez", 90);

            var lblUser = CrearEtiqueta("Usuario de acceso", 134);
            txtUsername = CrearCajaTexto("Ej. amartinez", 154);

            var lblPass = CrearEtiqueta("Contraseña", 198);
            txtPassword = CrearCajaTexto("Vacío si no cambia al editar", 218);
            txtPassword.UseSystemPasswordChar = true;

            var lblRol = CrearEtiqueta("Rol y permisos", 262);
            cmbRol = new Guna2ComboBox
            {
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = EstiloUI.TextoPrincipal,
                FillColor = Color.FromArgb(248, 250, 252),
                BorderColor = EstiloUI.BordeSuave,
                Size = new Size(275, 36),
                Location = new Point(20, 282),
                BorderRadius = 8,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbRol.Items.AddRange(new object[] { "ADMIN", "OPERADOR", "CONSULTA" });
            cmbRol.SelectedIndex = 1;

            chkActivo = new Guna2CheckBox
            {
                Text = "Cuenta activa (permitir acceso)",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = EstiloUI.TextoPrincipal,
                BackColor = EstiloUI.BlancoTarjeta,
                Checked = true,
                Location = new Point(20, 328),
                AutoSize = true
            };
            chkActivo.CheckedState.FillColor = EstiloUI.PrimarioTeal;

            btnGuardar = new Guna2Button
            {
                Text = "Registrar Usuario Nuevo",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                FillColor = EstiloUI.PrimarioTeal,
                ForeColor = Color.White,
                Size = new Size(275, 38),
                Location = new Point(20, 362),
                BorderRadius = 8,
                Cursor = Cursors.Hand
            };
            btnGuardar.HoverState.FillColor = EstiloUI.PrimarioHover;
            btnGuardar.Click += BtnGuardar_Click;

            btnActualizar = new Guna2Button
            {
                Text = "Guardar Cambios",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                FillColor = EstiloUI.AzulAcento,
                ForeColor = Color.White,
                Size = new Size(275, 38),
                Location = new Point(20, 406),
                BorderRadius = 8,
                Enabled = false,
                Cursor = Cursors.Hand
            };
            btnActualizar.Click += BtnActualizar_Click;

            btnEliminar = new Guna2Button
            {
                Text = "Eliminar Usuario",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                FillColor = EstiloUI.PeligroRojo,
                ForeColor = Color.White,
                Size = new Size(275, 38),
                Location = new Point(20, 450),
                BorderRadius = 8,
                Enabled = false,
                Cursor = Cursors.Hand
            };
            btnEliminar.HoverState.FillColor = Color.FromArgb(185, 28, 28);
            btnEliminar.Click += BtnEliminar_Click;

            btnLimpiar = new Guna2Button
            {
                Text = "Limpiar Selección",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                FillColor = Color.FromArgb(241, 245, 249),
                ForeColor = EstiloUI.TextoSecundario,
                Size = new Size(275, 34),
                Location = new Point(20, 494),
                BorderRadius = 8,
                Cursor = Cursors.Hand
            };
            btnLimpiar.Click += (s, e) => LimpiarFormulario();

            pnlForm.Controls.AddRange(new Control[]
            {
                lblTitulo, lblSub, lblNom, txtNombreCompleto, lblUser, txtUsername,
                lblPass, txtPassword, lblRol, cmbRol, chkActivo,
                btnGuardar, btnActualizar, btnEliminar, btnLimpiar
            });

            // 2. Separador entre tarjetas
            var separador = new Panel
            {
                Dock = DockStyle.Left,
                Width = 16,
                BackColor = Color.Transparent
            };

            // 3. Panel derecho adaptable: ocupa exactamente el ancho visible restante
            var pnlTabla = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                FillColor = EstiloUI.BlancoTarjeta,
                BorderColor = EstiloUI.BordeSuave,
                BorderThickness = 1,
                BorderRadius = 12,
                Padding = new Padding(16)
            };

            var pnlTopTabla = new Panel
            {
                Dock = DockStyle.Top,
                Height = 48,
                BackColor = EstiloUI.BlancoTarjeta
            };

            var lblLista = new Label
            {
                Text = "Usuarios Registrados",
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                ForeColor = EstiloUI.TextoPrincipal,
                BackColor = EstiloUI.BlancoTarjeta,
                AutoSize = true,
                Location = new Point(0, 10)
            };

            txtBuscarUsuario = new Guna2TextBox
            {
                PlaceholderText = "Buscar usuario o rol...",
                Font = new Font("Segoe UI", 9.5f),
                FillColor = Color.FromArgb(248, 250, 252),
                BorderColor = EstiloUI.BordeSuave,
                Dock = DockStyle.Right,
                Width = 220,
                BorderRadius = 8
            };
            txtBuscarUsuario.TextChanged += (s, e) => FiltrarTablaLocal();

            pnlTopTabla.Controls.Add(lblLista);
            pnlTopTabla.Controls.Add(txtBuscarUsuario);

            var pnlEspacioTabla = new Panel
            {
                Dock = DockStyle.Top,
                Height = 10,
                BackColor = EstiloUI.BlancoTarjeta
            };

            dgvUsuarios = new Guna2DataGridView
            {
                Dock = DockStyle.Fill
            };
            EstiloUI.EstilizarTabla(dgvUsuarios);
            dgvUsuarios.ScrollBars = ScrollBars.Both;
            dgvUsuarios.CellClick += DgvUsuarios_CellClick;

            // Orden de agregado para Dock interno: Fill primero, Top después
            pnlTabla.Controls.Add(dgvUsuarios);
            pnlTabla.Controls.Add(pnlEspacioTabla);
            pnlTabla.Controls.Add(pnlTopTabla);

            // Orden de agregado para Dock principal: Fill primero, Left después
            this.Controls.Add(pnlTabla);
            this.Controls.Add(separador);
            this.Controls.Add(pnlForm);
        }

        private Label CrearEtiqueta(string texto, int y)
        {
            return new Label
            {
                Text = texto,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = EstiloUI.TextoPrincipal,
                BackColor = EstiloUI.BlancoTarjeta,
                AutoSize = true,
                Location = new Point(20, y)
            };
        }

        private Guna2TextBox CrearCajaTexto(string placeholder, int y)
        {
            var txt = new Guna2TextBox
            {
                PlaceholderText = placeholder,
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = EstiloUI.TextoPrincipal,
                FillColor = Color.FromArgb(248, 250, 252),
                BorderColor = EstiloUI.BordeSuave,
                Size = new Size(275, 36),
                Location = new Point(20, y),
                BorderRadius = 8
            };
            txt.FocusedState.BorderColor = EstiloUI.PrimarioTeal;
            return txt;
        }

        private void CargarUsuarios()
        {
            try
            {
                _listaUsuarios = _usuarioRepo.ObtenerTodos();
                EnlazarTabla(_listaUsuarios);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar usuarios:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FiltrarTablaLocal()
        {
            string filtro = txtBuscarUsuario.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(filtro))
            {
                EnlazarTabla(_listaUsuarios);
                return;
            }

            var filtrados = _listaUsuarios.Where(u =>
                u.NombreCompleto.ToLower().Contains(filtro) ||
                u.Username.ToLower().Contains(filtro) ||
                u.Rol.ToLower().Contains(filtro)).ToList();

            EnlazarTabla(filtrados);
        }

        private void EnlazarTabla(List<Usuario> datos)
        {
            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = datos;

            if (dgvUsuarios.Columns["PasswordHash"] != null)
                dgvUsuarios.Columns["PasswordHash"].Visible = false;

            if (dgvUsuarios.Columns["IdUsuario"] != null)
            {
                dgvUsuarios.Columns["IdUsuario"].HeaderText = "ID";
                dgvUsuarios.Columns["IdUsuario"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvUsuarios.Columns["NombreCompleto"] != null)
                dgvUsuarios.Columns["NombreCompleto"].HeaderText = "Nombre Completo";

            if (dgvUsuarios.Columns["Username"] != null)
                dgvUsuarios.Columns["Username"].HeaderText = "Usuario";

            if (dgvUsuarios.Columns["Rol"] != null)
            {
                dgvUsuarios.Columns["Rol"].HeaderText = "Rol";
                dgvUsuarios.Columns["Rol"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvUsuarios.Columns["Estado"] != null)
            {
                dgvUsuarios.Columns["Estado"].HeaderText = "Activo";
                dgvUsuarios.Columns["Estado"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvUsuarios.Columns["FechaCreacion"] != null)
            {
                dgvUsuarios.Columns["FechaCreacion"].HeaderText = "Fecha de Registro";
                dgvUsuarios.Columns["FechaCreacion"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            dgvUsuarios.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }

        private void DgvUsuarios_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvUsuarios.Rows[e.RowIndex].DataBoundItem is Usuario seleccionado)
            {
                _idUsuarioSeleccionado = seleccionado.IdUsuario;
                txtNombreCompleto.Text = seleccionado.NombreCompleto;
                txtUsername.Text = seleccionado.Username;
                txtPassword.Clear();
                cmbRol.SelectedItem = seleccionado.Rol;
                chkActivo.Checked = seleccionado.Estado;

                btnGuardar.Enabled = false;
                btnActualizar.Enabled = true;
                btnEliminar.Enabled = true;
            }
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreCompleto.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Completa nombre, usuario y contraseña para registrar una cuenta nueva.",
                    "Campos requeridos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var nuevo = new Usuario
                {
                    NombreCompleto = txtNombreCompleto.Text,
                    Username = txtUsername.Text,
                    PasswordHash = SeguridadService.EncriptarSHA256(txtPassword.Text),
                    Rol = cmbRol.SelectedItem?.ToString() ?? "CONSULTA",
                    Estado = chkActivo.Checked
                };

                _usuarioRepo.CrearUsuario(nuevo);
                MessageBox.Show("Usuario registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarUsuarios();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("Ese nombre de usuario ya existe. Elige otro.", "Usuario duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar usuario:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnActualizar_Click(object? sender, EventArgs e)
        {
            if (_idUsuarioSeleccionado == 0) return;

            if (string.IsNullOrWhiteSpace(txtNombreCompleto.Text) || string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("El nombre completo y el username no pueden quedar vacíos.",
                    "Campos requeridos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (SesionActual.Usuario != null && _idUsuarioSeleccionado == SesionActual.Usuario.IdUsuario && !chkActivo.Checked)
            {
                MessageBox.Show("No puedes desactivar tu propia cuenta mientras tienes la sesión abierta.",
                    "Operación no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                chkActivo.Checked = true;
                return;
            }

            try
            {
                var actualizado = new Usuario
                {
                    IdUsuario = _idUsuarioSeleccionado,
                    NombreCompleto = txtNombreCompleto.Text,
                    Username = txtUsername.Text,
                    Rol = cmbRol.SelectedItem?.ToString() ?? "CONSULTA",
                    Estado = chkActivo.Checked
                };

                string? nuevoHash = string.IsNullOrWhiteSpace(txtPassword.Text)
                    ? null
                    : SeguridadService.EncriptarSHA256(txtPassword.Text);

                _usuarioRepo.ActualizarUsuario(actualizado, nuevoHash);
                MessageBox.Show("Usuario actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarUsuarios();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("Ese nombre de usuario ya está en uso por otra cuenta.", "Usuario duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar usuario:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (_idUsuarioSeleccionado == 0) return;

            if (SesionActual.Usuario != null && _idUsuarioSeleccionado == SesionActual.Usuario.IdUsuario)
            {
                MessageBox.Show("No puedes eliminar tu propia cuenta mientras tienes la sesión abierta.",
                    "Operación no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmar = MessageBox.Show(
                $"¿Estás seguro de eliminar permanentemente al usuario '{txtUsername.Text}'?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmar != DialogResult.Yes) return;

            try
            {
                _usuarioRepo.EliminarUsuario(_idUsuarioSeleccionado);
                MessageBox.Show("Usuario eliminado correctamente.", "Eliminado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarUsuarios();
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                MessageBox.Show(
                    "No se puede eliminar este usuario porque ya tiene movimientos registrados en el inventario.\n\nPor integridad de datos, desmarca la casilla 'Cuenta activa' y haz clic en 'Guardar Cambios'.",
                    "Usuario con historial",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar usuario:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarFormulario()
        {
            _idUsuarioSeleccionado = 0;
            txtNombreCompleto.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            cmbRol.SelectedIndex = 1;
            chkActivo.Checked = true;

            btnGuardar.Enabled = true;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
            txtNombreCompleto.Focus();
        }
    }
}