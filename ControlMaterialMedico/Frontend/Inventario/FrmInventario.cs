using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using ControlMaterialMedico.Backend;
using ControlMaterialMedico.DataBase;
using ControlMaterialMedico.Entities;

namespace ControlMaterialMedico.Frontend.Inventario
{
    public class FrmInventario : Form
    {
        private readonly InventarioRepository _inventarioRepo = new InventarioRepository();
        private readonly CatalogoAuxiliarRepository _catalogoRepo = new CatalogoAuxiliarRepository();

        private Material? _materialActual;
        private List<Lote> _lotesActuales = new List<Lote>();

        // Controles superiores (Lector de código de barras)
        private Guna2Panel cardEscaner = null!;
        private Guna2TextBox txtCodigoBarras = null!;
        private Guna2Button btnBuscarCodigo = null!;
        private Guna2Button btnVerCatalogo = null!;
        private Label lblMaterialTitulo = null!;
        private Label lblMaterialDetalle = null!;
        private Label lblStockBadge = null!;

        // Tabla de lotes / catálogo
        private Guna2Panel cardTabla = null!;
        private Label lblTituloTabla = null!;
        private Guna2DataGridView dgvDatos = null!;

        // Panel derecho de operaciones (Entradas/Salidas, Nuevo Lote, Nuevo Material)
        private Guna2Panel cardOperaciones = null!;
        private Guna2Button btnTabMovimiento = null!;
        private Guna2Button btnTabLote = null!;
        private Guna2Button btnTabMaterial = null!;

        private Panel pnlFormMovimiento = null!;
        private Label lblLoteSeleccionado = null!;
        private Guna2ComboBox cmbTipoMovimiento = null!;
        private Guna2NumericUpDown numCantidadMov = null!;
        private Guna2TextBox txtMotivoMov = null!;
        private Guna2Button btnEjecutarMovimiento = null!;

        private Panel pnlFormLote = null!;
        private Guna2ComboBox cmbMaterialLote = null!;
        private Guna2TextBox txtNumeroLote = null!;
        private Guna2DateTimePicker dtpCaducidad = null!;
        private Guna2NumericUpDown numCantidadLote = null!;
        private Guna2Button btnGuardarLote = null!;

        private Panel pnlFormMaterial = null!;
        private Guna2TextBox txtNuevoCodigo = null!;
        private Guna2TextBox txtNuevoNombre = null!;
        private Guna2ComboBox cmbCategoria = null!;
        private Guna2ComboBox cmbUnidadMedida = null!;
        private Guna2NumericUpDown numStockMinimo = null!;
        private Guna2TextBox txtNuevaDescripcion = null!;
        private Guna2Button btnGuardarMaterial = null!;

        public FrmInventario()
        {
            ConstruirInterfaz();
            CargarDatosIniciales();
            AplicarPermisosRol();
        }

