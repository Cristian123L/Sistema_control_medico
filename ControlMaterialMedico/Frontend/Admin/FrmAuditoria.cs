using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using ControlMaterialMedico.DataBase;

namespace ControlMaterialMedico.Frontend.Admin
{
    public class FrmAuditoria : Form
    {
        private Guna2ComboBox cmbTabla = null!;
        private Guna2ComboBox cmbOperacion = null!;
        private Guna2Button btnActualizar = null!;
        private Guna2DataGridView dgvAuditoria = null!;

        private readonly AuditoriaRepository _auditoriaRepo = new AuditoriaRepository();

        public FrmAuditoria()
        {
            CrearInterfazProgramaticamente();
            CargarAuditoria();
        }

        private void CrearInterfazProgramaticamente()
        {
            this.BackColor = Color.FromArgb(240, 244, 248);

            // Barra superior de filtros
            var pnlFiltros = new Guna2Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                FillColor = Color.White,
                BorderRadius = 10
            };

            var lblTabla = new Label
            {
                Text = "Tabla:",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                BackColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 22)
            };

            cmbTabla = new Guna2ComboBox
            {
                Size = new Size(160, 36),
                Location = new Point(75, 14),
                BorderRadius = 8,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbTabla.Items.AddRange(new object[] { "TODAS", "lotes", "materiales" });
            cmbTabla.SelectedIndex = 0;
            cmbTabla.SelectedIndexChanged += (s, e) => CargarAuditoria();

            var lblOperacion = new Label
            {
                Text = "Operación:",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                BackColor = Color.White,
                AutoSize = true,
                Location = new Point(260, 22)
            };

            cmbOperacion = new Guna2ComboBox
            {
                Size = new Size(150, 36),
                Location = new Point(345, 14),
                BorderRadius = 8,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbOperacion.Items.AddRange(new object[] { "TODAS", "INSERT", "UPDATE", "DELETE" });
            cmbOperacion.SelectedIndex = 0;
            cmbOperacion.SelectedIndexChanged += (s, e) => CargarAuditoria();

            btnActualizar = new Guna2Button
            {
                Text = "Refrescar Bitácora",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                FillColor = Color.FromArgb(15, 76, 129),
                ForeColor = Color.White,
                Size = new Size(165, 36),
                Location = new Point(520, 14),
                BorderRadius = 8,
                Cursor = Cursors.Hand
            };
            btnActualizar.Click += (s, e) => CargarAuditoria();

            pnlFiltros.Controls.AddRange(new Control[]
            {
                lblTabla, cmbTabla, lblOperacion, cmbOperacion, btnActualizar
            });

            // Tabla de auditoría
            var pnlGrid = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                FillColor = Color.White,
                BorderRadius = 10,
                Padding = new Padding(12)
            };

            dgvAuditoria = new Guna2DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };

            pnlGrid.Controls.Add(dgvAuditoria);

            var separador = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = Color.Transparent };

            this.Controls.Add(pnlGrid);
            this.Controls.Add(separador);
            this.Controls.Add(pnlFiltros);
        }

        private void CargarAuditoria()
        {
            try
            {
                string tabla = cmbTabla.SelectedItem?.ToString() ?? "TODAS";
                string operacion = cmbOperacion.SelectedItem?.ToString() ?? "TODAS";

                dgvAuditoria.DataSource = _auditoriaRepo.ObtenerRegistros(tabla, operacion);

                if (dgvAuditoria.Columns["IdAuditoria"] != null)
                {
                    dgvAuditoria.Columns["IdAuditoria"].HeaderText = "ID";
                    dgvAuditoria.Columns["IdAuditoria"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
                if (dgvAuditoria.Columns["TablaAfectada"] != null)
                    dgvAuditoria.Columns["TablaAfectada"].HeaderText = "Tabla";
                if (dgvAuditoria.Columns["Operacion"] != null)
                    dgvAuditoria.Columns["Operacion"].HeaderText = "Operación";
                if (dgvAuditoria.Columns["FechaHora"] != null)
                    dgvAuditoria.Columns["FechaHora"].HeaderText = "Fecha y Hora";
                if (dgvAuditoria.Columns["UsuarioBd"] != null)
                    dgvAuditoria.Columns["UsuarioBd"].HeaderText = "Usuario BD";
                if (dgvAuditoria.Columns["DatosAnteriores"] != null)
                    dgvAuditoria.Columns["DatosAnteriores"].HeaderText = "Valores Anteriores";
                if (dgvAuditoria.Columns["DatosNuevos"] != null)
                    dgvAuditoria.Columns["DatosNuevos"].HeaderText = "Valores Nuevos";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la bitácora de auditoría:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}