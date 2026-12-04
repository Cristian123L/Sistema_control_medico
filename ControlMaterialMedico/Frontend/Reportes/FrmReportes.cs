using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using ControlMaterialMedico.DataBase;

namespace ControlMaterialMedico.Frontend.Reportes
{
    public class FrmReportes : Form
    {
        private readonly ReporteRepository _reportesRepo = new ReporteRepository();

        private Label lblKpiConsumo = null!;
        private Label lblKpiStockBajo = null!;
        private Label lblKpiCaducidad = null!;

        private Guna2Button btnRepConsumo = null!;
        private Guna2Button btnRepAgotarse = null!;
        private Guna2Button btnRepCaducidad = null!;
        private Guna2Button btnActualizar = null!;
        private Guna2Button btnExportarCsv = null!;

        private Label lblTituloReporte = null!;
        private Label lblSubtituloReporte = null!;
        private Guna2DataGridView dgvReporte = null!;

        private int _reporteActivo = 1;

        public FrmReportes()
        {
            ConstruirInterfaz();
            CargarKpis();
            MostrarReporte(1);
        }

        private void ConstruirInterfaz()
        {
            this.BackColor = EstiloUI.FondoApp;
            this.FormBorderStyle = FormBorderStyle.None;

            // =========================================================================
            // 1. FILA SUPERIOR: 3 TARJETAS DE INDICADORES (KPIs)
            // =========================================================================
            var pnlKpis = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 104,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = EstiloUI.FondoApp,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            pnlKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            pnlKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            pnlKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));

            var card1 = CrearTarjetaKpi("UNIDADES SURTIDAS (SALIDAS)", out lblKpiConsumo, EstiloUI.AzulAcento, new Padding(0, 0, 10, 0));
            var card2 = CrearTarjetaKpi("MATERIALES POR REPONER", out lblKpiStockBajo, EstiloUI.PeligroRojo, new Padding(5, 0, 5, 0));
            var card3 = CrearTarjetaKpi("LOTES EN RIESGO / CADUCADOS", out lblKpiCaducidad, Color.DarkOrange, new Padding(10, 0, 0, 0));

            pnlKpis.Controls.Add(card1, 0, 0);
            pnlKpis.Controls.Add(card2, 1, 0);
            pnlKpis.Controls.Add(card3, 2, 0);