        private void ConstruirInterfaz()
        {
            this.BackColor = EstiloUI.FondoApp;
            this.FormBorderStyle = FormBorderStyle.None;

            // =========================================================================
            // 1. TARJETA SUPERIOR: LECTOR DE CÓDIGO DE BARRAS Y FICHA DEL MATERIAL
            // =========================================================================
            cardEscaner = new Guna2Panel
            {
                Dock = DockStyle.Top,
                Height = 148,
                FillColor = EstiloUI.BlancoTarjeta,
                BorderColor = EstiloUI.BordeSuave,
                BorderThickness = 1,
                BorderRadius = 12,
                Padding = new Padding(18)
            };

            var lblTituloEscaner = new Label
            {
                Text = "Lector de Código de Barras (Escaneo Directo)",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = EstiloUI.TextoPrincipal,
                BackColor = EstiloUI.BlancoTarjeta,
                AutoSize = true,
                Location = new Point(18, 14)
            };

            txtCodigoBarras = new Guna2TextBox
            {
                Location = new Point(18, 42),
                Size = new Size(340, 40),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                PlaceholderText = "Escanea o escribe el código de barras...",
                BorderColor = EstiloUI.PrimarioTeal,
                FocusedState = { BorderColor = EstiloUI.AzulAcento }
            };
            txtCodigoBarras.KeyDown += TxtCodigoBarras_KeyDown;

            btnBuscarCodigo = new Guna2Button
            {
                Text = "Buscar Código",
                Location = new Point(368, 42),
                Size = new Size(135, 40),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                FillColor = EstiloUI.PrimarioTeal,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                HoverState = { FillColor = EstiloUI.PrimarioHover }
            };
            btnBuscarCodigo.Click += (s, e) => BuscarMaterialPorCodigo();

            btnVerCatalogo = new Guna2Button
            {
                Text = "Ver Catálogo Completo",
                Location = new Point(512, 42),
                Size = new Size(175, 40),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                FillColor = EstiloUI.SidebarBoton,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnVerCatalogo.Click += (s, e) => MostrarCatalogoGeneral();

            lblMaterialTitulo = new Label
            {
                Text = "Ningún material escaneado — Listo para lectura",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = EstiloUI.TextoPrincipal,
                BackColor = EstiloUI.BlancoTarjeta,
                AutoSize = true,
                Location = new Point(18, 92)
            };

            lblMaterialDetalle = new Label
            {
                Text = "Usa el lector físico sobre la etiqueta del insumo médico o consulta el catálogo completo.",
                Font = new Font("Segoe UI", 9f, FontStyle.Regular),
                ForeColor = EstiloUI.TextoSecundario,
                BackColor = EstiloUI.BlancoTarjeta,
                AutoSize = true,
                Location = new Point(18, 117)
            };

            lblStockBadge = new Label
            {
                Text = "STOCK VIGENTE: --",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = EstiloUI.PrimarioTeal,
                BackColor = Color.FromArgb(240, 253, 250),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(210, 38),
                Location = new Point(730, 43),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            cardEscaner.Controls.AddRange(new Control[]
            {
                lblTituloEscaner, txtCodigoBarras, btnBuscarCodigo, btnVerCatalogo,
                lblMaterialTitulo, lblMaterialDetalle, lblStockBadge
            });

            // =========================================================================
            // 2. PANEL DERECHO: OPERACIONES DE INVENTARIO (TRANSACCIONES Y ALTAS)
            // =========================================================================
            cardOperaciones = new Guna2Panel
            {
                Dock = DockStyle.Right,
                Width = 365,
                FillColor = EstiloUI.BlancoTarjeta,
                BorderColor = EstiloUI.BordeSuave,
                BorderThickness = 1,
                BorderRadius = 12
            };

            // Botones superiores tipo pestaña
            btnTabMovimiento = CrearBotonTab("Entrada / Salida", 12, true);
            btnTabLote = CrearBotonTab("+ Lote", 132, false);
            btnTabMaterial = CrearBotonTab("+ Material", 248, false);

            btnTabMovimiento.Click += (s, e) => MostrarSubFormulario(1);
            btnTabLote.Click += (s, e) => MostrarSubFormulario(2);
            btnTabMaterial.Click += (s, e) => MostrarSubFormulario(3);

            var separadorOps = new Panel
            {
                Location = new Point(12, 54),
                Size = new Size(340, 1),
                BackColor = EstiloUI.BordeSuave
            };

            ConstruirSubFormMovimiento();
            ConstruirSubFormLote();
            ConstruirSubFormMaterial();

            cardOperaciones.Controls.AddRange(new Control[]
            {
                btnTabMovimiento, btnTabLote, btnTabMaterial, separadorOps,
                pnlFormMovimiento, pnlFormLote, pnlFormMaterial
            });

            // =========================================================================
            // 3. PANEL CENTRAL: TABLA DE LOTES (FEFO) O CATÁLOGO GENERAL
            // =========================================================================
            cardTabla = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                FillColor = EstiloUI.BlancoTarjeta,
                BorderColor = EstiloUI.BordeSuave,
                BorderThickness = 1,
                BorderRadius = 12,
                Padding = new Padding(14)
            };

            lblTituloTabla = new Label
            {
                Text = "Catálogo General de Material Médico",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = EstiloUI.TextoPrincipal,
                BackColor = EstiloUI.BlancoTarjeta,
                Dock = DockStyle.Top,
                Height = 32
            };

            dgvDatos = new Guna2DataGridView
            {
                Dock = DockStyle.Fill
            };
            EstiloUI.EstilizarTabla(dgvDatos);
            dgvDatos.SelectionChanged += DgvDatos_SelectionChanged;
            dgvDatos.CellFormatting += DgvDatos_CellFormatting;

            cardTabla.Controls.Add(dgvDatos);
            cardTabla.Controls.Add(lblTituloTabla);

            // Espaciadores visuales entre tarjetas
            var espaciadorTop = new Panel { Dock = DockStyle.Top, Height = 14, BackColor = EstiloUI.FondoApp };
            var espaciadorRight = new Panel { Dock = DockStyle.Right, Width = 14, BackColor = EstiloUI.FondoApp };

            this.Controls.Add(cardTabla);
            this.Controls.Add(espaciadorRight);
            this.Controls.Add(cardOperaciones);
            this.Controls.Add(espaciadorTop);
            this.Controls.Add(cardEscaner);

            MostrarSubFormulario(1);
        }

        private Guna2Button CrearBotonTab(string texto, int x, bool activo)
        {
            return new Guna2Button
            {
                Text = texto,
                Location = new Point(x, 12),
                Size = new Size(106, 34),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                FillColor = activo ? EstiloUI.PrimarioTeal : EstiloUI.FondoApp,
                ForeColor = activo ? Color.White : EstiloUI.TextoPrincipal,
                Cursor = Cursors.Hand
            };
        }

        private void ConstruirSubFormMovimiento()
        {
            pnlFormMovimiento = new Panel
            {
                Location = new Point(14, 64),
                Size = new Size(336, 440),
                BackColor = EstiloUI.BlancoTarjeta
            };

            var lblTitulo = new Label
            {
                Text = "Registrar Entrada o Salida de Lote",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = EstiloUI.PrimarioTeal,
                AutoSize = true,
                Location = new Point(2, 4)
            };

            lblLoteSeleccionado = new Label
            {
                Text = "Lote seleccionado: Ninguno (escanea un código primero)",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = EstiloUI.TextoSecundario,
                Size = new Size(330, 38),
                Location = new Point(2, 32)
            };

            var lblTipo = CrearEtiquetaCampo("Tipo de Movimiento:", 78);
            cmbTipoMovimiento = new Guna2ComboBox
            {
                Location = new Point(2, 100),
                Size = new Size(330, 36),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 9.5f),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbTipoMovimiento.Items.AddRange(new object[] { "SALIDA", "ENTRADA" });
            cmbTipoMovimiento.SelectedIndex = 0;

            var lblCant = CrearEtiquetaCampo("Cantidad:", 146);
            numCantidadMov = new Guna2NumericUpDown
            {
                Location = new Point(2, 168),
                Size = new Size(330, 36),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 10f),
                Minimum = 1,
                Maximum = 10000,
                Value = 1
            };

            var lblMotivo = CrearEtiquetaCampo("Motivo / Área destino:", 214);
            txtMotivoMov = new Guna2TextBox
            {
                Location = new Point(2, 236),
                Size = new Size(330, 38),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 9.5f),
                PlaceholderText = "Ej. Surtido a Urgencias / Ajuste inventario"
            };

