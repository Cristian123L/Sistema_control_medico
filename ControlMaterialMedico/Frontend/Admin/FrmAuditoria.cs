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
        private Label lblContador = null!;
        private Guna2DataGridView dgvAuditoria = null!;

        private readonly AuditoriaRepository _auditoriaRepo = new AuditoriaRepository();

        public FrmAuditoria()
        {
            CrearInterfazProgramaticamente();
            CargarAuditoria();
        }

        private void CrearInterfazProgramaticamente()
        {
            this.BackColor = EstiloUI.FondoApp;

            // Barra superior de filtros
            var pnlFiltros = new Guna2Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                FillColor = EstiloUI.BlancoTarjeta,
                BorderColor = EstiloUI.BordeSuave,
                BorderThickness = 1,
                BorderRadius = 12
            };

            var lblTabla = new Label
            {
                Text = "Tabla afectada:",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = EstiloUI.TextoPrincipal,
                BackColor = EstiloUI.BlancoTarjeta,
                AutoSize = true,
                Location = new Point(20, 23)
            };

            cmbTabla = new Guna2ComboBox
            {
                Font = new Font("Segoe UI", 9.5f),
                FillColor = Color.FromArgb(248, 250, 252),
                BorderColor = EstiloUI.BordeSuave,
                Size = new Size(160, 38),
                Location = new Point(125, 15),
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
                ForeColor = EstiloUI.TextoPrincipal,
                BackColor = EstiloUI.BlancoTarjeta,
                AutoSize = true,
                Location = new Point(310, 23)
            };

            cmbOperacion = new Guna2ComboBox
            {
                Font = new Font("Segoe UI", 9.5f),
                FillColor = Color.FromArgb(248, 250, 252),
                BorderColor = EstiloUI.BordeSuave,
                Size = new Size(145, 38),
                Location = new Point(392, 15),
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
                FillColor = EstiloUI.PrimarioTeal,
                ForeColor = Color.White,
                Size = new Size(165, 38),
                Location = new Point(560, 15),
                BorderRadius = 8,
                Cursor = Cursors.Hand
            };
            btnActualizar.HoverState.FillColor = EstiloUI.PrimarioHover;
            btnActualizar.Click += (s, e) => CargarAuditoria();

            lblContador = new Label
            {
                Text = "0 eventos",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = EstiloUI.TextoSecundario,
                BackColor = EstiloUI.BlancoTarjeta,
                TextAlign = ContentAlignment.MiddleRight,
                Size = new Size(160, 28),
                Location = new Point(740, 20),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            pnlFiltros.Controls.AddRange(new Control[]
            {
                lblTabla, cmbTabla, lblOperacion, cmbOperacion, btnActualizar, lblContador
            });

            // Contenedor de la tabla
            var pnlGrid = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                FillColor = EstiloUI.BlancoTarjeta,
                BorderColor = EstiloUI.BordeSuave,
                BorderThickness = 1,
                BorderRadius = 12,
                Padding = new Padding(14)
            };

            dgvAuditoria = new Guna2DataGridView { Dock = DockStyle.Fill };
            EstiloUI.EstilizarTabla(dgvAuditoria);
            dgvAuditoria.CellFormatting += DgvAuditoria_CellFormatting;

            pnlGrid.Controls.Add(dgvAuditoria);

            var separador = new Panel { Dock = DockStyle.Top, Height = 14, BackColor = Color.Transparent };

            this.Controls.Add(pnlGrid);
            this.Controls.Add(separador);
            this.Controls.Add(pnlFiltros);
        }

        private void DgvAuditoria_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvAuditoria.Columns[e.ColumnIndex].Name == "Operacion" && e.Value != null)
            {
                string op = e.Value.ToString() ?? "";
                e.CellStyle!.Font = new Font("Segoe UI", 9f, FontStyle.Bold);

                if (op == "INSERT")
                    e.CellStyle.ForeColor = Color.FromArgb(22, 163, 74);
                else if (op == "UPDATE")
                    e.CellStyle.ForeColor = EstiloUI.AzulAcento;
                else if (op == "DELETE")
                    e.CellStyle.ForeColor = EstiloUI.PeligroRojo;
            }
        }

        private void CargarAuditoria()
        {
            try
            {
                string tabla = cmbTabla.SelectedItem?.ToString() ?? "TODAS";
                string operacion = cmbOperacion.SelectedItem?.ToString() ?? "TODAS";

                var registros = _auditoriaRepo.ObtenerRegistros(tabla, operacion);
                dgvAuditoria.DataSource = registros;
                lblContador.Text = $"{registros.Count} evento(s)";

                if (dgvAuditoria.Columns["IdAuditoria"] != null)
                {
                    dgvAuditoria.Columns["IdAuditoria"].HeaderText = "ID";
                    dgvAuditoria.Columns["IdAuditoria"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
                if (dgvAuditoria.Columns["TablaAfectada"] != null)
                {
                    dgvAuditoria.Columns["TablaAfectada"].HeaderText = "Tabla";
                    dgvAuditoria.Columns["TablaAfectada"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
                if (dgvAuditoria.Columns["Operacion"] != null)
                {
                    dgvAuditoria.Columns["Operacion"].HeaderText = "Operación";
                    dgvAuditoria.Columns["Operacion"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
                if (dgvAuditoria.Columns["FechaHora"] != null)
                {
                    dgvAuditoria.Columns["FechaHora"].HeaderText = "Fecha y Hora";
                    dgvAuditoria.Columns["FechaHora"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
                if (dgvAuditoria.Columns["UsuarioBd"] != null)
                {
                    dgvAuditoria.Columns["UsuarioBd"].HeaderText = "Usuario BD";
                    dgvAuditoria.Columns["UsuarioBd"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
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