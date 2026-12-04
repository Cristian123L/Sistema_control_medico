using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace ControlMaterialMedico.Frontend
{
    public static class EstiloUI
    {
        // Paleta médica moderna (Slate + Teal clínico)
        public static readonly Color FondoApp = Color.FromArgb(241, 245, 249);        // Gris muy claro suave
        public static readonly Color BlancoTarjeta = Color.White;
        public static readonly Color BordeSuave = Color.FromArgb(226, 232, 240);
        public static readonly Color SidebarOscuro = Color.FromArgb(15, 23, 42);        // Azul marino pizarra
        public static readonly Color SidebarBoton = Color.FromArgb(30, 41, 59);
        public static readonly Color PrimarioTeal = Color.FromArgb(13, 148, 136);       // Verde azulado médico
        public static readonly Color PrimarioHover = Color.FromArgb(15, 118, 110);
        public static readonly Color AzulAcento = Color.FromArgb(2, 132, 199);
        public static readonly Color TextoPrincipal = Color.FromArgb(30, 41, 59);
        public static readonly Color TextoSecundario = Color.FromArgb(100, 116, 139);
        public static readonly Color PeligroRojo = Color.FromArgb(220, 38, 38);

        /// <summary>
        /// Permite mover un formulario sin bordes arrastrándolo con el mouse desde cualquier control indicado.
        /// </summary>
        public static void HabilitarArrastre(Form formulario, params Control[] controlesArrastrables)
        {
            bool arrastrando = false;
            Point puntoInicio = Point.Empty;

            foreach (var ctrl in controlesArrastrables)
            {
                ctrl.MouseDown += (s, e) =>
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        arrastrando = true;
                        puntoInicio = new Point(e.X, e.Y);
                    }
                };

                ctrl.MouseMove += (s, e) =>
                {
                    if (arrastrando)
                    {
                        Point p = formulario.PointToScreen(e.Location);
                        formulario.Location = new Point(p.X - puntoInicio.X, p.Y - puntoInicio.Y);
                    }
                };

                ctrl.MouseUp += (s, e) =>
                {
                    if (e.Button == MouseButtons.Left)
                        arrastrando = false;
                };
            }
        }

        /// <summary>
        /// Aplica un diseño limpio, con ajuste automático al texto, scroll y encabezados centrados.
        /// </summary>
        public static void EstilizarTabla(Guna2DataGridView dgv)
        {
            dgv.BackgroundColor = BlancoTarjeta;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = BordeSuave;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeight = 42;
            dgv.RowTemplate.Height = 36;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;

            // Ajuste automático al contenido + barras de desplazamiento horizontal y vertical
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgv.ScrollBars = ScrollBars.Both;

            // Encabezados suaves y centrados al ancho de cada columna
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = TextoPrincipal;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 10, 0);

            // Celdas normales
            dgv.DefaultCellStyle.BackColor = BlancoTarjeta;
            dgv.DefaultCellStyle.ForeColor = TextoPrincipal;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            dgv.DefaultCellStyle.Padding = new Padding(10, 4, 10, 4);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 242, 254);
            dgv.DefaultCellStyle.SelectionForeColor = TextoPrincipal;

            // Filas alternas
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = TextoPrincipal;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 242, 254);
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = TextoPrincipal;
        }
    }
}