            btnEjecutarMovimiento = new Guna2Button
            {
                Text = "Confirmar Movimiento",
                Location = new Point(2, 294),
                Size = new Size(330, 42),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                FillColor = EstiloUI.PrimarioTeal,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                HoverState = { FillColor = EstiloUI.PrimarioHover }
            };
            btnEjecutarMovimiento.Click += BtnEjecutarMovimiento_Click;

            pnlFormMovimiento.Controls.AddRange(new Control[]
            {
                lblTitulo, lblLoteSeleccionado, lblTipo, cmbTipoMovimiento,
                lblCant, numCantidadMov, lblMotivo, txtMotivoMov, btnEjecutarMovimiento
            });
        }

        private void ConstruirSubFormLote()
        {
            pnlFormLote = new Panel
            {
                Location = new Point(14, 64),
                Size = new Size(336, 440),
                BackColor = EstiloUI.BlancoTarjeta,
                Visible = false
            };

            var lblTitulo = new Label
            {
                Text = "Ingreso de Lote y Caducidad",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = EstiloUI.AzulAcento,
                AutoSize = true,
                Location = new Point(2, 4)
            };

            var lblMat = CrearEtiquetaCampo("Material Médico:", 36);
            cmbMaterialLote = new Guna2ComboBox
            {
                Location = new Point(2, 58),
                Size = new Size(330, 36),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 9f),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            var lblNumLote = CrearEtiquetaCampo("Número de Lote:", 104);
            txtNumeroLote = new Guna2TextBox
            {
                Location = new Point(2, 126),
                Size = new Size(330, 36),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 9.5f),
                PlaceholderText = "Ej. LOT-2026-B01"
            };

