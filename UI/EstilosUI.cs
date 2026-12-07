using System.Drawing;
using System.Windows.Forms;

namespace SistemaLogisticoWinForms.UI
{
    /// <summary>
    /// Provee constantes de estilo visual y métodos auxiliares para mantener una interfaz
    /// profesional y uniforme en toda la aplicación Windows Forms.
    /// </summary>
    public static class EstilosUI
    {
        public static readonly Color ColorFondoPrincipal = Color.FromArgb(245, 247, 250);
        public static readonly Color ColorPanel = Color.White;
        public static readonly Color ColorPrimario = Color.FromArgb(29, 78, 216);
        public static readonly Color ColorSecundario = Color.FromArgb(15, 118, 110);
        public static readonly Color ColorAdvertencia = Color.FromArgb(180, 83, 9);
        public static readonly Color ColorPeligro = Color.FromArgb(185, 28, 28);
        public static readonly Color ColorTextoPrincipal = Color.FromArgb(30, 41, 59);
        public static readonly Color ColorTextoSecundario = Color.FromArgb(100, 116, 139);
        public static readonly Color ColorBorde = Color.FromArgb(203, 213, 225);

        public static readonly Font FuenteTitulo = new("Segoe UI", 12F, FontStyle.Bold);
        public static readonly Font FuenteSubtitulo = new("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font FuenteNormal = new("Segoe UI", 9F, FontStyle.Regular);
        public static readonly Font FuenteMonoespaciada = new("Consolas", 9F, FontStyle.Regular);

        /// <summary>
        /// Aplica formato visual moderno a un botón de acción.
        /// </summary>
        public static void EstilizarBoton(Button boton, Color colorFondo)
        {
            boton.BackColor = colorFondo;
            boton.ForeColor = Color.White;
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            boton.Cursor = Cursors.Hand;
            boton.Height = 34;
        }

        /// <summary>
        /// Configura un <see cref="DataGridView"/> en modo lectura con estilo limpio.
        /// </summary>
        public static void ConfigurarGrid(DataGridView grid)
        {
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;
            grid.BackgroundColor = ColorPanel;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = ColorTextoPrincipal;
            grid.ColumnHeadersDefaultCellStyle.Font = FuenteSubtitulo;
            grid.DefaultCellStyle.Font = FuenteNormal;
            grid.DefaultCellStyle.ForeColor = ColorTextoPrincipal;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }
    }
}
