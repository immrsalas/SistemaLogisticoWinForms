using System.Drawing;
using System.Windows.Forms;
using SistemaLogisticoWinForms.Domain.Entities;
using SistemaLogisticoWinForms.Domain.Enums;
using SistemaLogisticoWinForms.Domain.Interfaces;
using SistemaLogisticoWinForms.Services;
using SistemaLogisticoWinForms.UI;

namespace SistemaLogisticoWinForms
{
    /// <summary>
    /// Formulario principal del Sistema de Gestión Logística y Ruteo Dinámico de Envíos.
    /// </summary>
    public partial class Form1 : Form
    {
        private readonly IRecepcionService _recepcionService;
        private readonly RecepcionService _recepcionConcrete;
        private readonly IDespachoService _despachoService;

        private TabControl _tabControlPrincipal = null!;

        // Controles de la pestaña 1: Recepción y TDAs
        private TextBox _txtNombreCliente = null!;
        private TextBox _txtDireccionCliente = null!;
        private TextBox _txtTelefonoCliente = null!;
        private TextBox _txtCodigoPostal = null!;
        private TextBox _txtNumeroGuia = null!;
        private TextBox _txtDescripcionPaquete = null!;
        private NumericUpDown _numPesoKg = null!;
        private ComboBox _cmbPrioridad = null!;
        private TextBox _txtNodoOrigen = null!;
        private TextBox _txtNodoDestino = null!;

        private Label _lblMetricasBuffer = null!;
        private Label _lblEstadoBuffer = null!;
        private ProgressBar _pbBuffer = null!;
        private DataGridView _dgvBuffer = null!;

        private Label _lblMetricasArreglo = null!;
        private ProgressBar _pbArreglo = null!;
        private DataGridView _dgvArreglo = null!;

        private TextBox _txtBitacora = null!;
        private int _contadorDemo = 1;

        // Controles de la pestaña 2: Despacho y Auditoría
        private ComboBox _cmbVehiculoDespacho = null!;
        private ComboBox _cmbEstadoManual = null!;
        private TextBox _txtIdPedidoEstado = null!;
        private Label _lblMetricasCola = null!;
        private DataGridView _dgvColaPrioridad = null!;
        private DataGridView _dgvFlota = null!;
        private Label _lblMetricasPila = null!;
        private DataGridView _dgvPilaAuditoria = null!;
        private TextBox _txtBitacoraDespacho = null!;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="Form1"/>.
        /// </summary>
        public Form1()
        {
            InitializeComponent();

            _recepcionConcrete = new RecepcionService(capacidadBuffer: 5, capacidadInicialAlmacen: 4);
            _recepcionService = _recepcionConcrete;
            _despachoService = new ServicioDespacho();

            InicializarInterfazBase();
            AutocompletarCamposDemo();
            ActualizarVistaRecepcion();
            ActualizarVistaDespacho();
            RegistrarEvento("Sistema inicializado. BufferEstático(Cap=5) y ArregloDinámico(CapInicial=4) listos.");
            RegistrarEventoDespacho("Módulo de Despacho y Auditoría listo. Flota base: 3 vehículos cargados.");
        }

        private void InicializarInterfazBase()
        {
            BackColor = EstilosUI.ColorFondoPrincipal;
            Font = EstilosUI.FuenteNormal;

            Panel panelEncabezado = new()
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Color.FromArgb(15, 23, 42),
                Padding = new Padding(16, 10, 16, 10)
            };

            Label lblTitulo = new()
            {
                Text = "Sistema de Gestión Logística y Ruteo Dinámico de Envíos",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 8)
            };

            Label lblSubtitulo = new()
            {
                Text = "Estructuras de Datos desde cero (Sin colecciones genéricas nativas de .NET)",
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(18, 32)
            };

            panelEncabezado.Controls.Add(lblTitulo);
            panelEncabezado.Controls.Add(lblSubtitulo);