            // =========================================================================
            // 2. BARRA DE SELECTORES DE REPORTES AVANZADOS
            // =========================================================================
            var cardBarra = new Guna2Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                FillColor = EstiloUI.BlancoTarjeta,
                BorderColor = EstiloUI.BordeSuave,
                BorderThickness = 1,
                BorderRadius = 12
            };

            btnRepConsumo = CrearBotonFiltro("1. Mayor Consumo (Salidas)", 14, true);
            btnRepConsumo.Click += (s, e) => MostrarReporte(1);

            btnRepAgotarse = CrearBotonFiltro("2. Próximos a Agotarse", 242, false);
            btnRepAgotarse.Click += (s, e) => MostrarReporte(2);

            btnRepCaducidad = CrearBotonFiltro("3. Caducidades (<= 30 días)", 458, false);
            btnRepCaducidad.Click += (s, e) => MostrarReporte(3);

            btnExportarCsv = new Guna2Button
            {
                Text = "Exportar CSV",
                Size = new Size(125, 38),
                Location = new Point(710, 13),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BorderRadius = 8,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                FillColor = EstiloUI.SidebarBoton,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnExportarCsv.Click += BtnExportarCsv_Click;

            btnActualizar = new Guna2Button
            {
                Text = "Actualizar",
                Size = new Size(110, 38),
                Location = new Point(843, 13),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BorderRadius = 8,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                FillColor = EstiloUI.PrimarioTeal,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                HoverState = { FillColor = EstiloUI.PrimarioHover }
            };
            btnActualizar.Click += (s, e) =>
            {
                CargarKpis();
                MostrarReporte(_reporteActivo);
            };

            cardBarra.Controls.AddRange(new Control[]
            {
                btnRepConsumo, btnRepAgotarse, btnRepCaducidad, btnExportarCsv, btnActualizar
            });

            // =========================================================================
            // 3. TARJETA PRINCIPAL DE RESULTADOS (TABLA)
            // =========================================================================
            var cardTabla = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                FillColor = EstiloUI.BlancoTarjeta,
                BorderColor = EstiloUI.BordeSuave,
                BorderThickness = 1,
                BorderRadius = 12,
                Padding = new Padding(16)
            };

            lblTituloReporte = new Label
            {
                Text = "Reporte de Materiales con Mayor Consumo",
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = EstiloUI.TextoPrincipal,
                BackColor = EstiloUI.BlancoTarjeta,
                Dock = DockStyle.Top,
                Height = 28
            };

            lblSubtituloReporte = new Label
            {
                Text = "Consulta SQL con JOIN de 5 tablas, agrupación GROUP BY, HAVING y cálculo porcentual mediante subconsulta.",
                Font = new Font("Segoe UI", 9f, FontStyle.Regular),
                ForeColor = EstiloUI.TextoSecundario,
                BackColor = EstiloUI.BlancoTarjeta,
                Dock = DockStyle.Top,
                Height = 24
            };

            dgvReporte = new Guna2DataGridView
            {
                Dock = DockStyle.Fill
            };
            EstiloUI.EstilizarTabla(dgvReporte);
            dgvReporte.CellFormatting += DgvReporte_CellFormatting;

            cardTabla.Controls.Add(dgvReporte);
            cardTabla.Controls.Add(lblSubtituloReporte);
            cardTabla.Controls.Add(lblTituloReporte);

            var espaciador1 = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = EstiloUI.FondoApp };
            var espaciador2 = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = EstiloUI.FondoApp };

            this.Controls.Add(cardTabla);
            this.Controls.Add(espaciador2);
            this.Controls.Add(cardBarra);
            this.Controls.Add(espaciador1);
            this.Controls.Add(pnlKpis);
        }

        private Panel CrearTarjetaKpi(string titulo, out Label lblValor, Color colorAcento, Padding margen)
        {
            var wrapper = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = margen,
                BackColor = EstiloUI.FondoApp
            };

            var card = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                FillColor = EstiloUI.BlancoTarjeta,
                BorderColor = EstiloUI.BordeSuave,
                BorderThickness = 1,
                BorderRadius = 12
            };

            var barraColor = new Panel
            {
                Dock = DockStyle.Left,
                Width = 6,
                BackColor = colorAcento
            };

            var lblTit = new Label
            {
                Text = titulo,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = EstiloUI.TextoSecundario,
                BackColor = EstiloUI.BlancoTarjeta,
                AutoSize = true,
                Location = new Point(18, 16)
            };

            lblValor = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = colorAcento,
                BackColor = EstiloUI.BlancoTarjeta,
                AutoSize = true,
                Location = new Point(18, 42)
            };

            card.Controls.Add(lblValor);
            card.Controls.Add(lblTit);
            card.Controls.Add(barraColor);
            wrapper.Controls.Add(card);

            return wrapper;
        }

        private Guna2Button CrearBotonFiltro(string texto, int x, bool activo)
        {
            return new Guna2Button
            {
                Text = texto,
                Location = new Point(x, 13),
                Size = new Size(216, 38),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                FillColor = activo ? EstiloUI.PrimarioTeal : EstiloUI.FondoApp,
                ForeColor = activo ? Color.White : EstiloUI.TextoPrincipal,
                Cursor = Cursors.Hand
            };
        }

        private void CargarKpis()
        {
            try
            {
                var (salidas, criticos, riesgo) = _reportesRepo.ObtenerResumenKpis();
                lblKpiConsumo.Text = salidas.ToString("N0");
                lblKpiStockBajo.Text = criticos.ToString("N0");
                lblKpiCaducidad.Text = riesgo.ToString("N0");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar indicadores:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarReporte(int opcion)
        {
            _reporteActivo = opcion;

            btnRepConsumo.FillColor = (opcion == 1) ? EstiloUI.PrimarioTeal : EstiloUI.FondoApp;
            btnRepConsumo.ForeColor = (opcion == 1) ? Color.White : EstiloUI.TextoPrincipal;

            btnRepAgotarse.FillColor = (opcion == 2) ? EstiloUI.PeligroRojo : EstiloUI.FondoApp;
            btnRepAgotarse.ForeColor = (opcion == 2) ? Color.White : EstiloUI.TextoPrincipal;

            btnRepCaducidad.FillColor = (opcion == 3) ? Color.DarkOrange : EstiloUI.FondoApp;
            btnRepCaducidad.ForeColor = (opcion == 3) ? Color.White : EstiloUI.TextoPrincipal;

            try
            {
                DataTable tabla;
                if (opcion == 1)
                {
                    lblTituloReporte.Text = "Ranking de Materiales con Mayor Consumo (Salidas)";
                    lblSubtituloReporte.Text = "Cruza movimientos, lotes, materiales, categorías y usuarios con SUM, COUNT, GROUP BY, HAVING y subconsulta.";
                    tabla = _reportesRepo.ObtenerMaterialesMayorConsumo();
                }
                else if (opcion == 2)
                {
                    lblTituloReporte.Text = "Alertas de Reposición: Materiales Próximos a Agotarse";
                    lblSubtituloReporte.Text = "Materiales cuyo stock vigente (fn_stock_disponible_material) es menor o igual a su stock mínimo.";
                    tabla = _reportesRepo.ObtenerMaterialesProximosAgotarse();
                }
                else
                {
                    lblTituloReporte.Text = "Control de Caducidades: Lotes Vencidos o Próximos a Vencer (<= 30 días)";
                    lblSubtituloReporte.Text = "Calculado con fn_dias_para_caducar sobre lotes con existencias mayores a cero.";
                    tabla = _reportesRepo.ObtenerLotesProximosCaducar();
                }

                dgvReporte.DataSource = null;
                dgvReporte.DataSource = tabla;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar el reporte:\n{ex.Message}", "Error de Consulta",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvReporte_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            string col = dgvReporte.Columns[e.ColumnIndex].Name;
            string val = e.Value?.ToString() ?? string.Empty;

            if ((col == "Prioridad" || col == "Estado Caducidad") && !string.IsNullOrEmpty(val))
            {
                if (val == "AGOTADO" || val == "CADUCADO")
                {
                    e.CellStyle.ForeColor = EstiloUI.PeligroRojo;
                    e.CellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                }
                else if (val == "STOCK CRÍTICO" || val == "PRÓXIMO A CADUCAR")
                {
                    e.CellStyle.ForeColor = Color.DarkOrange;
                    e.CellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                }
            }
        }

        private void BtnExportarCsv_Click(object? sender, EventArgs e)
        {
            if (dgvReporte.DataSource is not DataTable dt || dt.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos en el reporte actual para exportar.", "Tabla vacía",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "Archivo CSV (*.csv)|*.csv",
                FileName = $"Reporte_MaterialMedico_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var sb = new StringBuilder();

                // Encabezados
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    sb.Append($"\"{dt.Columns[i].ColumnName}\"");
                    if (i < dt.Columns.Count - 1) sb.Append(',');
                }
                sb.AppendLine();

                // Filas
                foreach (DataRow row in dt.Rows)
                {
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        string celda = row[i]?.ToString()?.Replace("\"", "\"\"") ?? string.Empty;
                        sb.Append($"\"{celda}\"");
                        if (i < dt.Columns.Count - 1) sb.Append(',');
                    }
                    sb.AppendLine();
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Reporte exportado correctamente.", "Exportación Exitosa",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}