            var lblCad = CrearEtiquetaCampo("Fecha de Caducidad:", 172);
            dtpCaducidad = new Guna2DateTimePicker
            {
                Location = new Point(2, 194),
                Size = new Size(330, 36),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 9.5f),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddMonths(6),
                FillColor = EstiloUI.BlancoTarjeta,
                ForeColor = EstiloUI.TextoPrincipal
            };

            var lblCant = CrearEtiquetaCampo("Cantidad Inicial:", 240);
            numCantidadLote = new Guna2NumericUpDown
            {
                Location = new Point(2, 262),
                Size = new Size(330, 36),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 10f),
                Minimum = 1,
                Maximum = 50000,
                Value = 10
            };

            btnGuardarLote = new Guna2Button
            {
                Text = "Registrar Entrada de Lote",
                Location = new Point(2, 318),
                Size = new Size(330, 42),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                FillColor = EstiloUI.AzulAcento,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnGuardarLote.Click += BtnGuardarLote_Click;

            pnlFormLote.Controls.AddRange(new Control[]
            {
                lblTitulo, lblMat, cmbMaterialLote, lblNumLote, txtNumeroLote,
                lblCad, dtpCaducidad, lblCant, numCantidadLote, btnGuardarLote
            });
        }

        private void ConstruirSubFormMaterial()
        {
            pnlFormMaterial = new Panel
            {
                Location = new Point(14, 64),
                Size = new Size(336, 460),
                BackColor = EstiloUI.BlancoTarjeta,
                Visible = false
            };

            var lblTitulo = new Label
            {
                Text = "Alta de Nuevo Material en Catálogo",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = EstiloUI.PrimarioTeal,
                AutoSize = true,
                Location = new Point(2, 4)
            };

            var lblCod = CrearEtiquetaCampo("Código de Barras (Único):", 34);
            txtNuevoCodigo = new Guna2TextBox
            {
                Location = new Point(2, 54),
                Size = new Size(330, 34),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 9.5f),
                PlaceholderText = "Escanea etiqueta nueva..."
            };

            var lblNom = CrearEtiquetaCampo("Nombre del Material:", 94);
            txtNuevoNombre = new Guna2TextBox
            {
                Location = new Point(2, 114),
                Size = new Size(330, 34),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 9.5f),
                PlaceholderText = "Ej. Venda Elástica 10 cm"
            };

            var lblCat = CrearEtiquetaCampo("Categoría:", 154);
            cmbCategoria = new Guna2ComboBox
            {
                Location = new Point(2, 174),
                Size = new Size(330, 34),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 9.5f),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            var lblUni = CrearEtiquetaCampo("Unidad / Stock Mínimo:", 214);
            cmbUnidadMedida = new Guna2ComboBox
            {
                Location = new Point(2, 234),
                Size = new Size(190, 34),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 9.5f),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbUnidadMedida.Items.AddRange(new object[] { "Pieza", "Caja", "Paquete", "Frasco", "Bolsa", "Rollo" });
            cmbUnidadMedida.SelectedIndex = 0;

            numStockMinimo = new Guna2NumericUpDown
            {
                Location = new Point(200, 234),
                Size = new Size(132, 34),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 9.5f),
                Minimum = 0,
                Maximum = 5000,
                Value = 10
            };

            var lblDesc = CrearEtiquetaCampo("Descripción (Opcional):", 274);
            txtNuevaDescripcion = new Guna2TextBox
            {
                Location = new Point(2, 294),
                Size = new Size(330, 34),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 9.5f),
                PlaceholderText = "Especificaciones médicas..."
            };

            btnGuardarMaterial = new Guna2Button
            {
                Text = "Guardar Material en Catálogo",
                Location = new Point(2, 344),
                Size = new Size(330, 40),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                FillColor = EstiloUI.PrimarioTeal,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnGuardarMaterial.Click += BtnGuardarMaterial_Click;

            pnlFormMaterial.Controls.AddRange(new Control[]
            {
                lblTitulo, lblCod, txtNuevoCodigo, lblNom, txtNuevoNombre,
                lblCat, cmbCategoria, lblUni, cmbUnidadMedida, numStockMinimo,
                lblDesc, txtNuevaDescripcion, btnGuardarMaterial
            });
        }

        private Label CrearEtiquetaCampo(string texto, int y)
        {
            return new Label
            {
                Text = texto,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = EstiloUI.TextoPrincipal,
                AutoSize = true,
                Location = new Point(2, y)
            };
        }

        private void MostrarSubFormulario(int tab)
        {
            pnlFormMovimiento.Visible = (tab == 1);
            pnlFormLote.Visible = (tab == 2);
            pnlFormMaterial.Visible = (tab == 3);

            btnTabMovimiento.FillColor = (tab == 1) ? EstiloUI.PrimarioTeal : EstiloUI.FondoApp;
            btnTabMovimiento.ForeColor = (tab == 1) ? Color.White : EstiloUI.TextoPrincipal;

            btnTabLote.FillColor = (tab == 2) ? EstiloUI.AzulAcento : EstiloUI.FondoApp;
            btnTabLote.ForeColor = (tab == 2) ? Color.White : EstiloUI.TextoPrincipal;

            btnTabMaterial.FillColor = (tab == 3) ? EstiloUI.PrimarioTeal : EstiloUI.FondoApp;
            btnTabMaterial.ForeColor = (tab == 3) ? Color.White : EstiloUI.TextoPrincipal;
        }

        private void AplicarPermisosRol()
        {
            if (SesionActual.EsSoloConsulta())
            {
                cardOperaciones.Visible = false;
            }
        }

        private void CargarDatosIniciales()
        {
            try
            {
                CargarCombosCatalogo();
                MostrarCatalogoGeneral();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar inventario inicial:\n{ex.Message}", "Error de Conexión",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarCombosCatalogo()
        {
            var categorias = _catalogoRepo.ObtenerCategorias();
            cmbCategoria.DataSource = null;
            cmbCategoria.DataSource = categorias;
            cmbCategoria.DisplayMember = "Nombre";
            cmbCategoria.ValueMember = "IdCategoria";

            var materiales = _inventarioRepo.ObtenerCatalogoMateriales();
            cmbMaterialLote.DataSource = null;
            cmbMaterialLote.DataSource = materiales;
            cmbMaterialLote.DisplayMember = "Nombre";
            cmbMaterialLote.ValueMember = "IdMaterial";
        }

        private void TxtCodigoBarras_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BuscarMaterialPorCodigo();
            }
        }

        private void BuscarMaterialPorCodigo()
        {
            string codigo = txtCodigoBarras.Text.Trim();
            if (string.IsNullOrEmpty(codigo))
            {
                MessageBox.Show("Escanea o escribe un código de barras válido.", "Campo vacío",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigoBarras.Focus();
                return;
            }

            try
            {
                var (material, lotes) = _inventarioRepo.BuscarPorCodigoBarras(codigo);

                if (material == null)
                {
                    _materialActual = null;
                    _lotesActuales.Clear();
                    lblMaterialTitulo.Text = $"Código '{codigo}' no encontrado en el catálogo";
                    lblMaterialDetalle.Text = "Verifica la etiqueta o da de alta el material en la pestaña '+ Material'.";
                    lblStockBadge.Text = "SIN REGISTRO";
                    lblStockBadge.ForeColor = EstiloUI.PeligroRojo;
                    txtNuevoCodigo.Text = codigo;
                    txtCodigoBarras.SelectAll();
                    txtCodigoBarras.Focus();
                    return;
                }

                _materialActual = material;
                _lotesActuales = lotes;

                lblMaterialTitulo.Text = $"{material.Nombre}  [{material.CodigoBarras}]";
                lblMaterialDetalle.Text = $"Categoría: {material.NombreCategoria}  |  Unidad: {material.UnidadMedida}  |  Stock mínimo requerido: {material.StockMinimo}";
                lblStockBadge.Text = $"STOCK VIGENTE: {material.StockTotalVigente}";
                lblStockBadge.ForeColor = material.StockTotalVigente <= material.StockMinimo
                    ? EstiloUI.PeligroRojo
                    : EstiloUI.PrimarioTeal;

                // Seleccionar automáticamente este material en el combo de nuevos lotes
                cmbMaterialLote.SelectedValue = material.IdMaterial;

                // Mostrar los lotes ordenados por FEFO en la tabla
                lblTituloTabla.Text = $"Lotes registrados para: {material.Nombre} (Ordenados por caducidad FEFO)";
                dgvDatos.DataSource = null;
                dgvDatos.DataSource = lotes.Select(l => new
                {
                    l.IdLote,
                    Lote = l.NumeroLote,
                    Caducidad = l.FechaCaducidad.ToString("yyyy-MM-dd"),
                    DiasRestantes = l.DiasParaCaducar,
                    Existencias = l.CantidadActual,
                    Estado = l.EstadoCaducidad
                }).ToList();

                if (dgvDatos.Columns.Contains("IdLote"))
                    dgvDatos.Columns["IdLote"].Visible = false;

                txtCodigoBarras.SelectAll();
                txtCodigoBarras.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al consultar código de barras:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarCatalogoGeneral()
        {
            _materialActual = null;
            _lotesActuales.Clear();
            lblLoteSeleccionado.Text = "Lote seleccionado: Ninguno (escanea un código primero)";
            lblTituloTabla.Text = "Catálogo General de Material Médico";

            var catalogo = _inventarioRepo.ObtenerCatalogoMateriales();
            dgvDatos.DataSource = null;
            dgvDatos.DataSource = catalogo.Select(m => new
            {
                Codigo = m.CodigoBarras,
                Material = m.Nombre,
                Categoria = m.NombreCategoria,
                Unidad = m.UnidadMedida,
                StockMinimo = m.StockMinimo,
                StockVigente = m.StockTotalVigente,
                EstadoStock = m.StockTotalVigente <= m.StockMinimo ? "REPONER" : "ÓPTIMO"
            }).ToList();

            txtCodigoBarras.Focus();
        }

        private void DgvDatos_SelectionChanged(object? sender, EventArgs e)
        {
            if (_materialActual == null || dgvDatos.CurrentRow == null || !dgvDatos.Columns.Contains("IdLote"))
                return;

            int idLote = Convert.ToInt32(dgvDatos.CurrentRow.Cells["IdLote"].Value);
            var lote = _lotesActuales.FirstOrDefault(x => x.IdLote == idLote);
            if (lote != null)
            {
                lblLoteSeleccionado.Text = $"Lote activo: {lote.NumeroLote} (Disp: {lote.CantidadActual} | {lote.EstadoCaducidad})";
                lblLoteSeleccionado.ForeColor = lote.DiasParaCaducar < 0 ? EstiloUI.PeligroRojo : EstiloUI.PrimarioTeal;
            }
        }

        private void DgvDatos_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvDatos.Columns[e.ColumnIndex].Name == "Estado" && e.Value != null)
            {
                string estado = e.Value.ToString() ?? string.Empty;
                if (estado == "CADUCADO")
                {
                    e.CellStyle.ForeColor = EstiloUI.PeligroRojo;
                    e.CellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                }
                else if (estado == "PRÓXIMO A CADUCAR")
                {
                    e.CellStyle.ForeColor = Color.DarkOrange;
                    e.CellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                }
            }
            else if (dgvDatos.Columns[e.ColumnIndex].Name == "EstadoStock" && e.Value?.ToString() == "REPONER")
            {
                e.CellStyle.ForeColor = EstiloUI.PeligroRojo;
                e.CellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            }
        }

        private void BtnEjecutarMovimiento_Click(object? sender, EventArgs e)
        {
            if (_materialActual == null || dgvDatos.CurrentRow == null || !dgvDatos.Columns.Contains("IdLote"))
            {
                MessageBox.Show("Primero escanea un material y selecciona un lote de la tabla.", "Selección requerida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMotivoMov.Text))
            {
                MessageBox.Show("Indica el motivo o área médica del movimiento.", "Dato requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMotivoMov.Focus();
                return;
            }

            int idLote = Convert.ToInt32(dgvDatos.CurrentRow.Cells["IdLote"].Value);
            string tipo = cmbTipoMovimiento.SelectedItem?.ToString() ?? "SALIDA";
            int cantidad = (int)numCantidadMov.Value;
            int idUsuario = SesionActual.Usuario?.IdUsuario ?? 1;

            try
            {
                // Ejecuta sp_registrar_movimiento con transacción explícita y parámetros OUT
                var (exito, mensaje) = _inventarioRepo.RegistrarMovimiento(idLote, idUsuario, tipo, cantidad, txtMotivoMov.Text);

                MessageBox.Show(mensaje, exito ? "Transacción Confirmada (COMMIT)" : "Operación Bloqueada (ROLLBACK)",
                    MessageBoxButtons.OK, exito ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

                if (exito)
                {
                    txtMotivoMov.Clear();
                    numCantidadMov.Value = 1;
                    txtCodigoBarras.Text = _materialActual.CodigoBarras;
                    BuscarMaterialPorCodigo(); // Refresca existencias y lotes en pantalla
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al ejecutar transacción:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGuardarLote_Click(object? sender, EventArgs e)
        {
            if (cmbMaterialLote.SelectedValue == null || string.IsNullOrWhiteSpace(txtNumeroLote.Text))
            {
                MessageBox.Show("Selecciona el material e ingresa el número de lote.", "Datos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idMaterial = Convert.ToInt32(cmbMaterialLote.SelectedValue);
            string numLote = txtNumeroLote.Text.Trim();
            DateTime caducidad = dtpCaducidad.Value.Date;
            int cantidad = (int)numCantidadLote.Value;
            int idUsuario = SesionActual.Usuario?.IdUsuario ?? 1;

            try
            {
                var (exito, mensaje) = _inventarioRepo.RegistrarLoteEntrada(idMaterial, numLote, caducidad, cantidad, idUsuario);

                MessageBox.Show(mensaje, exito ? "Lote Registrado" : "Aviso",
                    MessageBoxButtons.OK, exito ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

                if (exito)
                {
                    txtNumeroLote.Clear();
                    numCantidadLote.Value = 10;
                    if (_materialActual != null && _materialActual.IdMaterial == idMaterial)
                    {
                        txtCodigoBarras.Text = _materialActual.CodigoBarras;
                        BuscarMaterialPorCodigo();
                    }
                    else
                    {
                        MostrarCatalogoGeneral();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al registrar lote:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGuardarMaterial_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNuevoNombre.Text) || cmbCategoria.SelectedValue == null)
            {
                MessageBox.Show("El nombre y la categoría son obligatorios.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var nuevoMaterial = new Material
            {
                CodigoBarras = txtNuevoCodigo.Text,
                Nombre = txtNuevoNombre.Text,
                Descripcion = txtNuevaDescripcion.Text,
                UnidadMedida = cmbUnidadMedida.SelectedItem?.ToString() ?? "Pieza",
                IdCategoria = Convert.ToInt32(cmbCategoria.SelectedValue),
                StockMinimo = (int)numStockMinimo.Value
            };

            // Si txtNuevoCodigo va vacío, el trigger trg_validar_material_insert lo bloqueará y devolverá el error
            var (exito, mensaje) = _catalogoRepo.RegistrarNuevoMaterial(nuevoMaterial);

            MessageBox.Show(mensaje, exito ? "Catálogo Actualizado" : "Validación de Base de Datos",
                MessageBoxButtons.OK, exito ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (exito)
            {
                txtNuevoCodigo.Clear();
                txtNuevoNombre.Clear();
                txtNuevaDescripcion.Clear();
                CargarCombosCatalogo();
                MostrarCatalogoGeneral();
            }
        }
    }
}