            _tabControlPrincipal = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteSubtitulo,
                Padding = new Point(12, 6)
            };

            TabPage tabRecepcion = new("1. Recepción y TDAs") { BackColor = EstilosUI.ColorFondoPrincipal };
            TabPage tabDespacho = new("2. Despacho y Auditoría") { BackColor = EstilosUI.ColorFondoPrincipal };
            TabPage tabCatalogo = CrearPestanaEnConstruccion("3. Catálogo e Índice", "Módulo de Árbol Binario de Búsqueda / AVL y Tabla Hash propia — Próxima fase.");
            TabPage tabRed = CrearPestanaEnConstruccion("4. Red Logística y Ruteo", "Módulo de Grafo Dirigido Ponderado, BFS/DFS y Dijkstra — Próxima fase.");
            TabPage tabBenchmarks = CrearPestanaEnConstruccion("5. Ordenamiento y Benchmarks", "Módulo de QuickSort, MergeSort, HeapSort y métricas de rendimiento — Próxima fase.");
            TabPage tabPruebas = CrearPestanaEnConstruccion("6. Pruebas y Casos Borde", "Módulo de validación de casos límite y estrés de TDAs — Próxima fase.");

            ConstruirPestanaRecepcion(tabRecepcion);
            ConstruirPestanaDespacho(tabDespacho);

            _tabControlPrincipal.SelectedIndexChanged += (_, _) =>
            {
                ActualizarVistaRecepcion();
                ActualizarVistaDespacho();
            };

            _tabControlPrincipal.TabPages.Add(tabRecepcion);
            _tabControlPrincipal.TabPages.Add(tabDespacho);
            _tabControlPrincipal.TabPages.Add(tabCatalogo);
            _tabControlPrincipal.TabPages.Add(tabRed);
            _tabControlPrincipal.TabPages.Add(tabBenchmarks);
            _tabControlPrincipal.TabPages.Add(tabPruebas);

            Controls.Add(_tabControlPrincipal);
            Controls.Add(panelEncabezado);
        }

        private static TabPage CrearPestanaEnConstruccion(string titulo, string descripcion)
        {
            TabPage tab = new(titulo)
            {
                BackColor = EstilosUI.ColorFondoPrincipal,
                Padding = new Padding(24)
            };

            Panel tarjeta = new()
            {
                Dock = DockStyle.Fill,
                BackColor = EstilosUI.ColorPanel,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lbl = new()
            {
                Text = $"{titulo}\n\n{descripcion}",
                Font = EstilosUI.FuenteTitulo,
                ForeColor = EstilosUI.ColorTextoSecundario,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            tarjeta.Controls.Add(lbl);
            tab.Controls.Add(tarjeta);
            return tab;
        }

        private void ConstruirPestanaRecepcion(TabPage tab)
        {
            tab.Padding = new Padding(12);

            TableLayoutPanel layoutPrincipal = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 470F));
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Panel panelIzquierdo = ConstruirPanelFormularioYOperaciones();
            Panel panelDerecho = ConstruirPanelVisualizacionTDAs();

            layoutPrincipal.Controls.Add(panelIzquierdo, 0, 0);
            layoutPrincipal.Controls.Add(panelDerecho, 1, 0);

            tab.Controls.Add(layoutPrincipal);
        }

        private Panel ConstruirPanelFormularioYOperaciones()
        {
            Panel contenedor = new()
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 0, 10, 0)
            };

            TableLayoutPanel pilaVertical = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3
            };
            pilaVertical.RowStyles.Add(new RowStyle(SizeType.Absolute, 405F));
            pilaVertical.RowStyles.Add(new RowStyle(SizeType.Absolute, 155F));
            pilaVertical.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // 1. Grupo Registro
            GroupBox grpRegistro = new()
            {
                Text = "Registro de Cliente y Paquete (Ingreso a BufferEstático)",
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                BackColor = EstilosUI.ColorPanel,
                Padding = new Padding(10)
            };

            TableLayoutPanel tblForm = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 10,
                Padding = new Padding(2)
            };
            tblForm.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tblForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int r = 0; r < 10; r++)
            {
                tblForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            }

            _txtNombreCliente = new TextBox { Dock = DockStyle.Fill, Font = EstilosUI.FuenteNormal, Margin = new Padding(6, 3, 2, 3) };
            _txtDireccionCliente = new TextBox { Dock = DockStyle.Fill, Font = EstilosUI.FuenteNormal, Margin = new Padding(6, 3, 2, 3) };
            _txtTelefonoCliente = new TextBox { Dock = DockStyle.Fill, Font = EstilosUI.FuenteNormal, Margin = new Padding(6, 3, 2, 3) };
            _txtCodigoPostal = new TextBox { Dock = DockStyle.Fill, Font = EstilosUI.FuenteNormal, Margin = new Padding(6, 3, 2, 3) };
            _txtNumeroGuia = new TextBox { Dock = DockStyle.Fill, Font = EstilosUI.FuenteNormal, Margin = new Padding(6, 3, 2, 3) };
            _txtDescripcionPaquete = new TextBox { Dock = DockStyle.Fill, Font = EstilosUI.FuenteNormal, Margin = new Padding(6, 3, 2, 3) };
            _numPesoKg = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteNormal,
                DecimalPlaces = 2,
                Minimum = 0.10M,
                Maximum = 5000M,
                Value = 2.50M,
                Margin = new Padding(6, 3, 2, 3)
            };
            _cmbPrioridad = new ComboBox
            {
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteNormal,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(6, 3, 2, 3)
            };
            _cmbPrioridad.Items.Add(TipoPrioridad.Estandar);
            _cmbPrioridad.Items.Add(TipoPrioridad.Express);
            _cmbPrioridad.SelectedIndex = 0;

            _txtNodoOrigen = new TextBox { Dock = DockStyle.Fill, Font = EstilosUI.FuenteNormal, Text = "ALM-CENTRAL", Margin = new Padding(6, 3, 2, 3) };
            _txtNodoDestino = new TextBox { Dock = DockStyle.Fill, Font = EstilosUI.FuenteNormal, Text = "DOM-001", Margin = new Padding(6, 3, 2, 3) };

            AgregarFilaFormulario(tblForm, 0, "Cliente:", _txtNombreCliente);
            AgregarFilaFormulario(tblForm, 1, "Dirección:", _txtDireccionCliente);
            AgregarFilaFormulario(tblForm, 2, "Teléfono:", _txtTelefonoCliente);
            AgregarFilaFormulario(tblForm, 3, "Código Postal:", _txtCodigoPostal);
            AgregarFilaFormulario(tblForm, 4, "Núm. Guía:", _txtNumeroGuia);
            AgregarFilaFormulario(tblForm, 5, "Descripción:", _txtDescripcionPaquete);
            AgregarFilaFormulario(tblForm, 6, "Peso (kg):", _numPesoKg);
            AgregarFilaFormulario(tblForm, 7, "Prioridad:", _cmbPrioridad);
            AgregarFilaFormulario(tblForm, 8, "Nodo Origen:", _txtNodoOrigen);
            AgregarFilaFormulario(tblForm, 9, "Nodo Destino:", _txtNodoDestino);

            TableLayoutPanel panelBotonesForm = new()
            {
                Dock = DockStyle.Bottom,
                Height = 44,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0, 6, 0, 0)
            };
            panelBotonesForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panelBotonesForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panelBotonesForm.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Button btnRegistrar = new() { Text = "Encolar en Buffer", Dock = DockStyle.Fill, Margin = new Padding(0, 0, 4, 0) };
            EstilosUI.EstilizarBoton(btnRegistrar, EstilosUI.ColorPrimario);
            btnRegistrar.Click += BtnRegistrar_Click;

            Button btnDemo = new() { Text = "Autocompletar Demo", Dock = DockStyle.Fill, Margin = new Padding(4, 0, 0, 0) };
            EstilosUI.EstilizarBoton(btnDemo, EstilosUI.ColorTextoSecundario);
            btnDemo.Click += (_, _) => AutocompletarCamposDemo();

            panelBotonesForm.Controls.Add(btnRegistrar, 0, 0);
            panelBotonesForm.Controls.Add(btnDemo, 1, 0);

            grpRegistro.Controls.Add(tblForm);
            grpRegistro.Controls.Add(panelBotonesForm);

            // 2. Grupo Operaciones TDA
            GroupBox grpOps = new()
            {
                Text = "Operaciones de Transferencia y Gestión TDA",
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                BackColor = EstilosUI.ColorPanel,
                Padding = new Padding(8)
            };

            TableLayoutPanel tblOps = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3
            };
            tblOps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblOps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblOps.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tblOps.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tblOps.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));

            Button btnTransferirUno = new() { Text = "Transferir Siguiente →", Dock = DockStyle.Fill, Margin = new Padding(3) };
            EstilosUI.EstilizarBoton(btnTransferirUno, EstilosUI.ColorSecundario);
            btnTransferirUno.Click += BtnTransferirUno_Click;

            Button btnTransferirTodo = new() { Text = "Transferir Todo →", Dock = DockStyle.Fill, Margin = new Padding(3) };
            EstilosUI.EstilizarBoton(btnTransferirTodo, EstilosUI.ColorPrimario);
            btnTransferirTodo.Click += BtnTransferirTodo_Click;

            Button btnEliminarArreglo = new() { Text = "Eliminar de Arreglo", Dock = DockStyle.Fill, Margin = new Padding(3) };
            EstilosUI.EstilizarBoton(btnEliminarArreglo, EstilosUI.ColorAdvertencia);
            btnEliminarArreglo.Click += BtnEliminarArreglo_Click;

            Button btnLimpiarBuffer = new() { Text = "Limpiar Buffer", Dock = DockStyle.Fill, Margin = new Padding(3) };
            EstilosUI.EstilizarBoton(btnLimpiarBuffer, EstilosUI.ColorPeligro);
            btnLimpiarBuffer.Click += BtnLimpiarBuffer_Click;

            Button btnLimpiarArreglo = new() { Text = "Limpiar Arreglo", Dock = DockStyle.Fill, Margin = new Padding(3) };
            EstilosUI.EstilizarBoton(btnLimpiarArreglo, EstilosUI.ColorPeligro);
            btnLimpiarArreglo.Click += BtnLimpiarArreglo_Click;

            tblOps.Controls.Add(btnTransferirUno, 0, 0);
            tblOps.Controls.Add(btnTransferirTodo, 1, 0);
            tblOps.Controls.Add(btnEliminarArreglo, 0, 1);
            tblOps.Controls.Add(btnLimpiarBuffer, 1, 1);
            tblOps.Controls.Add(btnLimpiarArreglo, 0, 2);
            tblOps.SetColumnSpan(btnLimpiarArreglo, 2);
            grpOps.Controls.Add(tblOps);

            // 3. Grupo Bitácora
            GroupBox grpBitacora = new()
            {
                Text = "Bitácora de Eventos y Excepciones",
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                BackColor = EstilosUI.ColorPanel,
                Padding = new Padding(8)
            };

            _txtBitacora = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Font = EstilosUI.FuenteMonoespaciada,
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.FromArgb(226, 232, 240)
            };
            grpBitacora.Controls.Add(_txtBitacora);

            pilaVertical.Controls.Add(grpRegistro, 0, 0);
            pilaVertical.Controls.Add(grpOps, 0, 1);
            pilaVertical.Controls.Add(grpBitacora, 0, 2);
            contenedor.Controls.Add(pilaVertical);

            return contenedor;
        }

        private Panel ConstruirPanelVisualizacionTDAs()
        {
            Panel contenedor = new() { Dock = DockStyle.Fill };

            TableLayoutPanel layoutDerecho = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            layoutDerecho.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
            layoutDerecho.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));

            // Panel BufferEstático
            GroupBox grpBuffer = new()
            {
                Text = "TDA 1: BufferEstático<Pedido> (Buffer Circular de Capacidad Fija = 5)",
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                BackColor = EstilosUI.ColorPanel,
                Padding = new Padding(10)
            };

            TableLayoutPanel layoutBuffer = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            layoutBuffer.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutBuffer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            TableLayoutPanel panelInfoBuffer = new()
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(0, 2, 0, 8)
            };
            panelInfoBuffer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panelInfoBuffer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelInfoBuffer.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panelInfoBuffer.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            _lblMetricasBuffer = new Label
            {
                AutoSize = true,
                Font = EstilosUI.FuenteNormal,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                Margin = new Padding(0, 0, 0, 4)
            };
            _lblEstadoBuffer = new Label
            {
                AutoSize = true,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorPrimario,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 2, 12, 0)
            };
            _pbBuffer = new ProgressBar
            {
                Width = 320,
                Height = 18,
                Minimum = 0,
                Maximum = 100,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 2, 0, 0)
            };

            panelInfoBuffer.Controls.Add(_lblMetricasBuffer, 0, 0);
            panelInfoBuffer.SetColumnSpan(_lblMetricasBuffer, 2);
            panelInfoBuffer.Controls.Add(_lblEstadoBuffer, 0, 1);
            panelInfoBuffer.Controls.Add(_pbBuffer, 1, 1);

            _dgvBuffer = new DataGridView { Dock = DockStyle.Fill };
            EstilosUI.ConfigurarGrid(_dgvBuffer);
            ConfigurarColumnasGrid(_dgvBuffer, "Pos. Lógica");

            layoutBuffer.Controls.Add(panelInfoBuffer, 0, 0);
            layoutBuffer.Controls.Add(_dgvBuffer, 0, 1);
            grpBuffer.Controls.Add(layoutBuffer);

            // Panel ArregloDinámico
            GroupBox grpArreglo = new()
            {
                Text = "TDA 2: ArregloDinámico<Pedido> (Almacenamiento Indexado O(1) con Redimensionamiento Manual)",
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                BackColor = EstilosUI.ColorPanel,
                Padding = new Padding(10)
            };

            TableLayoutPanel layoutArreglo = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            layoutArreglo.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutArreglo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            TableLayoutPanel panelInfoArreglo = new()
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(0, 2, 0, 8)
            };
            panelInfoArreglo.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panelInfoArreglo.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            _lblMetricasArreglo = new Label
            {
                AutoSize = true,
                Font = EstilosUI.FuenteNormal,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                Margin = new Padding(0, 0, 0, 4)
            };
            _pbArreglo = new ProgressBar
            {
                Width = 420,
                Height = 18,
                Minimum = 0,
                Maximum = 100,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 2, 0, 0)
            };

            panelInfoArreglo.Controls.Add(_lblMetricasArreglo, 0, 0);
            panelInfoArreglo.Controls.Add(_pbArreglo, 0, 1);

            _dgvArreglo = new DataGridView { Dock = DockStyle.Fill };
            EstilosUI.ConfigurarGrid(_dgvArreglo);
            ConfigurarColumnasGrid(_dgvArreglo, "Índice");

            layoutArreglo.Controls.Add(panelInfoArreglo, 0, 0);
            layoutArreglo.Controls.Add(_dgvArreglo, 0, 1);
            grpArreglo.Controls.Add(layoutArreglo);

            layoutDerecho.Controls.Add(grpBuffer, 0, 0);
            layoutDerecho.Controls.Add(grpArreglo, 0, 1);
            contenedor.Controls.Add(layoutDerecho);

            return contenedor;
        }

        private static void AgregarFilaFormulario(TableLayoutPanel tabla, int fila, string etiqueta, Control control)
        {
            Label lbl = new()
            {
                Text = etiqueta,
                AutoSize = true,
                Font = EstilosUI.FuenteNormal,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                Anchor = AnchorStyles.Left
            };
            tabla.Controls.Add(lbl, 0, fila);
            tabla.Controls.Add(control, 1, fila);
        }

        private static void ConfigurarColumnasGrid(DataGridView grid, string columnaIndice)
        {
            grid.Columns.Clear();
            grid.Columns.Add("Indice", columnaIndice);
            grid.Columns.Add("IdPedido", "ID Pedido");
            grid.Columns.Add("Guia", "Guía");
            grid.Columns.Add("Cliente", "Cliente");
            grid.Columns.Add("Descripcion", "Descripción");
            grid.Columns.Add("Peso", "Peso (kg)");
            grid.Columns.Add("Prioridad", "Prioridad");
            grid.Columns.Add("Estado", "Estado");

            grid.Columns["Indice"]!.FillWeight = 45;
            grid.Columns["Peso"]!.FillWeight = 55;
            grid.Columns["Prioridad"]!.FillWeight = 65;
            grid.Columns["Estado"]!.FillWeight = 65;
        }

        private void BtnRegistrar_Click(object? sender, EventArgs e)
        {
            try
            {
                string idCliente = _recepcionConcrete.GenerarSiguienteIdCliente();
                string idPedido = _recepcionConcrete.GenerarSiguienteIdPedido();

                Cliente cliente = new(
                    idCliente,
                    _txtNombreCliente.Text,
                    _txtDireccionCliente.Text,
                    _txtTelefonoCliente.Text,
                    _txtCodigoPostal.Text);

                TipoPrioridad prioridad = _cmbPrioridad.SelectedItem is TipoPrioridad p
                    ? p
                    : TipoPrioridad.Estandar;

                Paquete paquete = new(
                    _txtNumeroGuia.Text,
                    _txtDescripcionPaquete.Text,
                    (double)_numPesoKg.Value,
                    _txtCodigoPostal.Text,
                    prioridad);

                Pedido pedido = new(
                    idPedido,
                    cliente,
                    paquete,
                    _txtNodoOrigen.Text,
                    _txtNodoDestino.Text);

                _recepcionService.RegistrarEnBuffer(pedido);
                RegistrarEvento($"[ENQUEUE] {pedido.IdPedido} ({pedido.Paquete.NumeroGuia}) ingresado al BufferEstático.");

                AutocompletarCamposDemo();
                ActualizarVistaRecepcion();
            }
            catch (OverflowException ex)
            {
                RegistrarEvento($"[OVERFLOW] {ex.Message}");
                ActualizarVistaRecepcion();
                MessageBox.Show(ex.Message, "BufferEstático Lleno", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) when (ex is ArgumentException or ArgumentOutOfRangeException)
            {
                RegistrarEvento($"[VALIDACIÓN] {ex.Message}");
                MessageBox.Show(ex.Message, "Datos inválidos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnTransferirUno_Click(object? sender, EventArgs e)
        {
            try
            {
                int redimAntes = _recepcionService.AlmacenDinamico.TotalRedimensionamientos;
                Pedido pedido = _recepcionService.TransferirSiguiente();
                int redimDespues = _recepcionService.AlmacenDinamico.TotalRedimensionamientos;

                RegistrarEvento($"[TRANSFERENCIA] {pedido.IdPedido} movido de BufferEstático -> ArregloDinámico (Estado: {pedido.Paquete.Estado}).");
                if (redimDespues > redimAntes)
                {
                    RegistrarEvento($"[RESIZE] ArregloDinámico redimensionado manualmente. Nueva capacidad: {_recepcionService.AlmacenDinamico.Capacidad}.");
                }

                ActualizarVistaRecepcion();
            }
            catch (InvalidOperationException ex)
            {
                RegistrarEvento($"[UNDERFLOW] {ex.Message}");
                MessageBox.Show(ex.Message, "BufferEstático Vacío", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnTransferirTodo_Click(object? sender, EventArgs e)
        {
            try
            {
                int redimAntes = _recepcionService.AlmacenDinamico.TotalRedimensionamientos;
                int cantidad = _recepcionService.TransferirTodo();
                int redimDespues = _recepcionService.AlmacenDinamico.TotalRedimensionamientos;

                RegistrarEvento($"[TRANSFERENCIA LOTE] {cantidad} pedido(s) transferido(s) al ArregloDinámico.");
                if (redimDespues > redimAntes)
                {
                    RegistrarEvento($"[RESIZE] ArregloDinámico alcanzó capacidad {_recepcionService.AlmacenDinamico.Capacidad} ({redimDespues} redimensionamiento(s)).");
                }

                ActualizarVistaRecepcion();
            }
            catch (InvalidOperationException ex)
            {
                RegistrarEvento($"[UNDERFLOW] {ex.Message}");
                MessageBox.Show(ex.Message, "BufferEstático Vacío", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnEliminarArreglo_Click(object? sender, EventArgs e)
        {
            if (_dgvArreglo.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un pedido en la tabla del ArregloDinámico para eliminar.", "Selección requerida", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int indice = _dgvArreglo.SelectedRows[0].Index;
            try
            {
                Pedido eliminado = _recepcionService.EliminarDeAlmacen(indice);
                RegistrarEvento($"[ELIMINADO] Índice {indice} ({eliminado.IdPedido}) eliminado del ArregloDinámico.");
                ActualizarVistaRecepcion();
            }
            catch (ArgumentOutOfRangeException ex)
            {
                RegistrarEvento($"[ERROR ÍNDICE] {ex.Message}");
            }
        }

        private void BtnLimpiarBuffer_Click(object? sender, EventArgs e)
        {
            _recepcionService.LimpiarBuffer();
            RegistrarEvento("[LIMPIEZA] BufferEstático limpiado y referencias liberadas.");
            ActualizarVistaRecepcion();
        }

        private void BtnLimpiarArreglo_Click(object? sender, EventArgs e)
        {
            _recepcionService.LimpiarAlmacen();
            RegistrarEvento("[LIMPIEZA] ArregloDinámico limpiado y referencias liberadas.");
            ActualizarVistaRecepcion();
        }

        private void AutocompletarCamposDemo()
        {
            _txtNombreCliente.Text = $"Cliente Demo {_contadorDemo}";
            _txtDireccionCliente.Text = $"Av. Logística #{100 + _contadorDemo}";
            _txtTelefonoCliente.Text = $"555-01{_contadorDemo:D2}";
            _txtCodigoPostal.Text = $"{44100 + (_contadorDemo % 90)}";
            _txtNumeroGuia.Text = _recepcionConcrete.GenerarSiguienteGuia();
            _txtDescripcionPaquete.Text = _contadorDemo % 2 == 0 ? "Equipo Electrónico" : "Documentación Urgente";
            _numPesoKg.Value = Math.Round((decimal)(1.25 + (_contadorDemo % 7) * 1.5), 2);
            _cmbPrioridad.SelectedItem = _contadorDemo % 2 == 0 ? TipoPrioridad.Express : TipoPrioridad.Estandar;
            _txtNodoOrigen.Text = "ALM-CENTRAL";
            _txtNodoDestino.Text = $"DOM-{_contadorDemo:D3}";
            _contadorDemo++;
        }

        private void ActualizarVistaRecepcion()
        {
            var buffer = _recepcionService.BufferRecepcion;
            var arreglo = _recepcionService.AlmacenDinamico;

            // Métricas BufferEstático
            _lblMetricasBuffer.Text =
                $"Cantidad: {buffer.Cantidad}/{buffer.Capacidad} | Libre: {buffer.EspacioDisponible} | " +
                $"Cabeza: {buffer.IndiceCabeza} | Cola: {buffer.IndiceCola} | Desbordamientos: {buffer.DesbordamientosDetectados}";

            if (buffer.EstaLleno)
            {
                _lblEstadoBuffer.Text = $"Estado: LLENO ({buffer.PorcentajeUso:F0}%)";
                _lblEstadoBuffer.ForeColor = EstilosUI.ColorPeligro;
            }
            else if (buffer.EstaVacio)
            {
                _lblEstadoBuffer.Text = "Estado: VACÍO (0%)";
                _lblEstadoBuffer.ForeColor = EstilosUI.ColorTextoSecundario;
            }
            else
            {
                _lblEstadoBuffer.Text = $"Estado: EN USO ({buffer.PorcentajeUso:F0}%)";
                _lblEstadoBuffer.ForeColor = EstilosUI.ColorSecundario;
            }

            _pbBuffer.Value = Math.Clamp((int)Math.Round(buffer.PorcentajeUso), 0, 100);

            _dgvBuffer.Rows.Clear();
            for (int i = 0; i < buffer.Cantidad; i++)
            {
                Pedido p = buffer.ObtenerEn(i);
                _dgvBuffer.Rows.Add(
                    i,
                    p.IdPedido,
                    p.Paquete.NumeroGuia,
                    p.Cliente.Nombre,
                    p.Paquete.Descripcion,
                    p.Paquete.PesoKg.ToString("F2"),
                    p.Paquete.Prioridad.ToString(),
                    p.Paquete.Estado.ToString());
            }

            // Métricas ArregloDinámico
            _lblMetricasArreglo.Text =
                $"Cantidad: {arreglo.Cantidad} | Capacidad Física: {arreglo.Capacidad} | " +
                $"Ocupación: {arreglo.PorcentajeOcupacion:F0}% | Redimensionamientos: {arreglo.TotalRedimensionamientos}";
            _pbArreglo.Value = Math.Clamp((int)Math.Round(arreglo.PorcentajeOcupacion), 0, 100);

            _dgvArreglo.Rows.Clear();
            for (int i = 0; i < arreglo.Cantidad; i++)
            {
                Pedido p = arreglo[i];
                _dgvArreglo.Rows.Add(
                    i,
                    p.IdPedido,
                    p.Paquete.NumeroGuia,
                    p.Cliente.Nombre,
                    p.Paquete.Descripcion,
                    p.Paquete.PesoKg.ToString("F2"),
                    p.Paquete.Prioridad.ToString(),
                    p.Paquete.Estado.ToString());
            }
        }

        private void RegistrarEvento(string mensaje)
        {
            string linea = $"[{DateTime.Now:HH:mm:ss}] {mensaje}{Environment.NewLine}";
            _txtBitacora.AppendText(linea);
        }

        #region Pestaña 2: Despacho y Auditoría

        private void ConstruirPestanaDespacho(TabPage tab)
        {
            tab.Padding = new Padding(12);

            TableLayoutPanel layoutPrincipal = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 420F));
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Panel panelIzquierdo = ConstruirPanelControlDespacho();
            Panel panelDerecho = ConstruirPanelVisualizacionDespacho();

            layoutPrincipal.Controls.Add(panelIzquierdo, 0, 0);
            layoutPrincipal.Controls.Add(panelDerecho, 1, 0);
            tab.Controls.Add(layoutPrincipal);
        }

        private Panel ConstruirPanelControlDespacho()
        {
            Panel contenedor = new()
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 0, 10, 0)
            };

            TableLayoutPanel pilaVertical = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            pilaVertical.RowStyles.Add(new RowStyle(SizeType.Absolute, 335F));
            pilaVertical.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // 1. Grupo Control de Despacho y Auditoría
            GroupBox grpControl = new()
            {
                Text = "Control de Despacho, Flota y Pila Undo",
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                BackColor = EstilosUI.ColorPanel,
                Padding = new Padding(10)
            };

            TableLayoutPanel tblControl = new()
            {
                Dock = DockStyle.Top,
                Height = 105,
                ColumnCount = 2,
                RowCount = 3,
                Padding = new Padding(2)
            };
            tblControl.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tblControl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblControl.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tblControl.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tblControl.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));

            _cmbVehiculoDespacho = new ComboBox
            {
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteNormal,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(6, 3, 2, 3)
            };
            for (int i = 0; i < _despachoService.Flota.Cantidad; i++)
            {
                Vehiculo v = _despachoService.Flota[i];
                _cmbVehiculoDespacho.Items.Add($"{v.IdVehiculo} [{v.Placa}] (Cap: {v.CapacidadKg:F0} kg)");
            }
            if (_cmbVehiculoDespacho.Items.Count > 0)
                _cmbVehiculoDespacho.SelectedIndex = 0;

            _txtIdPedidoEstado = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteNormal,
                PlaceholderText = "Ej. PED-0001 (clic en tabla)",
                Margin = new Padding(6, 3, 2, 3)
            };

            _cmbEstadoManual = new ComboBox
            {
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteNormal,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(6, 3, 2, 3)
            };
            _cmbEstadoManual.Items.Add(EstadoPedido.EnAlmacen);
            _cmbEstadoManual.Items.Add(EstadoPedido.EnRuta);
            _cmbEstadoManual.Items.Add(EstadoPedido.Entregado);
            _cmbEstadoManual.Items.Add(EstadoPedido.Cancelado);
            _cmbEstadoManual.SelectedIndex = 2; // Entregado por defecto

            AgregarFilaFormulario(tblControl, 0, "Vehículo Destino:", _cmbVehiculoDespacho);
            AgregarFilaFormulario(tblControl, 1, "ID Pedido:", _txtIdPedidoEstado);
            AgregarFilaFormulario(tblControl, 2, "Nuevo Estado:", _cmbEstadoManual);

            TableLayoutPanel tblBotones = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(0, 8, 0, 0)
            };
            tblBotones.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tblBotones.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tblBotones.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tblBotones.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));

            Button btnImportar = new() { Text = "1. Importar Pedidos a Cola", Dock = DockStyle.Fill, Margin = new Padding(2, 3, 2, 3) };
            EstilosUI.EstilizarBoton(btnImportar, EstilosUI.ColorPrimario);
            btnImportar.Click += BtnImportarCola_Click;

            Button btnDespachar = new() { Text = "2. Despachar Siguiente a Vehículo", Dock = DockStyle.Fill, Margin = new Padding(2, 3, 2, 3) };
            EstilosUI.EstilizarBoton(btnDespachar, EstilosUI.ColorSecundario);
            btnDespachar.Click += BtnDespacharVehiculo_Click;

            Button btnCambiarEstado = new() { Text = "3. Cambiar Estado Manual", Dock = DockStyle.Fill, Margin = new Padding(2, 3, 2, 3) };
            EstilosUI.EstilizarBoton(btnCambiarEstado, EstilosUI.ColorAdvertencia);
            btnCambiarEstado.Click += BtnCambiarEstadoManual_Click;

            Button btnRevertir = new() { Text = "4. Revertir Última Operación (Pila Undo)", Dock = DockStyle.Fill, Margin = new Padding(2, 3, 2, 3) };
            EstilosUI.EstilizarBoton(btnRevertir, EstilosUI.ColorPeligro);
            btnRevertir.Click += BtnRevertirAuditoria_Click;

            tblBotones.Controls.Add(btnImportar, 0, 0);
            tblBotones.Controls.Add(btnDespachar, 0, 1);
            tblBotones.Controls.Add(btnCambiarEstado, 0, 2);
            tblBotones.Controls.Add(btnRevertir, 0, 3);

            grpControl.Controls.Add(tblBotones);
            grpControl.Controls.Add(tblControl);

            // 2. Bitácora de Despacho
            GroupBox grpBitacora = new()
            {
                Text = "Bitácora de Despacho, Capacidad y Auditoría",
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                BackColor = EstilosUI.ColorPanel,
                Padding = new Padding(8)
            };

            _txtBitacoraDespacho = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Font = EstilosUI.FuenteMonoespaciada,
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.FromArgb(226, 232, 240)
            };
            grpBitacora.Controls.Add(_txtBitacoraDespacho);

            pilaVertical.Controls.Add(grpControl, 0, 0);
            pilaVertical.Controls.Add(grpBitacora, 0, 1);
            contenedor.Controls.Add(pilaVertical);

            return contenedor;
        }

        private Panel ConstruirPanelVisualizacionDespacho()
        {
            Panel contenedor = new() { Dock = DockStyle.Fill };

            TableLayoutPanel layoutDerecho = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3
            };
            layoutDerecho.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
            layoutDerecho.RowStyles.Add(new RowStyle(SizeType.Percent, 28F));
            layoutDerecho.RowStyles.Add(new RowStyle(SizeType.Percent, 37F));

            // Panel 1: ColaPrioridad
            GroupBox grpCola = new()
            {
                Text = "TDA 3: ColaPrioridad<Pedido> (Min-Heap: Express = 1 antes que Estándar = 2, FIFO en empate)",
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                BackColor = EstilosUI.ColorPanel,
                Padding = new Padding(10)
            };

            TableLayoutPanel layoutCola = new() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            layoutCola.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutCola.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            _lblMetricasCola = new Label
            {
                AutoSize = true,
                Font = EstilosUI.FuenteNormal,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                Margin = new Padding(0, 2, 0, 6)
            };

            _dgvColaPrioridad = new DataGridView { Dock = DockStyle.Fill };
            EstilosUI.ConfigurarGrid(_dgvColaPrioridad);
            _dgvColaPrioridad.Columns.Add("Orden", "Orden");
            _dgvColaPrioridad.Columns.Add("IdPedido", "ID Pedido");
            _dgvColaPrioridad.Columns.Add("Guia", "Guía");
            _dgvColaPrioridad.Columns.Add("Cliente", "Cliente");
            _dgvColaPrioridad.Columns.Add("Peso", "Peso (kg)");
            _dgvColaPrioridad.Columns.Add("Prioridad", "Prioridad");
            _dgvColaPrioridad.Columns.Add("Estado", "Estado");
            _dgvColaPrioridad.Columns["Orden"]!.FillWeight = 45;
            _dgvColaPrioridad.Columns["Peso"]!.FillWeight = 60;
            _dgvColaPrioridad.CellClick += (_, e) =>
            {
                if (e.RowIndex >= 0)
                    _txtIdPedidoEstado.Text = _dgvColaPrioridad.Rows[e.RowIndex].Cells["IdPedido"].Value?.ToString() ?? string.Empty;
            };

            layoutCola.Controls.Add(_lblMetricasCola, 0, 0);
            layoutCola.Controls.Add(_dgvColaPrioridad, 0, 1);
            grpCola.Controls.Add(layoutCola);

            // Panel 2: Flota de Vehículos
            GroupBox grpFlota = new()
            {
                Text = "Flota de Vehículos y Asignación de Carga",
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                BackColor = EstilosUI.ColorPanel,
                Padding = new Padding(10)
            };

            _dgvFlota = new DataGridView { Dock = DockStyle.Fill };
            EstilosUI.ConfigurarGrid(_dgvFlota);
            _dgvFlota.Columns.Add("IdVehiculo", "ID Vehículo");
            _dgvFlota.Columns.Add("Placa", "Placa");
            _dgvFlota.Columns.Add("Capacidad", "Capacidad (kg)");
            _dgvFlota.Columns.Add("CargaActual", "Carga Actual (kg)");
            _dgvFlota.Columns.Add("Ocupacion", "Ocupación (%)");
            _dgvFlota.Columns.Add("Pedidos", "Pedidos Asignados");
            _dgvFlota.Columns.Add("Disponible", "Disponible");
            _dgvFlota.CellClick += (_, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < _cmbVehiculoDespacho.Items.Count)
                    _cmbVehiculoDespacho.SelectedIndex = e.RowIndex;
            };
            grpFlota.Controls.Add(_dgvFlota);

            // Panel 3: Pila de Auditoría
            GroupBox grpPila = new()
            {
                Text = "TDA 4: Pila<RegistroAuditoria> (Nodos Enlazados LIFO — Tope arriba)",
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                BackColor = EstilosUI.ColorPanel,
                Padding = new Padding(10)
            };

            TableLayoutPanel layoutPila = new() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            layoutPila.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutPila.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            _lblMetricasPila = new Label
            {
                AutoSize = true,
                Font = EstilosUI.FuenteNormal,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                Margin = new Padding(0, 2, 0, 6)
            };

            _dgvPilaAuditoria = new DataGridView { Dock = DockStyle.Fill };
            EstilosUI.ConfigurarGrid(_dgvPilaAuditoria);
            _dgvPilaAuditoria.Columns.Add("IdOp", "ID Op.");
            _dgvPilaAuditoria.Columns.Add("Hora", "Hora");
            _dgvPilaAuditoria.Columns.Add("IdPedido", "ID Pedido");
            _dgvPilaAuditoria.Columns.Add("Guia", "Guía");
            _dgvPilaAuditoria.Columns.Add("EstadoAnt", "Estado Ant.");
            _dgvPilaAuditoria.Columns.Add("EstadoNuevo", "Estado Nuevo");
            _dgvPilaAuditoria.Columns.Add("Vehiculo", "Vehículo");
            _dgvPilaAuditoria.Columns.Add("Descripcion", "Descripción");
            _dgvPilaAuditoria.Columns["IdOp"]!.FillWeight = 55;
            _dgvPilaAuditoria.Columns["Hora"]!.FillWeight = 55;
            _dgvPilaAuditoria.Columns["Descripcion"]!.FillWeight = 160;
            _dgvPilaAuditoria.CellClick += (_, e) =>
            {
                if (e.RowIndex >= 0)
                    _txtIdPedidoEstado.Text = _dgvPilaAuditoria.Rows[e.RowIndex].Cells["IdPedido"].Value?.ToString() ?? string.Empty;
            };

            layoutPila.Controls.Add(_lblMetricasPila, 0, 0);
            layoutPila.Controls.Add(_dgvPilaAuditoria, 0, 1);
            grpPila.Controls.Add(layoutPila);

            layoutDerecho.Controls.Add(grpCola, 0, 0);
            layoutDerecho.Controls.Add(grpFlota, 0, 1);
            layoutDerecho.Controls.Add(grpPila, 0, 2);
            contenedor.Controls.Add(layoutDerecho);

            return contenedor;
        }

        private void BtnImportarCola_Click(object? sender, EventArgs e)
        {
            int importados = _despachoService.ImportarDesdeAlmacen(_recepcionService.AlmacenDinamico);
            if (importados == 0)
            {
                RegistrarEventoDespacho("[IMPORTACIÓN] No hay nuevos pedidos en estado EnAlmacen para importar.");
            }
            else
            {
                RegistrarEventoDespacho($"[IMPORTACIÓN] Se encolaron {importados} pedido(s) en la ColaPrioridad.");
            }

            ActualizarVistaDespacho();
        }

        private void BtnDespacharVehiculo_Click(object? sender, EventArgs e)
        {
            if (_cmbVehiculoDespacho.SelectedIndex < 0)
            {
                MessageBox.Show("Seleccione un vehículo de la flota.", "Vehículo requerido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string idVehiculo = _despachoService.Flota[_cmbVehiculoDespacho.SelectedIndex].IdVehiculo;
            try
            {
                Pedido despachado = _despachoService.DespacharSiguienteAVehiculo(idVehiculo);
                RegistrarEventoDespacho(
                    $"[DESPACHO] {despachado.IdPedido} ({despachado.Paquete.Prioridad}, {despachado.Paquete.PesoKg:F2} kg) asignado a {idVehiculo} -> EnRuta.");
                ActualizarVistaRecepcion();
                ActualizarVistaDespacho();
            }
            catch (InvalidOperationException ex)
            {
                RegistrarEventoDespacho($"[ERROR DESPACHO] {ex.Message}");
                MessageBox.Show(ex.Message, "Operación rechazada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnCambiarEstadoManual_Click(object? sender, EventArgs e)
        {
            if (_cmbEstadoManual.SelectedItem is not EstadoPedido nuevoEstado)
                return;

            try
            {
                RegistroAuditoria reg = _despachoService.CambiarEstadoManual(
                    _txtIdPedidoEstado.Text,
                    nuevoEstado,
                    _recepcionService.AlmacenDinamico);

                RegistrarEventoDespacho($"[ESTADO] {reg.IdPedido}: {reg.EstadoAnterior} -> {reg.EstadoNuevo} (Auditado: {reg.IdOperacion}).");
                ActualizarVistaRecepcion();
                ActualizarVistaDespacho();
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                RegistrarEventoDespacho($"[ERROR ESTADO] {ex.Message}");
                MessageBox.Show(ex.Message, "No se pudo cambiar el estado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnRevertirAuditoria_Click(object? sender, EventArgs e)
        {
            try
            {
                RegistroAuditoria revertido = _despachoService.RevertirUltimaAccion(_recepcionService.AlmacenDinamico);
                RegistrarEventoDespacho(
                    $"[UNDO {revertido.IdOperacion}] {revertido.IdPedido} restaurado a {revertido.EstadoAnterior}" +
                    (revertido.IdVehiculoAsignado is not null ? $" (descargado de {revertido.IdVehiculoAsignado} y reencolado)." : "."));
                ActualizarVistaRecepcion();
                ActualizarVistaDespacho();
            }
            catch (InvalidOperationException ex)
            {
                RegistrarEventoDespacho($"[UNDO VACÍO] {ex.Message}");
                MessageBox.Show(ex.Message, "Pila de Auditoría Vacía", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ActualizarVistaDespacho()
        {
            // 1. ColaPrioridad
            Pedido[] ordenados = _despachoService.ColaDespacho.ObtenerElementosOrdenados();
            int expressCount = 0;
            int estandarCount = 0;

            _dgvColaPrioridad.Rows.Clear();
            for (int i = 0; i < ordenados.Length; i++)
            {
                Pedido p = ordenados[i];
                if (p.Paquete.Prioridad == TipoPrioridad.Express)
                    expressCount++;
                else
                    estandarCount++;

                _dgvColaPrioridad.Rows.Add(
                    i + 1,
                    p.IdPedido,
                    p.Paquete.NumeroGuia,
                    p.Cliente.Nombre,
                    p.Paquete.PesoKg.ToString("F2"),
                    p.Paquete.Prioridad.ToString(),
                    p.Paquete.Estado.ToString());
            }

            _lblMetricasCola.Text =
                $"En cola: {_despachoService.ColaDespacho.Cantidad} | Express: {expressCount} | Estándar: {estandarCount} | " +
                $"Capacidad Heap: {_despachoService.ColaDespacho.Capacidad}";

            // 2. Flota de Vehículos
            _dgvFlota.Rows.Clear();
            for (int i = 0; i < _despachoService.Flota.Cantidad; i++)
            {
                Vehiculo v = _despachoService.Flota[i];
                double ocupacion = v.CapacidadKg > 0 ? (v.CargaActualKg * 100.0) / v.CapacidadKg : 0;
                int pedidosAsignados = _despachoService.ContarPedidosAsignados(v.IdVehiculo);

                _dgvFlota.Rows.Add(
                    v.IdVehiculo,
                    v.Placa,
                    v.CapacidadKg.ToString("F2"),
                    v.CargaActualKg.ToString("F2"),
                    $"{ocupacion:F1}%",
                    pedidosAsignados,
                    v.Disponible ? "Sí" : "Lleno");
            }

            // 3. Pila de Auditoría (LIFO)
            RegistroAuditoria[] historial = _despachoService.PilaAuditoria.ObtenerHistorial();
            _lblMetricasPila.Text =
                $"Registros en Pila: {_despachoService.PilaAuditoria.Cantidad} | " +
                $"Tope actual: {(_despachoService.PilaAuditoria.EstaVacia ? "Ninguno (Vacía)" : _despachoService.PilaAuditoria.Peek().IdOperacion)}";

            _dgvPilaAuditoria.Rows.Clear();
            for (int i = 0; i < historial.Length; i++)
            {
                RegistroAuditoria r = historial[i];
                _dgvPilaAuditoria.Rows.Add(
                    r.IdOperacion,
                    r.FechaHora.ToString("HH:mm:ss"),
                    r.IdPedido,
                    r.NumeroGuia,
                    r.EstadoAnterior.ToString(),
                    r.EstadoNuevo.ToString(),
                    r.IdVehiculoAsignado ?? "—",
                    r.DescripcionAccion);
            }
        }

        private void RegistrarEventoDespacho(string mensaje)
        {
            string linea = $"[{DateTime.Now:HH:mm:ss}] {mensaje}{Environment.NewLine}";
            _txtBitacoraDespacho.AppendText(linea);
        }

        #endregion
    }
}
