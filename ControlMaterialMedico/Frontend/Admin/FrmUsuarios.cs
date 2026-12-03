using System;
using System.Drawing;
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

        private Guna2Button btnGuardar = null!;
        private Guna2Button btnActualizar = null!;
        private Guna2Button btnLimpiar = null!;
        private Guna2DataGridView dgvUsuarios = null!;

        private readonly UsuarioRepository _usuarioRepo = new UsuarioRepository();
        private int _idUsuarioSeleccionado = 0;

        public FrmUsuarios()
        {
            CrearInterfazProgramaticamente();
            CargarUsuarios();
        }

        private void CrearInterfazProgramaticamente()
        {
            this.BackColor = Color.FromArgb(240, 244, 248);

            // Panel izquierdo: Formulario de captura
            var pnlForm = new Guna2Panel
            {
                Location = new Point(10, 10),
                Size = new Size(340, 560),
                FillColor = Color.White,
                BorderRadius = 12
            };

            var lblTitulo = new Label
            {
                Text = "Datos del Usuario",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 76, 129),
                BackColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            txtNombreCompleto = new Guna2TextBox
            {
                PlaceholderText = "Nombre completo",
                Font = new Font("Segoe UI", 10),
                Size = new Size(300, 38),
                Location = new Point(20, 60),
                BorderRadius = 8
            };

            txtUsername = new Guna2TextBox
            {
                PlaceholderText = "Nombre de usuario (login)",
                Font = new Font("Segoe UI", 10),
                Size = new Size(300, 38),
                Location = new Point(20, 110),
                BorderRadius = 8
            };

            txtPassword = new Guna2TextBox
            {
                PlaceholderText = "Contraseña (vacío si no cambia al editar)",
                Font = new Font("Segoe UI", 10),
                Size = new Size(300, 38),
                Location = new Point(20, 160),
                BorderRadius = 8,
                UseSystemPasswordChar = true
            };

            var lblRol = new Label
            {
                Text = "Rol de acceso:",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 70, 80),
                BackColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 212)
            };

            cmbRol = new Guna2ComboBox
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(300, 38),
                Location = new Point(20, 235),
                BorderRadius = 8,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbRol.Items.AddRange(new object[] { "ADMIN", "OPERADOR", "CONSULTA" });
            cmbRol.SelectedIndex = 1; // OPERADOR por defecto

            chkActivo = new Guna2CheckBox
            {
                Text = "Cuenta activa (puede iniciar sesión)",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(40, 50, 60),
                BackColor = Color.White,
                Checked = true,
                Location = new Point(20, 290),
                AutoSize = true
            };

            btnGuardar = new Guna2Button
            {
                Text = "Registrar Nuevo",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FillColor = Color.FromArgb(15, 76, 129),
                ForeColor = Color.White,
                Size = new Size(300, 40),
                Location = new Point(20, 340),
                BorderRadius = 8,
                Cursor = Cursors.Hand
            };
            btnGuardar.Click += BtnGuardar_Click;

            btnActualizar = new Guna2Button
            {
                Text = "Guardar Cambios",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FillColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                Size = new Size(300, 40),
                Location = new Point(20, 390),
                BorderRadius = 8,
                Enabled = false,
                Cursor = Cursors.Hand
            };
            btnActualizar.Click += BtnActualizar_Click;

            btnLimpiar = new Guna2Button
            {
                Text = "Limpiar / Cancelar",
                Font = new Font("Segoe UI", 9.5f),
                FillColor = Color.FromArgb(220, 225, 230),
                ForeColor = Color.FromArgb(50, 60, 70),
                Size = new Size(300, 38),
                Location = new Point(20, 440),
                BorderRadius = 8,
                Cursor = Cursors.Hand
            };
            btnLimpiar.Click += (s, e) => LimpiarFormulario();

            pnlForm.Controls.AddRange(new Control[]
            {
                lblTitulo, txtNombreCompleto, txtUsername, txtPassword,
                lblRol, cmbRol, chkActivo, btnGuardar, btnActualizar, btnLimpiar
            });

            // Panel derecho: Tabla de usuarios
            var pnlTabla = new Guna2Panel
            {
                Location = new Point(365, 10),
                Size = new Size(540, 560),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                FillColor = Color.White,
                BorderRadius = 12,
                Padding = new Padding(15)
            };

            dgvUsuarios = new Guna2DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };
            dgvUsuarios.CellClick += DgvUsuarios_CellClick;

            pnlTabla.Controls.Add(dgvUsuarios);

            this.Controls.Add(pnlForm);
            this.Controls.Add(pnlTabla);
        }

        private void CargarUsuarios()
        {
            try
            {
                dgvUsuarios.DataSource = _usuarioRepo.ObtenerTodos();

                if (dgvUsuarios.Columns["PasswordHash"] != null)
                    dgvUsuarios.Columns["PasswordHash"].Visible = false;

                if (dgvUsuarios.Columns["IdUsuario"] != null)
                    dgvUsuarios.Columns["IdUsuario"].HeaderText = "ID";

                if (dgvUsuarios.Columns["NombreCompleto"] != null)
                    dgvUsuarios.Columns["NombreCompleto"].HeaderText = "Nombre Completo";

                if (dgvUsuarios.Columns["FechaCreacion"] != null)
                    dgvUsuarios.Columns["FechaCreacion"].HeaderText = "Fecha Registro";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar usuarios:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
            }
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreCompleto.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Para registrar un usuario nuevo debes llenar nombre, usuario y contraseña.",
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

            // Evitar que el administrador actual se desactive a sí mismo por accidente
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
            txtNombreCompleto.Focus();
        }
    }
}