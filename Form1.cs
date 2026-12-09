using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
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
        private readonly IIndexacionService _indexacionService;
        private readonly IRuteoService _ruteoService;
        private readonly IBenchmarkOrdenamientoService _benchmarkService;
        private readonly SuitePruebasSistema _suitePruebas;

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
        private ComboBox _cmbVerticeOrigen = null!;
        private ComboBox _cmbVerticeDestino = null!;

        private Label _lblMetricasBuffer = null!;
        private Label _lblEstadoBuffer = null!;
        private ProgressBar _pbBuffer = null!;
        private DataGridView _dgvBuffer = null!;

        private Label _lblMetricasArreglo = null!;
        private Label _lblEstadoArreglo = null!;
        private ProgressBar _pbArreglo = null!;
        private DataGridView _dgvArreglo = null!;

        private static readonly string[] DescripcionesDemo =
        [
            "Documentación Urgente",
            "Equipo Electrónico",
            "Refacciones Industriales",
            "Insumos Médicos Urgentes",
            "Ropa y Calzado",
            "Herramienta Mecánica",
            "Libros y Material Escolar",
            "Componentes de Cómputo",
            "Muestra de Laboratorio Urgente",
            "Accesorios Automotrices",
            "Contrato Legal Urgente",
            "Artículos para el Hogar",
            "Material de Empaque y Embalaje",
            "Medicamentos Refrigerados Urgentes"
        ];

        private static readonly decimal[] PesosDemoKg =
        [
            0.85M, 6.20M, 15.40M, 2.80M, 2.30M, 11.75M, 4.10M,
            3.60M, 1.25M, 7.90M, 0.65M, 9.50M, 5.20M, 3.10M
        ];

        private int _contadorDemo = 1;
        private bool _actualizandoPrioridadAutomaticamente;

        // Controles de la pestaña 2: Despacho y Auditoría
        private ComboBox _cmbVehiculoDespacho = null!;
        private ComboBox _cmbEstadoManual = null!;
        private TextBox _txtIdPedidoEstado = null!;
        private Label _lblMetricasCola = null!;
        private DataGridView _dgvColaPrioridad = null!;
        private DataGridView _dgvFlota = null!;
        private Label _lblMetricasPila = null!;
        private DataGridView _dgvPilaAuditoria = null!;

        // Controles de la pestaña 3: Catálogo e Índice
        private TextBox _txtCatalogoGuia = null!;
        private TextBox _txtCatalogoCliente = null!;
        private TextBox _txtCatalogoDescripcion = null!;
        private NumericUpDown _numCatalogoPeso = null!;
        private ComboBox _cmbCatalogoPrioridad = null!;
        private NumericUpDown _numTamanoLote = null!;
        private TextBox _txtBuscarGuia = null!;
        private Label _lblResultadoBusqueda = null!;
        private Label _lblComparativaHash = null!;
        private Label _lblComparativaSecuencial = null!;
        private Label _lblAceleracion = null!;
        private Label _lblMetricasTablaHash = null!;
        private DataGridView _dgvCatalogo = null!;
        private int _contadorCatalogo = 1;

        // Controles de la pestaña 4: Red Logística y Ruteo
        private TextBox _txtNodoId = null!;
        private TextBox _txtNodoNombre = null!;
        private ComboBox _cmbNodoTipo = null!;
        private TextBox _txtNodoDireccion = null!;
        private ComboBox _cmbAristaOrigen = null!;
        private ComboBox _cmbAristaDestino = null!;
        private NumericUpDown _numAristaDistancia = null!;
        private NumericUpDown _numAristaTiempo = null!;
        private NumericUpDown _numAristaCosto = null!;
        private ComboBox _cmbPedidoRuteo = null!;
        private ComboBox _cmbRutaOrigen = null!;
        private ComboBox _cmbRutaDestino = null!;
        private ComboBox _cmbCriterioRuta = null!;
        private Label _lblResumenRuta = null!;
        private Label _lblTotalesRuta = null!;
        private LienzoGrafoPanel _panelMapaGrafo = null!;
        private DataGridView _dgvHojaRuta = null!;
        private DataGridView _dgvAristasRed = null!;
        private DataGridView _dgvNodosRed = null!;
        private ResultadoRutaOptima? _ultimaRutaCalculada;

        // Controles de la pestaña 5: Ordenamiento y Benchmarks
        private ComboBox _cmbTamanoBenchmark = null!;
        private ComboBox _cmbEscenarioBenchmark = null!;
        private ComboBox _cmbCriterioOrdenamiento = null!;
        private CheckBox _chkContrasteCuadratico = null!;
        private DataGridView _dgvResultadosBenchmark = null!;
        private Label _lblResumenMuestra = null!;
        private DataGridView _dgvMuestraOrdenada = null!;

        // Controles de la pestaña 6: Pruebas y Casos Borde
        private Label _lblResumenPruebas = null!;
        private DataGridView _dgvResultadosPruebas = null!;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="Form1"/>.
        /// </summary>
        public Form1()
        {
            InitializeComponent();

            _recepcionConcrete = new RecepcionService(capacidadBuffer: 5, capacidadInicialAlmacen: 4);
            _recepcionService = _recepcionConcrete;
            _despachoService = new ServicioDespacho();
            _indexacionService = new ServicioIndexacionBusqueda();
            _ruteoService = new ServicioRuteoDijkstra();
            _benchmarkService = new ServicioBenchmarkOrdenamiento();
            _suitePruebas = new SuitePruebasSistema();

            InicializarInterfazBase();
            RefrescarCombosVerticesRecepcion();
            AutocompletarCamposDemo();
            ActualizarVistaRecepcion();
            ActualizarVistaDespacho();
            ActualizarVistaCatalogo();
            ActualizarVistaRedLogistica();
            RegistrarEvento("Sistema inicializado. BufferEstático(Cap=5) y ArregloDinámico(CapInicial=4) listos.");
            RegistrarEventoDespacho("Módulo de Despacho y Auditoría listo. Flota base: 3 vehículos cargados.");
            RegistrarEventoCatalogo("TablaHashPaquetes(Cubetas=17, Umbral=0.75) y Catálogo Secuencial listos.");
            RegistrarEventoRuteo($"Red logística inicial cargada ({_ruteoService.Grafo.CantidadNodos} nodos, {_ruteoService.Grafo.CantidadAristas} aristas).");
            RegistrarEventoBenchmarks("Módulo de Ordenamiento (QuickSort Mediana de 3 vs InsertionSort O(n²)) listo.");
            RegistrarEventoPruebas("Suite de Pruebas y Casos Borde lista para ejecutarse.");
        }

        private void InicializarInterfazBase()
        {
            BackColor = EstilosUI.ColorFondoPrincipal;
            Font = EstilosUI.FuenteNormal;

            Panel panelEncabezado = new()
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(0, 76),
                BackColor = Color.FromArgb(15, 23, 42),
                Padding = new Padding(16, 10, 16, 14)
            };

            TableLayoutPanel layoutEncabezado = new()
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                RowCount = 2
            };
            layoutEncabezado.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutEncabezado.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Label lblTitulo = new()
            {
                Text = "Sistema de Gestión Logística y Ruteo Dinámico de Envíos",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 3)
            };

            Label lblSubtitulo = new()
            {
                Text = "Estructuras de Datos desde cero (Sin colecciones genéricas nativas de .NET)",
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                AutoSize = true,
                Margin = new Padding(2, 0, 0, 4)
            };

            layoutEncabezado.Controls.Add(lblTitulo, 0, 0);
            layoutEncabezado.Controls.Add(lblSubtitulo, 0, 1);
            panelEncabezado.Controls.Add(layoutEncabezado);

            _tabControlPrincipal = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteSubtitulo,
                Padding = new Point(12, 6)
            };

            TabPage tabRecepcion = new("1. Recepción y TDAs") { BackColor = EstilosUI.ColorFondoPrincipal };
            TabPage tabDespacho = new("2. Despacho y Auditoría") { BackColor = EstilosUI.ColorFondoPrincipal };
            TabPage tabCatalogo = new("3. Catálogo e Índice") { BackColor = EstilosUI.ColorFondoPrincipal };
            TabPage tabRed = new("4. Red Logística y Ruteo") { BackColor = EstilosUI.ColorFondoPrincipal };
            TabPage tabBenchmarks = new("5. Ordenamiento y Benchmarks") { BackColor = EstilosUI.ColorFondoPrincipal };
            TabPage tabPruebas = new("6. Pruebas y Casos Borde") { BackColor = EstilosUI.ColorFondoPrincipal };

            ConstruirPestanaRecepcion(tabRecepcion);
            ConstruirPestanaDespacho(tabDespacho);
            ConstruirPestanaCatalogo(tabCatalogo);
            ConstruirPestanaRedLogistica(tabRed);
            ConstruirPestanaBenchmarks(tabBenchmarks);
            ConstruirPestanaPruebas(tabPruebas);

            _tabControlPrincipal.SelectedIndexChanged += (_, _) =>
            {
                ActualizarVistaRecepcion();
                ActualizarVistaDespacho();
                ActualizarVistaCatalogo();
                ActualizarSelectorPedidosRuteo();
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
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 480F));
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
                RowCount = 2
            };
            pilaVertical.RowStyles.Add(new RowStyle(SizeType.Percent, 72F));
            pilaVertical.RowStyles.Add(new RowStyle(SizeType.Percent, 28F));

            // 1. Grupo Registro
            GroupBox grpRegistro = new()
            {
                Text = "Registro de Cliente y Paquete (BufferEstático)",
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                BackColor = EstilosUI.ColorPanel,
                Padding = new Padding(12, 16, 12, 10)
            };

            TableLayoutPanel layoutRegistro = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            layoutRegistro.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutRegistro.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            TableLayoutPanel tblForm = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 10,
                Padding = new Padding(2, 4, 2, 4)
            };
            tblForm.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            tblForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int r = 0; r < 10; r++)
            {
                tblForm.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            }

            _txtNombreCliente = new TextBox { Dock = DockStyle.Fill, Font = EstilosUI.FuenteNormal, Margin = new Padding(6, 3, 2, 3) };
            _txtDireccionCliente = new TextBox { Dock = DockStyle.Fill, Font = EstilosUI.FuenteNormal, Margin = new Padding(6, 3, 2, 3) };
            _txtTelefonoCliente = new TextBox { Dock = DockStyle.Fill, Font = EstilosUI.FuenteNormal, Margin = new Padding(6, 3, 2, 3) };
            _txtCodigoPostal = new TextBox { Dock = DockStyle.Fill, Font = EstilosUI.FuenteNormal, Margin = new Padding(6, 3, 2, 3) };
            _txtNumeroGuia = new TextBox { Dock = DockStyle.Fill, Font = EstilosUI.FuenteNormal, Margin = new Padding(6, 3, 2, 3) };
            _txtDescripcionPaquete = new TextBox { Dock = DockStyle.Fill, Font = EstilosUI.FuenteNormal, Margin = new Padding(6, 3, 2, 3) };
            _txtDescripcionPaquete.TextChanged += TxtDescripcionPaquete_TextChanged;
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

            _cmbVerticeOrigen = new ComboBox
            {
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteNormal,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(6, 3, 2, 3)
            };
            _cmbVerticeDestino = new ComboBox
            {
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteNormal,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(6, 3, 2, 3)
            };

            AgregarFilaFormulario(tblForm, 0, "Cliente:", _txtNombreCliente);
            AgregarFilaFormulario(tblForm, 1, "Dirección:", _txtDireccionCliente);
            AgregarFilaFormulario(tblForm, 2, "Teléfono:", _txtTelefonoCliente);
            AgregarFilaFormulario(tblForm, 3, "Código Postal:", _txtCodigoPostal);
            AgregarFilaFormulario(tblForm, 4, "Núm. Guía:", _txtNumeroGuia);
            AgregarFilaFormulario(tblForm, 5, "Descripción:", _txtDescripcionPaquete);
            AgregarFilaFormulario(tblForm, 6, "Peso (kg):", _numPesoKg);
            AgregarFilaFormulario(tblForm, 7, "Prioridad:", _cmbPrioridad);
            AgregarFilaFormulario(tblForm, 8, "Vértice Origen:", _cmbVerticeOrigen);
            AgregarFilaFormulario(tblForm, 9, "Vértice Destino:", _cmbVerticeDestino);

            TableLayoutPanel panelBotonesForm = new()
            {
                Dock = DockStyle.Fill,
                Height = 42,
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

            layoutRegistro.Controls.Add(tblForm, 0, 0);
            layoutRegistro.Controls.Add(panelBotonesForm, 0, 1);
            grpRegistro.Controls.Add(layoutRegistro);

            // 2. Grupo Operaciones TDA
            GroupBox grpOps = new()
            {
                Text = "Operaciones de Transferencia y Gestión TDA",
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                BackColor = EstilosUI.ColorPanel,
                Padding = new Padding(10, 14, 10, 10)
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

            Button btnTransferirUno = new() { Text = "Transferir Siguiente →", Dock = DockStyle.Fill, Margin = new Padding(5) };
            EstilosUI.EstilizarBoton(btnTransferirUno, EstilosUI.ColorSecundario);
            btnTransferirUno.Click += BtnTransferirUno_Click;

            Button btnTransferirTodo = new() { Text = "Transferir Todo →", Dock = DockStyle.Fill, Margin = new Padding(5) };
            EstilosUI.EstilizarBoton(btnTransferirTodo, EstilosUI.ColorPrimario);
            btnTransferirTodo.Click += BtnTransferirTodo_Click;

            Button btnEliminarArreglo = new() { Text = "Eliminar de Arreglo", Dock = DockStyle.Fill, Margin = new Padding(5) };
            EstilosUI.EstilizarBoton(btnEliminarArreglo, EstilosUI.ColorAdvertencia);
            btnEliminarArreglo.Click += BtnEliminarArreglo_Click;

            Button btnLimpiarBuffer = new() { Text = "Limpiar Buffer", Dock = DockStyle.Fill, Margin = new Padding(5) };
            EstilosUI.EstilizarBoton(btnLimpiarBuffer, EstilosUI.ColorPeligro);
            btnLimpiarBuffer.Click += BtnLimpiarBuffer_Click;

            Button btnLimpiarArreglo = new() { Text = "Limpiar Arreglo", Dock = DockStyle.Fill, Margin = new Padding(5) };
            EstilosUI.EstilizarBoton(btnLimpiarArreglo, EstilosUI.ColorPeligro);
            btnLimpiarArreglo.Click += BtnLimpiarArreglo_Click;

            tblOps.Controls.Add(btnTransferirUno, 0, 0);
            tblOps.Controls.Add(btnTransferirTodo, 1, 0);
            tblOps.Controls.Add(btnEliminarArreglo, 0, 1);
            tblOps.Controls.Add(btnLimpiarBuffer, 1, 1);
            tblOps.Controls.Add(btnLimpiarArreglo, 0, 2);
            tblOps.SetColumnSpan(btnLimpiarArreglo, 2);
            grpOps.Controls.Add(tblOps);

            pilaVertical.Controls.Add(grpRegistro, 0, 0);
            pilaVertical.Controls.Add(grpOps, 0, 1);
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
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(0, 2, 0, 8)
            };
            panelInfoArreglo.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panelInfoArreglo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelInfoArreglo.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panelInfoArreglo.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            _lblMetricasArreglo = new Label
            {
                AutoSize = true,
                Font = EstilosUI.FuenteNormal,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                Margin = new Padding(0, 0, 0, 4)
            };
            _lblEstadoArreglo = new Label
            {
                AutoSize = true,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoSecundario,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 2, 12, 0)
            };
            _pbArreglo = new ProgressBar
            {
                Width = 320,
                Height = 18,
                Minimum = 0,
                Maximum = 100,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 2, 0, 0)
            };

            panelInfoArreglo.Controls.Add(_lblMetricasArreglo, 0, 0);
            panelInfoArreglo.SetColumnSpan(_lblMetricasArreglo, 2);
            panelInfoArreglo.Controls.Add(_lblEstadoArreglo, 0, 1);
            panelInfoArreglo.Controls.Add(_pbArreglo, 1, 1);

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
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 2, 4, 2)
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

            grid.Columns["Indice"]!.FillWeight = 55;
            grid.Columns["IdPedido"]!.FillWeight = 85;
            grid.Columns["Guia"]!.FillWeight = 85;
            grid.Columns["Cliente"]!.FillWeight = 115;
            grid.Columns["Descripcion"]!.FillWeight = 135;
            grid.Columns["Peso"]!.FillWeight = 65;
            grid.Columns["Prioridad"]!.FillWeight = 75;
            grid.Columns["Estado"]!.FillWeight = 75;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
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

                string verticeOrigen = _cmbVerticeOrigen.SelectedItem?.ToString() ?? string.Empty;
                string verticeDestino = _cmbVerticeDestino.SelectedItem?.ToString() ?? string.Empty;

                if (string.Equals(verticeOrigen, verticeDestino, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        "El Vértice Origen y el Vértice Destino no pueden ser el mismo vértice. Seleccione un destino distinto.",
                        "Auto-referencia no permitida",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                Pedido pedido = new(
                    idPedido,
                    cliente,
                    paquete,
                    verticeOrigen,
                    verticeDestino);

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

        private void TxtDescripcionPaquete_TextChanged(object? sender, EventArgs e)
        {
            if (_actualizandoPrioridadAutomaticamente || _cmbPrioridad is null)
                return;

            string texto = _txtDescripcionPaquete.Text;
            if (string.IsNullOrWhiteSpace(texto))
                return;

            bool contieneUrgente = CultureInfo.InvariantCulture.CompareInfo.IndexOf(
                texto,
                "urgente",
                CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;

            if (contieneUrgente && _cmbPrioridad.SelectedItem is TipoPrioridad.Estandar)
            {
                _actualizandoPrioridadAutomaticamente = true;
                try
                {
                    _cmbPrioridad.SelectedItem = TipoPrioridad.Express;
                }
                finally
                {
                    _actualizandoPrioridadAutomaticamente = false;
                }
            }
        }

        private void AutocompletarCamposDemo()
        {
            int idx = (_contadorDemo - 1) % DescripcionesDemo.Length;

            _txtNombreCliente.Text = $"Cliente Demo {_contadorDemo}";
            _txtDireccionCliente.Text = $"Av. Logística #{100 + _contadorDemo}";
            _txtTelefonoCliente.Text = $"555-01{_contadorDemo:D2}";
            _txtCodigoPostal.Text = $"{44100 + (_contadorDemo % 90)}";
            _txtNumeroGuia.Text = _recepcionConcrete.GenerarSiguienteGuia();
            _numPesoKg.Value = PesosDemoKg[idx];
            _cmbPrioridad.SelectedItem = _contadorDemo % 2 == 0 ? TipoPrioridad.Express : TipoPrioridad.Estandar;
            _txtDescripcionPaquete.Text = DescripcionesDemo[idx];

            NodoDistribucion[] vertices = _ruteoService.Grafo.ObtenerNodos();
            if (vertices.Length > 0 && _cmbVerticeOrigen.Items.Count > 0)
            {
                if (_cmbVerticeOrigen.Items.Contains("ALM-CENTRAL"))
                    _cmbVerticeOrigen.SelectedItem = "ALM-CENTRAL";
                else
                    _cmbVerticeOrigen.SelectedIndex = 0;

                string? origenSel = _cmbVerticeOrigen.SelectedItem?.ToString();
                if (_cmbVerticeDestino.Items.Count == 1)
                {
                    _cmbVerticeDestino.SelectedIndex = 0;
                }
                else
                {
                    // Rotar entre vértices válidos distintos del origen
                    string[] candidatos = new string[_cmbVerticeDestino.Items.Count];
                    int totalCandidatos = 0;
                    for (int i = 0; i < _cmbVerticeDestino.Items.Count; i++)
                    {
                        string? item = _cmbVerticeDestino.Items[i]?.ToString();
                        if (item is not null && !string.Equals(item, origenSel, StringComparison.OrdinalIgnoreCase))
                            candidatos[totalCandidatos++] = item;
                    }

                    if (totalCandidatos > 0)
                    {
                        string elegido = candidatos[(_contadorDemo - 1) % totalCandidatos];
                        _cmbVerticeDestino.SelectedItem = elegido;
                    }
                }
            }

            _contadorDemo++;
        }

        private void RefrescarCombosVerticesRecepcion()
        {
            if (_cmbVerticeOrigen is null || _cmbVerticeDestino is null)
                return;

            string? prevOrigen = _cmbVerticeOrigen.SelectedItem as string;
            string? prevDestino = _cmbVerticeDestino.SelectedItem as string;

            NodoDistribucion[] vertices = _ruteoService.Grafo.ObtenerNodos();
            _cmbVerticeOrigen.Items.Clear();
            _cmbVerticeDestino.Items.Clear();

            for (int i = 0; i < vertices.Length; i++)
            {
                NodoDistribucion v = vertices[i];
                if (v.Tipo == TipoNodoLogistico.AlmacenCentral || v.Tipo == TipoNodoLogistico.CentroAcopio)
                {
                    _cmbVerticeOrigen.Items.Add(v.Id);
                }

                _cmbVerticeDestino.Items.Add(v.Id);
            }

            if (_cmbVerticeOrigen.Items.Count > 0)
            {
                if (prevOrigen is not null && _cmbVerticeOrigen.Items.Contains(prevOrigen))
                    _cmbVerticeOrigen.SelectedItem = prevOrigen;
                else if (_cmbVerticeOrigen.Items.Contains("ALM-CENTRAL"))
                    _cmbVerticeOrigen.SelectedItem = "ALM-CENTRAL";
                else
                    _cmbVerticeOrigen.SelectedIndex = 0;
            }

            if (_cmbVerticeDestino.Items.Count > 0)
            {
                if (prevDestino is not null && _cmbVerticeDestino.Items.Contains(prevDestino))
                    _cmbVerticeDestino.SelectedItem = prevDestino;
                else if (_cmbVerticeDestino.Items.Contains("DOM-001"))
                    _cmbVerticeDestino.SelectedItem = "DOM-001";
                else
                    _cmbVerticeDestino.SelectedIndex = _cmbVerticeDestino.Items.Count > 1 ? 1 : 0;
            }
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

            if (arreglo.EstaVacio)
            {
                _lblEstadoArreglo.Text = "Estado: VACÍO (0%)";
                _lblEstadoArreglo.ForeColor = EstilosUI.ColorTextoSecundario;
            }
            else
            {
                _lblEstadoArreglo.Text = $"Estado: EN USO ({arreglo.PorcentajeOcupacion:F0}%)";
                _lblEstadoArreglo.ForeColor = EstilosUI.ColorSecundario;
            }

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

        private static void RegistrarEvento(string _)
        {
            // Bitácora visual removida de la pestaña 1; método conservado de forma segura.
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
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 495F));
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
            pilaVertical.RowStyles.Add(new RowStyle(SizeType.Absolute, 420F));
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
                DropDownWidth = 380,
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
            _cmbEstadoManual.Items.Add(EstadoPedido.Cargado);
            _cmbEstadoManual.Items.Add(EstadoPedido.EnRuta);
            _cmbEstadoManual.Items.Add(EstadoPedido.Entregado);
            _cmbEstadoManual.Items.Add(EstadoPedido.Cancelado);
            _cmbEstadoManual.SelectedIndex = 3; // Entregado por defecto

            AgregarFilaFormulario(tblControl, 0, "Vehículo Destino:", _cmbVehiculoDespacho);
            AgregarFilaFormulario(tblControl, 1, "ID Pedido:", _txtIdPedidoEstado);
            AgregarFilaFormulario(tblControl, 2, "Nuevo Estado:", _cmbEstadoManual);

            TableLayoutPanel tblBotones = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 6,
                Padding = new Padding(0, 8, 0, 0)
            };
            for (int r = 0; r < 6; r++)
                tblBotones.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / 6F));

            Button btnImportar = new() { Text = "1. Importar Pedidos a Cola", Dock = DockStyle.Fill, Margin = new Padding(2, 3, 2, 3) };
            EstilosUI.EstilizarBoton(btnImportar, EstilosUI.ColorPrimario);
            btnImportar.Click += BtnImportarCola_Click;

            Button btnDespachar = new() { Text = "2. Cargar Siguiente en Vehículo", Dock = DockStyle.Fill, Margin = new Padding(2, 3, 2, 3) };
            EstilosUI.EstilizarBoton(btnDespachar, EstilosUI.ColorSecundario);
            btnDespachar.Click += BtnDespacharVehiculo_Click;

            Button btnCerrarCarga = new() { Text = "3. Cerrar Carga / Salir a Ruta", Dock = DockStyle.Fill, Margin = new Padding(2, 3, 2, 3) };
            EstilosUI.EstilizarBoton(btnCerrarCarga, EstilosUI.ColorPrimario);
            btnCerrarCarga.Click += BtnCerrarCargaSalirRuta_Click;

            Button btnCambiarEstado = new() { Text = "4. Cambiar Estado Manual", Dock = DockStyle.Fill, Margin = new Padding(2, 3, 2, 3) };
            EstilosUI.EstilizarBoton(btnCambiarEstado, EstilosUI.ColorAdvertencia);
            btnCambiarEstado.Click += BtnCambiarEstadoManual_Click;

            Button btnRevertir = new() { Text = "5. Revertir Última Operación (Pila Undo)", Dock = DockStyle.Fill, Margin = new Padding(2, 3, 2, 3) };
            EstilosUI.EstilizarBoton(btnRevertir, EstilosUI.ColorPeligro);
            btnRevertir.Click += BtnRevertirAuditoria_Click;

            Button btnReiniciarFlota = new() { Text = "6. Reiniciar / Descargar Flota", Dock = DockStyle.Fill, Margin = new Padding(2, 3, 2, 3) };
            EstilosUI.EstilizarBoton(btnReiniciarFlota, EstilosUI.ColorTextoSecundario);
            btnReiniciarFlota.Click += BtnReiniciarFlota_Click;

            tblBotones.Controls.Add(btnImportar, 0, 0);
            tblBotones.Controls.Add(btnDespachar, 0, 1);
            tblBotones.Controls.Add(btnCerrarCarga, 0, 2);
            tblBotones.Controls.Add(btnCambiarEstado, 0, 3);
            tblBotones.Controls.Add(btnRevertir, 0, 4);
            tblBotones.Controls.Add(btnReiniciarFlota, 0, 5);

            grpControl.Controls.Add(tblBotones);
            grpControl.Controls.Add(tblControl);

            pilaVertical.Controls.Add(grpControl, 0, 0);
            pilaVertical.Controls.Add(new Panel { Dock = DockStyle.Fill }, 0, 1);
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
            layoutDerecho.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            layoutDerecho.RowStyles.Add(new RowStyle(SizeType.Absolute, 162F));
            layoutDerecho.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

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
            _dgvFlota.Columns.Add("Disponible", "Estado Flota");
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

        private void BtnCerrarCargaSalirRuta_Click(object? sender, EventArgs e)
        {
            if (_cmbVehiculoDespacho.SelectedIndex < 0)
            {
                MessageBox.Show("Seleccione un vehículo de la flota.", "Vehículo requerido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string idVehiculo = _despachoService.Flota[_cmbVehiculoDespacho.SelectedIndex].IdVehiculo;
            try
            {
                int enviados = _despachoService.CerrarCargaYSalirARuta(idVehiculo);
                RegistrarEventoDespacho($"[SALIDA A RUTA] {idVehiculo} cerró carga y salió a ruta con {enviados} pedido(s).");
                ActualizarVistaRecepcion();
                ActualizarVistaDespacho();
            }
            catch (InvalidOperationException ex)
            {
                RegistrarEventoDespacho($"[AVISO RUTA] {ex.Message}");
                MessageBox.Show(ex.Message, "No se pudo cerrar carga", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnReiniciarFlota_Click(object? sender, EventArgs e)
        {
            _despachoService.ReiniciarFlota();
            RegistrarEventoDespacho("[FLOTA REINICIADA] Todos los vehículos descargados a 0.00 kg y disponibles en patio.");
            ActualizarVistaDespacho();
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
                    v.Disponible ? "En Patio" : "En Ruta");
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

        private static void RegistrarEventoDespacho(string _)
        {
            // Bitácora visual removida; método conservado de forma segura.
        }

        #endregion

        #region Pestaña 3: Catálogo e Índice

        private void ConstruirPestanaCatalogo(TabPage tab)
        {
            tab.Padding = new Padding(12);

            TableLayoutPanel layoutPrincipal = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 495F));
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Panel panelIzquierdo = ConstruirPanelControlCatalogo();
            Panel panelDerecho = ConstruirPanelVisualizacionCatalogo();

            layoutPrincipal.Controls.Add(panelIzquierdo, 0, 0);
            layoutPrincipal.Controls.Add(panelDerecho, 1, 0);
            tab.Controls.Add(layoutPrincipal);
        }

        private Panel ConstruirPanelControlCatalogo()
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
            pilaVertical.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            pilaVertical.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            pilaVertical.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));

            // 1. Registro e Indexación Individual + Importación
            GroupBox grpRegistro = new()
            {
                Text = "Registro e Importación (TablaHash)",
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                BackColor = EstilosUI.ColorPanel,
                Padding = new Padding(10, 14, 10, 8)
            };

            TableLayoutPanel layoutRegistro = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            layoutRegistro.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutRegistro.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            TableLayoutPanel tblForm = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 5
            };
            tblForm.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
            tblForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int r = 0; r < 5; r++)
            {
                tblForm.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            }

            _txtCatalogoGuia = new TextBox { Dock = DockStyle.Fill, Font = EstilosUI.FuenteNormal, Text = "GUIA-IDX-0001", Margin = new Padding(6, 3, 2, 3) };
            _txtCatalogoCliente = new TextBox { Dock = DockStyle.Fill, Font = EstilosUI.FuenteNormal, Text = "Cliente Índice 1", Margin = new Padding(6, 3, 2, 3) };
            _txtCatalogoDescripcion = new TextBox { Dock = DockStyle.Fill, Font = EstilosUI.FuenteNormal, Text = "Paquete Estándar", Margin = new Padding(6, 3, 2, 3) };
            _numCatalogoPeso = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteNormal,
                DecimalPlaces = 2,
                Minimum = 0.10M,
                Maximum = 5000M,
                Value = 3.50M,
                Margin = new Padding(6, 3, 2, 3)
            };
            _cmbCatalogoPrioridad = new ComboBox
            {
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteNormal,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(6, 3, 2, 3)
            };
            _cmbCatalogoPrioridad.Items.Add(TipoPrioridad.Estandar);
            _cmbCatalogoPrioridad.Items.Add(TipoPrioridad.Express);
            _cmbCatalogoPrioridad.SelectedIndex = 0;

            AgregarFilaFormulario(tblForm, 0, "Núm. Guía:", _txtCatalogoGuia);
            AgregarFilaFormulario(tblForm, 1, "Cliente:", _txtCatalogoCliente);
            AgregarFilaFormulario(tblForm, 2, "Descripción:", _txtCatalogoDescripcion);
            AgregarFilaFormulario(tblForm, 3, "Peso (kg):", _numCatalogoPeso);
            AgregarFilaFormulario(tblForm, 4, "Prioridad:", _cmbCatalogoPrioridad);

            TableLayoutPanel tblBotonesIdx = new()
            {
                Dock = DockStyle.Fill,
                Height = 42,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0, 6, 0, 0)
            };
            tblBotonesIdx.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblBotonesIdx.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            Button btnIndexarNuevo = new() { Text = "Indexar Guía Nueva", Dock = DockStyle.Fill, Margin = new Padding(0, 0, 4, 0) };
            EstilosUI.EstilizarBoton(btnIndexarNuevo, EstilosUI.ColorPrimario);
            btnIndexarNuevo.Click += BtnIndexarNuevo_Click;

            Button btnImportarAlmacen = new() { Text = "Importar Arreglo", Dock = DockStyle.Fill, Margin = new Padding(4, 0, 0, 0) };
            EstilosUI.EstilizarBoton(btnImportarAlmacen, EstilosUI.ColorSecundario);
            btnImportarAlmacen.Click += BtnImportarCatalogo_Click;

            tblBotonesIdx.Controls.Add(btnIndexarNuevo, 0, 0);
            tblBotonesIdx.Controls.Add(btnImportarAlmacen, 1, 0);
            layoutRegistro.Controls.Add(tblForm, 0, 0);
            layoutRegistro.Controls.Add(tblBotonesIdx, 0, 1);
            grpRegistro.Controls.Add(layoutRegistro);

            // 2. Generación de Lote y Limpieza
            GroupBox grpLote = new()
            {
                Text = "Lote de Prueba Masivo (Contraste O(1) vs O(n))",
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                BackColor = EstilosUI.ColorPanel,
                Padding = new Padding(8)
            };

            TableLayoutPanel tblLote = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2
            };
            tblLote.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tblLote.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            tblLote.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblLote.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblLote.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            _numTamanoLote = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteNormal,
                Minimum = 10,
                Maximum = 20000,
                Increment = 100,
                Value = 1000,
                Margin = new Padding(6, 4, 6, 4)
            };

            Button btnGenerarLote = new() { Text = "Generar Lote de Prueba", Dock = DockStyle.Fill, Margin = new Padding(2) };
            EstilosUI.EstilizarBoton(btnGenerarLote, EstilosUI.ColorPrimario);
            btnGenerarLote.Click += BtnGenerarLote_Click;

            Button btnLimpiarIndice = new() { Text = "Limpiar Índice Completo", Dock = DockStyle.Fill, Margin = new Padding(2) };
            EstilosUI.EstilizarBoton(btnLimpiarIndice, EstilosUI.ColorPeligro);
            btnLimpiarIndice.Click += BtnLimpiarIndice_Click;

            tblLote.Controls.Add(new Label { Text = "Cantidad:", AutoSize = true, Font = EstilosUI.FuenteNormal, Anchor = AnchorStyles.Left }, 0, 0);
            tblLote.Controls.Add(_numTamanoLote, 1, 0);
            tblLote.Controls.Add(btnGenerarLote, 2, 0);
            tblLote.Controls.Add(btnLimpiarIndice, 0, 1);
            tblLote.SetColumnSpan(btnLimpiarIndice, 3);
            grpLote.Controls.Add(tblLote);

            // 3. Búsqueda por Número de Guía y Comparativa
            GroupBox grpBuscar = new()
            {
                Text = "Búsqueda de Guía (Hash vs. Secuencial)",
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                BackColor = EstilosUI.ColorPanel,
                Padding = new Padding(8)
            };

            TableLayoutPanel tblBuscar = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 6
            };
            tblBuscar.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tblBuscar.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tblBuscar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblBuscar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblBuscar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblBuscar.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            _txtBuscarGuia = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteNormal,
                PlaceholderText = "Ej. GUIA-LOT-00950 o GUIA-0001",
                Margin = new Padding(2, 3, 2, 3)
            };

            TableLayoutPanel tblAccionesBuscar = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            tblAccionesBuscar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tblAccionesBuscar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));

            Button btnBuscarGuia = new() { Text = "Buscar y Comparar", Dock = DockStyle.Fill, Margin = new Padding(0, 0, 4, 0) };
            EstilosUI.EstilizarBoton(btnBuscarGuia, EstilosUI.ColorSecundario);
            btnBuscarGuia.Click += BtnBuscarGuia_Click;

            Button btnEliminarGuia = new() { Text = "Eliminar Guía", Dock = DockStyle.Fill, Margin = new Padding(4, 0, 0, 0) };
            EstilosUI.EstilizarBoton(btnEliminarGuia, EstilosUI.ColorAdvertencia);
            btnEliminarGuia.Click += BtnEliminarGuia_Click;

            tblAccionesBuscar.Controls.Add(btnBuscarGuia, 0, 0);
            tblAccionesBuscar.Controls.Add(btnEliminarGuia, 1, 0);

            _lblResultadoBusqueda = new Label { AutoSize = true, MaximumSize = new Size(430, 0), Font = EstilosUI.FuenteSubtitulo, ForeColor = EstilosUI.ColorTextoSecundario, Text = "Resultado: Sin búsqueda ejecutada.", Margin = new Padding(2, 4, 2, 2) };
            _lblComparativaHash = new Label { AutoSize = true, MaximumSize = new Size(430, 0), Font = EstilosUI.FuenteNormal, ForeColor = EstilosUI.ColorPrimario, Text = "TablaHash O(1): —", Margin = new Padding(2, 2, 2, 2) };
            _lblComparativaSecuencial = new Label { AutoSize = true, MaximumSize = new Size(430, 0), Font = EstilosUI.FuenteNormal, ForeColor = EstilosUI.ColorAdvertencia, Text = "Secuencial O(n): —", Margin = new Padding(2, 2, 2, 2) };
            _lblAceleracion = new Label { AutoSize = true, MaximumSize = new Size(430, 0), Font = EstilosUI.FuenteSubtitulo, ForeColor = EstilosUI.ColorSecundario, Text = "Aceleración: —", Margin = new Padding(2, 2, 2, 2) };

            tblBuscar.Controls.Add(_txtBuscarGuia, 0, 0);
            tblBuscar.Controls.Add(tblAccionesBuscar, 0, 1);
            tblBuscar.Controls.Add(_lblResultadoBusqueda, 0, 2);
            tblBuscar.Controls.Add(_lblComparativaHash, 0, 3);
            tblBuscar.Controls.Add(_lblComparativaSecuencial, 0, 4);
            tblBuscar.Controls.Add(_lblAceleracion, 0, 5);
            grpBuscar.Controls.Add(tblBuscar);

            pilaVertical.Controls.Add(grpRegistro, 0, 0);
            pilaVertical.Controls.Add(grpLote, 0, 1);
            pilaVertical.Controls.Add(grpBuscar, 0, 2);
            contenedor.Controls.Add(pilaVertical);

            return contenedor;
        }

        private Panel ConstruirPanelVisualizacionCatalogo()
        {
            Panel contenedor = new() { Dock = DockStyle.Fill };

            GroupBox grpCatalogo = new()
            {
                Text = "TDA 5: TablaHashPaquetes (FNV-1a + Encadenamiento + Rehash Automático)",
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                BackColor = EstilosUI.ColorPanel,
                Padding = new Padding(10)
            };

            TableLayoutPanel layoutTabla = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            layoutTabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutTabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            _lblMetricasTablaHash = new Label
            {
                AutoSize = true,
                Font = EstilosUI.FuenteNormal,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                Margin = new Padding(0, 2, 0, 8)
            };

            _dgvCatalogo = new DataGridView { Dock = DockStyle.Fill };
            EstilosUI.ConfigurarGrid(_dgvCatalogo);
            _dgvCatalogo.Columns.Add("Guia", "Núm. Guía");
            _dgvCatalogo.Columns.Add("IdPedido", "ID Pedido");
            _dgvCatalogo.Columns.Add("Cliente", "Cliente");
            _dgvCatalogo.Columns.Add("Descripcion", "Descripción");
            _dgvCatalogo.Columns.Add("Peso", "Peso (kg)");
            _dgvCatalogo.Columns.Add("Prioridad", "Prioridad");
            _dgvCatalogo.Columns.Add("Estado", "Estado");
            _dgvCatalogo.Columns["Peso"]!.FillWeight = 55;
            _dgvCatalogo.Columns["Prioridad"]!.FillWeight = 65;
            _dgvCatalogo.Columns["Estado"]!.FillWeight = 65;
            _dgvCatalogo.CellClick += (_, e) =>
            {
                if (e.RowIndex >= 0)
                    _txtBuscarGuia.Text = _dgvCatalogo.Rows[e.RowIndex].Cells["Guia"].Value?.ToString() ?? string.Empty;
            };

            layoutTabla.Controls.Add(_lblMetricasTablaHash, 0, 0);
            layoutTabla.Controls.Add(_dgvCatalogo, 0, 1);
            grpCatalogo.Controls.Add(layoutTabla);
            contenedor.Controls.Add(grpCatalogo);

            return contenedor;
        }

        private void BtnIndexarNuevo_Click(object? sender, EventArgs e)
        {
            try
            {
                int seq = _contadorCatalogo++;
                Cliente cliente = new(
                    $"CLI-IDX-{seq:D4}",
                    _txtCatalogoCliente.Text,
                    "Dirección Catálogo",
                    "555-9000",
                    "44100");

                TipoPrioridad prioridad = _cmbCatalogoPrioridad.SelectedItem is TipoPrioridad p
                    ? p
                    : TipoPrioridad.Estandar;

                Paquete paquete = new(
                    _txtCatalogoGuia.Text,
                    _txtCatalogoDescripcion.Text,
                    (double)_numCatalogoPeso.Value,
                    "44100",
                    prioridad);

                Pedido pedido = new(
                    $"PED-IDX-{seq:D4}",
                    cliente,
                    paquete,
                    "ALM-CENTRAL",
                    $"DOM-IDX-{seq:D4}");

                _indexacionService.RegistrarYIndexar(pedido);
                RegistrarEventoCatalogo($"[INDEXADO] {paquete.NumeroGuia} ({pedido.IdPedido}) insertado en TablaHash.");

                _txtCatalogoGuia.Text = $"GUIA-IDX-{_contadorCatalogo:D4}";
                _txtCatalogoCliente.Text = $"Cliente Índice {_contadorCatalogo}";
                _txtBuscarGuia.Text = paquete.NumeroGuia;

                ActualizarVistaCatalogo();
            }
            catch (Exception ex) when (ex is ArgumentException or ArgumentOutOfRangeException or InvalidOperationException)
            {
                RegistrarEventoCatalogo($"[ERROR INDEXACIÓN] {ex.Message}");
                MessageBox.Show(ex.Message, "No se pudo indexar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnImportarCatalogo_Click(object? sender, EventArgs e)
        {
            int importados = _indexacionService.ImportarDesdeAlmacen(_recepcionService.AlmacenDinamico);
            RegistrarEventoCatalogo(importados == 0
                ? "[IMPORTACIÓN] No hay guías nuevas en el Almacén Dinámico para indexar."
                : $"[IMPORTACIÓN] Se indexaron {importados} pedido(s) desde el Almacén Dinámico.");
            ActualizarVistaCatalogo();
        }

        private void BtnGenerarLote_Click(object? sender, EventArgs e)
        {
            int cantidad = (int)_numTamanoLote.Value;
            int generados = _indexacionService.GenerarLotePrueba(cantidad);
            RegistrarEventoCatalogo(
                $"[LOTE] Se generaron e indexaron {generados} guías. " +
                $"Cubetas: {_indexacionService.TablaHash.CapacidadCubetas}, " +
                $"Factor de carga: {_indexacionService.TablaHash.FactorDeCarga:F2}.");

            if (_indexacionService.CatalogoSecuencial.Cantidad > 0)
            {
                // Sugerir la última guía generada para demostrar el peor caso de búsqueda secuencial
                Pedido ultimo = _indexacionService.CatalogoSecuencial[_indexacionService.CatalogoSecuencial.Cantidad - 1];
                _txtBuscarGuia.Text = ultimo.Paquete.NumeroGuia;
            }

            ActualizarVistaCatalogo();
        }

        private void BtnBuscarGuia_Click(object? sender, EventArgs e)
        {
            try
            {
                ResultadoBusquedaComparativa res = _indexacionService.CompararBusquedas(_txtBuscarGuia.Text);

                if (res.Encontrado && res.PedidoEncontrado is not null)
                {
                    _lblResultadoBusqueda.Text =
                        $"ENCONTRADO: {res.PedidoEncontrado.Paquete.NumeroGuia} | " +
                        $"{res.PedidoEncontrado.Cliente.Nombre} ({res.PedidoEncontrado.Paquete.PesoKg:F2} kg, {res.PedidoEncontrado.Paquete.Estado})";
                    _lblResultadoBusqueda.ForeColor = EstilosUI.ColorSecundario;
                }
                else
                {
                    _lblResultadoBusqueda.Text = $"NO ENCONTRADO: La guía '{res.NumeroGuiaBuscada}' no existe en el índice.";
                    _lblResultadoBusqueda.ForeColor = EstilosUI.ColorPeligro;
                }

                _lblComparativaHash.Text =
                    $"TablaHash O(1): {res.TiempoHashMicrosegundos:F2} µs ({res.TiempoHashMilisegundos:F4} ms) | {res.ComparacionesHash} comparación(es)";
                _lblComparativaSecuencial.Text =
                    $"Secuencial O(n): {res.TiempoSecuencialMicrosegundos:F2} µs ({res.TiempoSecuencialMilisegundos:F4} ms) | {res.ComparacionesSecuencial} comparación(es)";
                _lblAceleracion.Text =
                    $"Aceleración Hash: {res.FactorAceleracion:F1}x más rápida";

                RegistrarEventoCatalogo(
                    $"[BÚSQUEDA {res.NumeroGuiaBuscada}] {(res.Encontrado ? "OK" : "NO ENCONTRADO")} | " +
                    $"Hash={res.TiempoHashMicrosegundos:F2}µs ({res.ComparacionesHash} comp) vs " +
                    $"Secuencial={res.TiempoSecuencialMicrosegundos:F2}µs ({res.ComparacionesSecuencial} comp).");
            }
            catch (ArgumentException ex)
            {
                RegistrarEventoCatalogo($"[VALIDACIÓN] {ex.Message}");
                MessageBox.Show(ex.Message, "Guía inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEliminarGuia_Click(object? sender, EventArgs e)
        {
            try
            {
                bool eliminado = _indexacionService.EliminarGuia(_txtBuscarGuia.Text);
                if (eliminado)
                {
                    RegistrarEventoCatalogo($"[ELIMINADO] Guía '{_txtBuscarGuia.Text.Trim().ToUpperInvariant()}' eliminada del índice.");
                    ActualizarVistaCatalogo();
                }
                else
                {
                    RegistrarEventoCatalogo($"[NO ENCONTRADO] No se encontró la guía '{_txtBuscarGuia.Text}' para eliminar.");
                    MessageBox.Show("La guía especificada no existe en el catálogo.", "Guía no encontrada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (ArgumentException ex)
            {
                RegistrarEventoCatalogo($"[VALIDACIÓN] {ex.Message}");
            }
        }

        private void BtnLimpiarIndice_Click(object? sender, EventArgs e)
        {
            _indexacionService.LimpiarIndice();
            _lblResultadoBusqueda.Text = "Resultado: Índice limpiado.";
            _lblResultadoBusqueda.ForeColor = EstilosUI.ColorTextoSecundario;
            _lblComparativaHash.Text = "TablaHash O(1): —";
            _lblComparativaSecuencial.Text = "Secuencial O(n): —";
            _lblAceleracion.Text = "Aceleración: —";
            RegistrarEventoCatalogo("[LIMPIEZA] TablaHashPaquetes y Catálogo Secuencial vaciados.");
            ActualizarVistaCatalogo();
        }

        private void ActualizarVistaCatalogo()
        {
            var hash = _indexacionService.TablaHash;
            int total = hash.Cantidad;

            _lblMetricasTablaHash.Text =
                $"Elementos Indexados: {total} | Cubetas: {hash.CapacidadCubetas} | " +
                $"Factor de Carga: {hash.FactorDeCarga:F2} (Umbral: {hash.UmbralFactorCarga:F2}) | " +
                $"Colisiones: {hash.ColisionesTotales} | Rehash: {hash.TotalRedimensionamientos}" +
                (total > 500 ? "  (Mostrando últimos 500 registros en tabla)" : string.Empty);

            _dgvCatalogo.SuspendLayout();
            _dgvCatalogo.Rows.Clear();

            var sec = _indexacionService.CatalogoSecuencial;
            int inicio = Math.Max(0, sec.Cantidad - 500);
            for (int i = sec.Cantidad - 1; i >= inicio; i--)
            {
                Pedido p = sec[i];
                _dgvCatalogo.Rows.Add(
                    p.Paquete.NumeroGuia,
                    p.IdPedido,
                    p.Cliente.Nombre,
                    p.Paquete.Descripcion,
                    p.Paquete.PesoKg.ToString("F2"),
                    p.Paquete.Prioridad.ToString(),
                    p.Paquete.Estado.ToString());
            }

            _dgvCatalogo.ResumeLayout();
        }

        private static void RegistrarEventoCatalogo(string _)
        {
            // Bitácora visual removida; método conservado de forma segura.
        }

        #endregion

        #region Pestaña 4: Red Logística y Ruteo

        private sealed class LienzoGrafoPanel : Panel
        {
            public LienzoGrafoPanel()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
            }
        }

        private void ConstruirPestanaRedLogistica(TabPage tab)
        {
            tab.Padding = new Padding(12);

            TableLayoutPanel layoutPrincipal = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 495F));
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Panel panelIzquierdo = ConstruirPanelControlRuteo();
            Panel panelDerecho = ConstruirPanelVisualizacionRuteo();

            layoutPrincipal.Controls.Add(panelIzquierdo, 0, 0);
            layoutPrincipal.Controls.Add(panelDerecho, 1, 0);
            tab.Controls.Add(layoutPrincipal);
        }

        private Panel ConstruirPanelControlRuteo()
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
            pilaVertical.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            pilaVertical.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));

            // 1. Grupo Edición de Red Vial
            GroupBox grpRed = new()
            {
                Text = "Red Logística (Vértices, Aristas y Pedidos)",
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                BackColor = EstilosUI.ColorPanel,
                Padding = new Padding(8)
            };

            TabControl tabEdicion = new() { Dock = DockStyle.Fill, Font = EstilosUI.FuenteNormal };
            TabPage tabArista = new("Arista Vial") { BackColor = EstilosUI.ColorPanel, Padding = new Padding(6) };
            TabPage tabNodo = new("Vértice") { BackColor = EstilosUI.ColorPanel, Padding = new Padding(6) };
            TabPage tabPedido = new("Desde Pedido") { BackColor = EstilosUI.ColorPanel, Padding = new Padding(6) };

            // Sub-pestaña Arista Vial
            TableLayoutPanel layoutArista = new() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            layoutArista.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutArista.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            TableLayoutPanel tblArista = new() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 5 };
            tblArista.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tblArista.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int r = 0; r < 5; r++)
                tblArista.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));

            _cmbAristaOrigen = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = EstilosUI.FuenteNormal, Margin = new Padding(6, 2, 2, 2) };
            _cmbAristaDestino = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = EstilosUI.FuenteNormal, Margin = new Padding(6, 2, 2, 2) };
            _numAristaDistancia = new NumericUpDown { Dock = DockStyle.Fill, DecimalPlaces = 1, Minimum = 0.5M, Maximum = 5000M, Value = 15.0M, Font = EstilosUI.FuenteNormal, Margin = new Padding(6, 2, 2, 2) };
            _numAristaTiempo = new NumericUpDown { Dock = DockStyle.Fill, DecimalPlaces = 1, Minimum = 1.0M, Maximum = 5000M, Value = 20.0M, Font = EstilosUI.FuenteNormal, Margin = new Padding(6, 2, 2, 2) };
            _numAristaCosto = new NumericUpDown { Dock = DockStyle.Fill, DecimalPlaces = 2, Minimum = 0.00M, Maximum = 50000M, Value = 95.00M, Font = EstilosUI.FuenteNormal, Margin = new Padding(6, 2, 2, 2) };

            AgregarFilaFormulario(tblArista, 0, "Origen:", _cmbAristaOrigen);
            AgregarFilaFormulario(tblArista, 1, "Destino:", _cmbAristaDestino);
            AgregarFilaFormulario(tblArista, 2, "Distancia (km):", _numAristaDistancia);
            AgregarFilaFormulario(tblArista, 3, "Tiempo (min):", _numAristaTiempo);
            AgregarFilaFormulario(tblArista, 4, "Costo ($):", _numAristaCosto);

            Button btnGuardarArista = new() { Text = "Agregar / Actualizar Arista Vial", Dock = DockStyle.Fill, Margin = new Padding(0, 6, 0, 0) };
            EstilosUI.EstilizarBoton(btnGuardarArista, EstilosUI.ColorPrimario);
            btnGuardarArista.Click += BtnGuardarArista_Click;

            layoutArista.Controls.Add(tblArista, 0, 0);
            layoutArista.Controls.Add(btnGuardarArista, 0, 1);
            tabArista.Controls.Add(layoutArista);

            // Sub-pestaña Nodo
            TableLayoutPanel layoutNodo = new() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            layoutNodo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutNodo.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            TableLayoutPanel tblNodo = new() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 4 };
            tblNodo.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tblNodo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int r = 0; r < 4; r++)
                tblNodo.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));

            _txtNodoId = new TextBox { Dock = DockStyle.Fill, Font = EstilosUI.FuenteNormal, Text = "DOM-004", Margin = new Padding(6, 2, 2, 2) };
            _txtNodoNombre = new TextBox { Dock = DockStyle.Fill, Font = EstilosUI.FuenteNormal, Text = "Centro Distribución Oeste", Margin = new Padding(6, 2, 2, 2) };
            _cmbNodoTipo = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = EstilosUI.FuenteNormal, Margin = new Padding(6, 2, 2, 2) };
            _cmbNodoTipo.Items.Add(TipoNodoLogistico.AlmacenCentral);
            _cmbNodoTipo.Items.Add(TipoNodoLogistico.CentroAcopio);
            _cmbNodoTipo.Items.Add(TipoNodoLogistico.DomicilioEntrega);
            _cmbNodoTipo.SelectedIndex = 2;
            _txtNodoDireccion = new TextBox { Dock = DockStyle.Fill, Font = EstilosUI.FuenteNormal, Text = "Av. Poniente 450", Margin = new Padding(6, 2, 2, 2) };

            AgregarFilaFormulario(tblNodo, 0, "ID Vértice:", _txtNodoId);
            AgregarFilaFormulario(tblNodo, 1, "Nombre:", _txtNodoNombre);
            AgregarFilaFormulario(tblNodo, 2, "Tipo:", _cmbNodoTipo);
            AgregarFilaFormulario(tblNodo, 3, "Dirección:", _txtNodoDireccion);

            TableLayoutPanel tblBotonesNodo = new() { Dock = DockStyle.Fill, Height = 38, ColumnCount = 2, RowCount = 1, Margin = new Padding(0, 6, 0, 0) };
            tblBotonesNodo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tblBotonesNodo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));

            Button btnAgregarNodo = new() { Text = "Agregar Vértice", Dock = DockStyle.Fill, Margin = new Padding(0, 0, 4, 0) };
            EstilosUI.EstilizarBoton(btnAgregarNodo, EstilosUI.ColorSecundario);
            btnAgregarNodo.Click += BtnAgregarNodo_Click;

            Button btnEliminarNodo = new() { Text = "Eliminar Vértice", Dock = DockStyle.Fill, Margin = new Padding(4, 0, 0, 0) };
            EstilosUI.EstilizarBoton(btnEliminarNodo, EstilosUI.ColorPeligro);
            btnEliminarNodo.Click += BtnEliminarNodo_Click;

            tblBotonesNodo.Controls.Add(btnAgregarNodo, 0, 0);
            tblBotonesNodo.Controls.Add(btnEliminarNodo, 1, 0);
            layoutNodo.Controls.Add(tblNodo, 0, 0);
            layoutNodo.Controls.Add(tblBotonesNodo, 0, 1);
            tabNodo.Controls.Add(layoutNodo);

            // Sub-pestaña Cargar desde Pedido
            TableLayoutPanel tblPedidoRuta = new() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(4) };
            tblPedidoRuta.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblPedidoRuta.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tblPedidoRuta.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Label lblInfoPedido = new()
            {
                Text = "Seleccione un pedido almacenado (Bloque 1) para cargar su Vértice Origen y Vértice Destino en Dijkstra:",
                AutoSize = true,
                MaximumSize = new Size(410, 0),
                Font = EstilosUI.FuenteNormal,
                Margin = new Padding(0, 0, 0, 8)
            };
            _cmbPedidoRuteo = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = EstilosUI.FuenteNormal };
            Button btnAplicarPedido = new() { Text = "Cargar Origen/Destino del Pedido", Dock = DockStyle.Top, Margin = new Padding(0, 8, 0, 0) };
            EstilosUI.EstilizarBoton(btnAplicarPedido, EstilosUI.ColorSecundario);
            btnAplicarPedido.Click += BtnAplicarPedidoRuteo_Click;

            tblPedidoRuta.Controls.Add(lblInfoPedido, 0, 0);
            tblPedidoRuta.Controls.Add(_cmbPedidoRuteo, 0, 1);
            tblPedidoRuta.Controls.Add(btnAplicarPedido, 0, 2);
            tabPedido.Controls.Add(tblPedidoRuta);

            tabEdicion.TabPages.Add(tabArista);
            tabEdicion.TabPages.Add(tabNodo);
            tabEdicion.TabPages.Add(tabPedido);
            grpRed.Controls.Add(tabEdicion);

            // 2. Grupo Cálculo de Ruta Óptima (Dijkstra)
            GroupBox grpDijkstra = new()
            {
                Text = "Cálculo de Ruta Óptima (Dijkstra)",
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                BackColor = EstilosUI.ColorPanel,
                Padding = new Padding(10)
            };

            TableLayoutPanel layoutDijkstra = new() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            layoutDijkstra.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutDijkstra.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            TableLayoutPanel tblRuta = new() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3 };
            tblRuta.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tblRuta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblRuta.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tblRuta.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tblRuta.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));

            _cmbRutaOrigen = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = EstilosUI.FuenteNormal, Margin = new Padding(6, 2, 2, 2) };
            _cmbRutaDestino = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = EstilosUI.FuenteNormal, Margin = new Padding(6, 2, 2, 2) };
            _cmbCriterioRuta = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = EstilosUI.FuenteNormal, Margin = new Padding(6, 2, 2, 2) };
            _cmbCriterioRuta.Items.Add("Distancia (km)");
            _cmbCriterioRuta.Items.Add("Tiempo (min)");
            _cmbCriterioRuta.Items.Add("Costo ($)");
            _cmbCriterioRuta.SelectedIndex = 0;
            _cmbCriterioRuta.SelectedIndexChanged += (_, _) => _panelMapaGrafo?.Invalidate();

            AgregarFilaFormulario(tblRuta, 0, "Vértice Origen:", _cmbRutaOrigen);
            AgregarFilaFormulario(tblRuta, 1, "Vértice Destino:", _cmbRutaDestino);
            AgregarFilaFormulario(tblRuta, 2, "Criterio:", _cmbCriterioRuta);

            TableLayoutPanel tblBotonesRuta = new()
            {
                Dock = DockStyle.Fill,
                Height = 82,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(0, 6, 0, 0)
            };
            tblBotonesRuta.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblBotonesRuta.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            Button btnCalcularRuta = new() { Text = "Calcular Ruta Óptima (Dijkstra)", Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 3) };
            EstilosUI.EstilizarBoton(btnCalcularRuta, EstilosUI.ColorPrimario);
            btnCalcularRuta.Click += BtnCalcularRuta_Click;

            Button btnRestablecerRed = new() { Text = "Restablecer Red Inicial", Dock = DockStyle.Fill, Margin = new Padding(0, 3, 0, 0) };
            EstilosUI.EstilizarBoton(btnRestablecerRed, EstilosUI.ColorTextoSecundario);
            btnRestablecerRed.Click += BtnRestablecerRed_Click;

            tblBotonesRuta.Controls.Add(btnCalcularRuta, 0, 0);
            tblBotonesRuta.Controls.Add(btnRestablecerRed, 0, 1);

            layoutDijkstra.Controls.Add(tblRuta, 0, 0);
            layoutDijkstra.Controls.Add(tblBotonesRuta, 0, 1);
            grpDijkstra.Controls.Add(layoutDijkstra);

            pilaVertical.Controls.Add(grpRed, 0, 0);
            pilaVertical.Controls.Add(grpDijkstra, 0, 1);
            contenedor.Controls.Add(pilaVertical);

            return contenedor;
        }

        private Panel ConstruirPanelVisualizacionRuteo()
        {
            Panel contenedor = new() { Dock = DockStyle.Fill };

            TableLayoutPanel layoutDerecho = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3
            };
            layoutDerecho.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutDerecho.RowStyles.Add(new RowStyle(SizeType.Percent, 54F));
            layoutDerecho.RowStyles.Add(new RowStyle(SizeType.Percent, 46F));

            // 1. Tarjeta Resumen de Ruta
            GroupBox grpResumen = new()
            {
                Text = "Resultado de Ruta Óptima (Reconstrucción Recursiva)",
                Dock = DockStyle.Fill,
                AutoSize = true,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                BackColor = EstilosUI.ColorPanel,
                Padding = new Padding(10, 6, 10, 8)
            };

            TableLayoutPanel tblResumen = new() { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 1, RowCount = 2 };
            _lblResumenRuta = new Label
            {
                AutoSize = true,
                MaximumSize = new Size(760, 0),
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorPrimario,
                Text = "Seleccione origen, destino y criterio, y presione 'Calcular Ruta Óptima (Dijkstra)'.",
                Margin = new Padding(0, 2, 0, 4)
            };
            _lblTotalesRuta = new Label
            {
                AutoSize = true,
                MaximumSize = new Size(760, 0),
                Font = EstilosUI.FuenteNormal,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                Text = "Distancia Total: — | Tiempo Total: — | Costo Total: —",
                Margin = new Padding(0, 0, 0, 2)
            };
            tblResumen.Controls.Add(_lblResumenRuta, 0, 0);
            tblResumen.Controls.Add(_lblTotalesRuta, 0, 1);
            grpResumen.Controls.Add(tblResumen);

            // 2. Mapa Visual del Grafo
            GroupBox grpMapa = new()
            {
                Text = "TDA 6: GrafoLogistico (Representación Gráfica Dirigida y Ponderada)",
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                BackColor = EstilosUI.ColorPanel,
                Padding = new Padding(8)
            };

            _panelMapaGrafo = new LienzoGrafoPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.FixedSingle
            };
            _panelMapaGrafo.Paint += PanelMapaGrafo_Paint;
            grpMapa.Controls.Add(_panelMapaGrafo);

            // 3. Tablas de Hoja de Ruta, Aristas y Nodos
            TabControl tabTablas = new() { Dock = DockStyle.Fill, Font = EstilosUI.FuenteNormal };
            TabPage tabHoja = new("Hoja de Ruta (Tramos)") { BackColor = EstilosUI.ColorPanel, Padding = new Padding(4) };
            TabPage tabAristas = new("Aristas Viales") { BackColor = EstilosUI.ColorPanel, Padding = new Padding(4) };
            TabPage tabNodos = new("Vértices de la Red") { BackColor = EstilosUI.ColorPanel, Padding = new Padding(4) };

            _dgvHojaRuta = new DataGridView { Dock = DockStyle.Fill };
            EstilosUI.ConfigurarGrid(_dgvHojaRuta);
            _dgvHojaRuta.Columns.Add("Paso", "Paso");
            _dgvHojaRuta.Columns.Add("Origen", "Origen");
            _dgvHojaRuta.Columns.Add("Destino", "Destino");
            _dgvHojaRuta.Columns.Add("Distancia", "Distancia (km)");
            _dgvHojaRuta.Columns.Add("Tiempo", "Tiempo (min)");
            _dgvHojaRuta.Columns.Add("Costo", "Costo ($)");
            _dgvHojaRuta.Columns.Add("Acumulado", "Acumulado Criterio");
            _dgvHojaRuta.Columns["Paso"]!.FillWeight = 40;

            _dgvAristasRed = new DataGridView { Dock = DockStyle.Fill };
            EstilosUI.ConfigurarGrid(_dgvAristasRed);
            _dgvAristasRed.Columns.Add("Origen", "Origen");
            _dgvAristasRed.Columns.Add("Destino", "Destino");
            _dgvAristasRed.Columns.Add("Distancia", "Distancia (km)");
            _dgvAristasRed.Columns.Add("Tiempo", "Tiempo (min)");
            _dgvAristasRed.Columns.Add("Costo", "Costo ($)");

            _dgvNodosRed = new DataGridView { Dock = DockStyle.Fill };
            EstilosUI.ConfigurarGrid(_dgvNodosRed);
            _dgvNodosRed.Columns.Add("Id", "ID Vértice");
            _dgvNodosRed.Columns.Add("Nombre", "Nombre");
            _dgvNodosRed.Columns.Add("Tipo", "Tipo");
            _dgvNodosRed.Columns.Add("Direccion", "Dirección");
            _dgvNodosRed.Columns.Add("Salientes", "Vecinos Salientes");
            _dgvNodosRed.Columns["Salientes"]!.FillWeight = 60;

            tabHoja.Controls.Add(_dgvHojaRuta);
            tabAristas.Controls.Add(_dgvAristasRed);
            tabNodos.Controls.Add(_dgvNodosRed);

            tabTablas.TabPages.Add(tabHoja);
            tabTablas.TabPages.Add(tabAristas);
            tabTablas.TabPages.Add(tabNodos);

            layoutDerecho.Controls.Add(grpResumen, 0, 0);
            layoutDerecho.Controls.Add(grpMapa, 0, 1);
            layoutDerecho.Controls.Add(tabTablas, 0, 2);
            contenedor.Controls.Add(layoutDerecho);

            return contenedor;
        }

        private void BtnAgregarNodo_Click(object? sender, EventArgs e)
        {
            try
            {
                TipoNodoLogistico tipo = _cmbNodoTipo.SelectedItem is TipoNodoLogistico t
                    ? t
                    : TipoNodoLogistico.DomicilioEntrega;

                NodoDistribucion nodo = new(_txtNodoId.Text, _txtNodoNombre.Text, tipo, _txtNodoDireccion.Text);
                _ruteoService.Grafo.AgregarNodo(nodo);

                RegistrarEventoRuteo($"[NODO AGREGADO] {nodo.Id} - {nodo.Nombre} ({nodo.Tipo}).");
                _ultimaRutaCalculada = null;
                ActualizarVistaRedLogistica();
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                RegistrarEventoRuteo($"[ERROR NODO] {ex.Message}");
                MessageBox.Show(ex.Message, "Error al agregar nodo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEliminarNodo_Click(object? sender, EventArgs e)
        {
            string idNodo = _txtNodoId.Text;
            if (_ruteoService.Grafo.EliminarNodo(idNodo))
            {
                RegistrarEventoRuteo($"[NODO ELIMINADO] '{idNodo.Trim().ToUpperInvariant()}' y sus aristas asociadas fueron removidos.");
                _ultimaRutaCalculada = null;
                ActualizarVistaRedLogistica();
            }
            else
            {
                RegistrarEventoRuteo($"[NODO NO ENCONTRADO] No existe el nodo '{idNodo}' para eliminar.");
                MessageBox.Show("El nodo indicado no existe en la red logística.", "Nodo no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnGuardarArista_Click(object? sender, EventArgs e)
        {
            if (_cmbAristaOrigen.SelectedItem is not string origen || _cmbAristaDestino.SelectedItem is not string destino)
            {
                MessageBox.Show("Seleccione nodos válidos de origen y destino.", "Selección requerida", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                AristaVial arista = new(
                    origen,
                    destino,
                    (double)_numAristaDistancia.Value,
                    (double)_numAristaTiempo.Value,
                    _numAristaCosto.Value);

                bool esNueva = _ruteoService.Grafo.AgregarOActualizarArista(arista);
                RegistrarEventoRuteo(esNueva
                    ? $"[ARISTA AGREGADA] {arista}"
                    : $"[ARISTA ACTUALIZADA] {arista}");

                _ultimaRutaCalculada = null;
                ActualizarVistaRedLogistica();
            }
            catch (Exception ex) when (ex is ArgumentException or ArgumentOutOfRangeException or KeyNotFoundException)
            {
                RegistrarEventoRuteo($"[ERROR ARISTA] {ex.Message}");
                MessageBox.Show(ex.Message, "Error en arista vial", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnAplicarPedidoRuteo_Click(object? sender, EventArgs e)
        {
            int idx = _cmbPedidoRuteo.SelectedIndex;
            if (idx < 0 || idx >= _recepcionService.AlmacenDinamico.Cantidad)
            {
                MessageBox.Show("No hay pedidos seleccionados en el Almacén Dinámico.", "Sin pedidos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Pedido pedido = _recepcionService.AlmacenDinamico[idx];
            if (!_ruteoService.Grafo.ExisteNodo(pedido.NodoOrigenId) || !_ruteoService.Grafo.ExisteNodo(pedido.NodoDestinoId))
            {
                string msg = $"El pedido {pedido.IdPedido} usa {pedido.NodoOrigenId} -> {pedido.NodoDestinoId}, pero uno de esos nodos no existe aún en el grafo.";
                RegistrarEventoRuteo($"[AVISO PEDIDO] {msg}");
                MessageBox.Show(msg, "Nodos no encontrados en grafo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _cmbRutaOrigen.SelectedItem = pedido.NodoOrigenId.ToUpperInvariant();
            _cmbRutaDestino.SelectedItem = pedido.NodoDestinoId.ToUpperInvariant();
            RegistrarEventoRuteo($"[PEDIDO CARGADO] Ruta configurada para {pedido.IdPedido}: {pedido.NodoOrigenId} -> {pedido.NodoDestinoId}.");
        }

        private void BtnCalcularRuta_Click(object? sender, EventArgs e)
        {
            if (_cmbRutaOrigen.SelectedItem is not string origen || _cmbRutaDestino.SelectedItem is not string destino)
            {
                MessageBox.Show("Debe haber nodos disponibles para calcular la ruta.", "Red vacía", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CriterioOptimizacionRuta criterio = ObtenerCriterioSeleccionado();

            try
            {
                ResultadoRutaOptima res = _ruteoService.CalcularRutaOptima(origen, destino, criterio);
                _ultimaRutaCalculada = res;

                if (res.RutaEncontrada)
                {
                    string secuencia = ConstruirTextoSecuenciaNodos(res.SecuenciaNodos);
                    _lblResumenRuta.Text = $"Ruta Óptima ({criterio}): {secuencia}";
                    _lblResumenRuta.ForeColor = EstilosUI.ColorSecundario;
                    _lblTotalesRuta.Text =
                        $"Distancia Total: {res.DistanciaTotalKm:F1} km | " +
                        $"Tiempo Total: {res.TiempoTotalMinutos:F1} min | " +
                        $"Costo Total: ${res.CostoTotal:F2} | Tramos: {res.TramosRuta.Length}";

                    RegistrarEventoRuteo(
                        $"[DIJKSTRA OK - {criterio}] {secuencia} | {res.DistanciaTotalKm:F1} km, {res.TiempoTotalMinutos:F1} min, ${res.CostoTotal:F2}.");
                }
                else
                {
                    _lblResumenRuta.Text = res.MensajeEstado;
                    _lblResumenRuta.ForeColor = EstilosUI.ColorPeligro;
                    _lblTotalesRuta.Text = "Distancia Total: ∞ | Tiempo Total: ∞ | Costo Total: ∞";
                    RegistrarEventoRuteo($"[SIN RUTA] {res.MensajeEstado}");
                }

                ActualizarTablaHojaRuta(res);
                _panelMapaGrafo.Invalidate();
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                RegistrarEventoRuteo($"[ERROR DIJKSTRA] {ex.Message}");
                MessageBox.Show(ex.Message, "Error en cálculo de ruta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnRestablecerRed_Click(object? sender, EventArgs e)
        {
            _ruteoService.CargarRedInicial();
            _ultimaRutaCalculada = null;
            _lblResumenRuta.Text = "Red logística inicial restablecida. Seleccione origen y destino.";
            _lblResumenRuta.ForeColor = EstilosUI.ColorPrimario;
            _lblTotalesRuta.Text = "Distancia Total: — | Tiempo Total: — | Costo Total: —";
            _dgvHojaRuta.Rows.Clear();
            ActualizarVistaRedLogistica();
            RegistrarEventoRuteo("[RED RESTABLECIDA] Topología inicial recargada.");
        }

        private CriterioOptimizacionRuta ObtenerCriterioSeleccionado() =>
            _cmbCriterioRuta.SelectedIndex switch
            {
                1 => CriterioOptimizacionRuta.TiempoMinutos,
                2 => CriterioOptimizacionRuta.Costo,
                _ => CriterioOptimizacionRuta.DistanciaKm
            };

        private static string ConstruirTextoSecuenciaNodos(NodoDistribucion[] nodos)
        {
            if (nodos.Length == 0)
                return string.Empty;

            string texto = nodos[0].Id;
            for (int i = 1; i < nodos.Length; i++)
            {
                texto += $" → {nodos[i].Id}";
            }

            return texto;
        }

        private void ActualizarTablaHojaRuta(ResultadoRutaOptima res)
        {
            _dgvHojaRuta.Rows.Clear();
            if (!res.RutaEncontrada)
                return;

            double acumulado = 0.0;
            for (int i = 0; i < res.TramosRuta.Length; i++)
            {
                AristaVial tramo = res.TramosRuta[i];
                acumulado += res.Criterio switch
                {
                    CriterioOptimizacionRuta.DistanciaKm => tramo.DistanciaKm,
                    CriterioOptimizacionRuta.TiempoMinutos => tramo.TiempoMinutos,
                    CriterioOptimizacionRuta.Costo => (double)tramo.Costo,
                    _ => tramo.DistanciaKm
                };

                string textoAcumulado = res.Criterio switch
                {
                    CriterioOptimizacionRuta.DistanciaKm => $"{acumulado:F1} km",
                    CriterioOptimizacionRuta.TiempoMinutos => $"{acumulado:F1} min",
                    CriterioOptimizacionRuta.Costo => $"${acumulado:F2}",
                    _ => $"{acumulado:F1}"
                };

                _dgvHojaRuta.Rows.Add(
                    i + 1,
                    tramo.OrigenId,
                    tramo.DestinoId,
                    tramo.DistanciaKm.ToString("F1"),
                    tramo.TiempoMinutos.ToString("F1"),
                    $"${tramo.Costo:F2}",
                    textoAcumulado);
            }
        }

        private void ActualizarVistaRedLogistica()
        {
            NodoDistribucion[] nodos = _ruteoService.Grafo.ObtenerNodos();
            AristaVial[] aristas = _ruteoService.Grafo.ObtenerAristas();

            string? prevOrigen = _cmbRutaOrigen.SelectedItem as string;
            string? prevDestino = _cmbRutaDestino.SelectedItem as string;

            _cmbAristaOrigen.Items.Clear();
            _cmbAristaDestino.Items.Clear();
            _cmbRutaOrigen.Items.Clear();
            _cmbRutaDestino.Items.Clear();

            for (int i = 0; i < nodos.Length; i++)
            {
                string id = nodos[i].Id;
                _cmbAristaOrigen.Items.Add(id);
                _cmbAristaDestino.Items.Add(id);
                _cmbRutaOrigen.Items.Add(id);
                _cmbRutaDestino.Items.Add(id);
            }

            if (nodos.Length > 0)
            {
                _cmbAristaOrigen.SelectedIndex = 0;
                _cmbAristaDestino.SelectedIndex = nodos.Length > 1 ? 1 : 0;

                if (prevOrigen is not null && _cmbRutaOrigen.Items.Contains(prevOrigen))
                    _cmbRutaOrigen.SelectedItem = prevOrigen;
                else
                    _cmbRutaOrigen.SelectedIndex = 0;

                if (prevDestino is not null && _cmbRutaDestino.Items.Contains(prevDestino))
                    _cmbRutaDestino.SelectedItem = prevDestino;
                else
                    _cmbRutaDestino.SelectedIndex = _cmbRutaDestino.Items.Contains("DOM-001")
                        ? _cmbRutaDestino.Items.IndexOf("DOM-001")
                        : (nodos.Length > 1 ? 1 : 0);
            }

            _dgvNodosRed.Rows.Clear();
            for (int i = 0; i < nodos.Length; i++)
            {
                NodoDistribucion n = nodos[i];
                AristaVial[] vecinos = _ruteoService.Grafo.ObtenerVecinos(n.Id);
                _dgvNodosRed.Rows.Add(n.Id, n.Nombre, n.Tipo.ToString(), n.Direccion, vecinos.Length);
            }

            _dgvAristasRed.Rows.Clear();
            for (int i = 0; i < aristas.Length; i++)
            {
                AristaVial a = aristas[i];
                _dgvAristasRed.Rows.Add(
                    a.OrigenId,
                    a.DestinoId,
                    a.DistanciaKm.ToString("F1"),
                    a.TiempoMinutos.ToString("F1"),
                    $"${a.Costo:F2}");
            }

            ActualizarSelectorPedidosRuteo();
            RefrescarCombosVerticesRecepcion();
            _panelMapaGrafo.Invalidate();
        }

        private void ActualizarSelectorPedidosRuteo()
        {
            if (_cmbPedidoRuteo is null)
                return;

            _cmbPedidoRuteo.Items.Clear();
            var almacen = _recepcionService.AlmacenDinamico;
            for (int i = 0; i < almacen.Cantidad; i++)
            {
                Pedido p = almacen[i];
                _cmbPedidoRuteo.Items.Add($"{p.IdPedido} ({p.NodoOrigenId} → {p.NodoDestinoId})");
            }

            if (_cmbPedidoRuteo.Items.Count > 0)
                _cmbPedidoRuteo.SelectedIndex = 0;
        }

        private void PanelMapaGrafo_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(248, 250, 252));

            NodoDistribucion[] nodos = _ruteoService.Grafo.ObtenerNodos();
            AristaVial[] aristas = _ruteoService.Grafo.ObtenerAristas();

            if (nodos.Length == 0)
            {
                using Font fuenteVacio = new("Segoe UI", 10F, FontStyle.Italic);
                using Brush pincelTexto = new SolidBrush(EstilosUI.ColorTextoSecundario);
                g.DrawString("Grafo vacío. Agregue vértices para visualizar la red logística.", fuenteVacio, pincelTexto, 20, 20);
                return;
            }

            int ancho = _panelMapaGrafo.ClientSize.Width;
            int alto = _panelMapaGrafo.ClientSize.Height;
            if (ancho < 120 || alto < 120)
                return;

            PointF[] posiciones = CalcularPosicionesNodos(nodos.Length, ancho, alto);
            CriterioOptimizacionRuta criterioActivo = ObtenerCriterioSeleccionado();

            using Pen penNormal = new(Color.FromArgb(148, 163, 184), 1.6f);
            using Pen penOptimo = new(EstilosUI.ColorSecundario, 3.4f);
            using AdjustableArrowCap flechaNormal = new(4.5f, 5.5f, true);
            using AdjustableArrowCap flechaOptima = new(5.5f, 6.5f, true);
            penNormal.CustomEndCap = flechaNormal;
            penOptimo.CustomEndCap = flechaOptima;

            using Font fuentePeso = new("Segoe UI", 7.8F, FontStyle.Bold);
            using Brush fondoEtiqueta = new SolidBrush(Color.FromArgb(235, 255, 255, 255));

            // 1. Dibujar aristas normales primero y óptimas encima
            for (int pasoOptimo = 0; pasoOptimo < 2; pasoOptimo++)
            {
                bool dibujarSoloOptimas = pasoOptimo == 1;

                for (int i = 0; i < aristas.Length; i++)
                {
                    AristaVial a = aristas[i];
                    bool esOptima = EsAristaEnRutaOptima(a);
                    if (esOptima != dibujarSoloOptimas)
                        continue;

                    int idxOrig = _ruteoService.Grafo.BuscarIndiceVertice(a.OrigenId);
                    int idxDest = _ruteoService.Grafo.BuscarIndiceVertice(a.DestinoId);
                    if (idxOrig < 0 || idxDest < 0)
                        continue;

                    PointF p1 = posiciones[idxOrig];
                    PointF p2 = posiciones[idxDest];

                    float dx = p2.X - p1.X;
                    float dy = p2.Y - p1.Y;
                    float dist = MathF.Sqrt(dx * dx + dy * dy);
                    if (dist < 1f)
                        continue;

                    float radio = 22f;
                    PointF inicio = new(p1.X + (dx / dist) * radio, p1.Y + (dy / dist) * radio);
                    PointF fin = new(p2.X - (dx / dist) * (radio + 3f), p2.Y - (dy / dist) * (radio + 3f));

                    // Desplazamiento perpendicular ligero para distinguir aristas opuestas
                    float perpX = -dy / dist * 7f;
                    float perpY = dx / dist * 7f;
                    inicio = new PointF(inicio.X + perpX, inicio.Y + perpY);
                    fin = new PointF(fin.X + perpX, fin.Y + perpY);

                    g.DrawLine(esOptima ? penOptimo : penNormal, inicio, fin);

                    string etiqueta = criterioActivo switch
                    {
                        CriterioOptimizacionRuta.DistanciaKm => $"{a.DistanciaKm:F0}km",
                        CriterioOptimizacionRuta.TiempoMinutos => $"{a.TiempoMinutos:F0}m",
                        CriterioOptimizacionRuta.Costo => $"${a.Costo:F0}",
                        _ => $"{a.DistanciaKm:F0}"
                    };

                    PointF medio = new((inicio.X + fin.X) / 2f, (inicio.Y + fin.Y) / 2f);
                    SizeF tam = g.MeasureString(etiqueta, fuentePeso);
                    g.FillRectangle(fondoEtiqueta, medio.X - tam.Width / 2f, medio.Y - tam.Height / 2f, tam.Width, tam.Height);

                    using Brush brushPeso = new SolidBrush(esOptima ? EstilosUI.ColorSecundario : EstilosUI.ColorTextoSecundario);
                    g.DrawString(etiqueta, fuentePeso, brushPeso, medio.X - tam.Width / 2f, medio.Y - tam.Height / 2f);
                }
            }

            // 2. Dibujar nodos con insignia de tipo interna y etiqueta completa debajo
            using Font fuenteInsignia = new("Segoe UI", 8F, FontStyle.Bold);
            using Font fuenteIdNodo = new("Segoe UI", 8F, FontStyle.Bold);
            using Pen bordeNormal = new(Color.White, 2f);
            using Pen bordeOptimo = new(Color.FromArgb(245, 158, 11), 3f);
            using Brush fondoId = new SolidBrush(Color.FromArgb(242, 255, 255, 255));
            using Pen bordeId = new(Color.FromArgb(203, 213, 225), 1f);

            for (int i = 0; i < nodos.Length; i++)
            {
                NodoDistribucion nodo = nodos[i];
                PointF centro = posiciones[i];
                float r = 18f;
                RectangleF rect = new(centro.X - r, centro.Y - r, r * 2, r * 2);

                bool enRuta = EsNodoEnRutaOptima(nodo.Id);
                Color colorRelleno = nodo.Tipo switch
                {
                    TipoNodoLogistico.AlmacenCentral => EstilosUI.ColorPrimario,
                    TipoNodoLogistico.CentroAcopio => Color.FromArgb(14, 116, 144),
                    _ => Color.FromArgb(71, 85, 105)
                };

                if (enRuta)
                    colorRelleno = EstilosUI.ColorSecundario;

                using Brush relleno = new SolidBrush(colorRelleno);
                g.FillEllipse(relleno, rect);
                g.DrawEllipse(enRuta ? bordeOptimo : bordeNormal, rect);

                string insignia = nodo.Tipo switch
                {
                    TipoNodoLogistico.AlmacenCentral => "ALM",
                    TipoNodoLogistico.CentroAcopio => "ACO",
                    _ => "DOM"
                };
                SizeF tamInsignia = g.MeasureString(insignia, fuenteInsignia);
                g.DrawString(
                    insignia,
                    fuenteInsignia,
                    Brushes.White,
                    centro.X - tamInsignia.Width / 2f,
                    centro.Y - tamInsignia.Height / 2f);

                // Etiqueta completa del ID debajo del círculo para lectura clara sin recortes
                SizeF tamId = g.MeasureString(nodo.Id, fuenteIdNodo);
                float labelX = Math.Clamp(centro.X - tamId.Width / 2f, 4f, ancho - tamId.Width - 6f);
                float labelY = Math.Min(centro.Y + r + 3f, alto - tamId.Height - 4f);
                RectangleF rectEtiqueta = new(labelX - 3f, labelY - 1f, tamId.Width + 6f, tamId.Height + 2f);

                g.FillRectangle(fondoId, rectEtiqueta);
                g.DrawRectangle(bordeId, rectEtiqueta.X, rectEtiqueta.Y, rectEtiqueta.Width, rectEtiqueta.Height);
                using Brush brushId = new SolidBrush(enRuta ? EstilosUI.ColorSecundario : EstilosUI.ColorTextoPrincipal);
                g.DrawString(nodo.Id, fuenteIdNodo, brushId, labelX, labelY);
            }

            // 3. Leyenda compacta
            using Font fuenteLeyenda = new("Segoe UI", 8F, FontStyle.Regular);
            g.DrawString(
                "Azul: Almacén | Cian: Acopio | Gris: Domicilio | Verde: Ruta Óptima",
                fuenteLeyenda,
                Brushes.DimGray,
                10,
                8);
        }

        private static PointF[] CalcularPosicionesNodos(int total, int ancho, int alto)
        {
            PointF[] puntos = new PointF[total];
            float cx = ancho / 2f;
            float cy = (alto + 12f) / 2f;
            float rx = Math.Max(65f, ancho / 2f - 72f);
            float ry = Math.Max(45f, alto / 2f - 54f);

            for (int i = 0; i < total; i++)
            {
                double angulo = -Math.PI / 2.0 + (2.0 * Math.PI * i) / total;
                puntos[i] = new PointF(
                    cx + (float)(rx * Math.Cos(angulo)),
                    cy + (float)(ry * Math.Sin(angulo)));
            }

            return puntos;
        }

        private bool EsNodoEnRutaOptima(string idNodo)
        {
            if (_ultimaRutaCalculada is null || !_ultimaRutaCalculada.RutaEncontrada)
                return false;

            NodoDistribucion[] seq = _ultimaRutaCalculada.SecuenciaNodos;
            for (int i = 0; i < seq.Length; i++)
            {
                if (string.Equals(seq[i].Id, idNodo, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        private bool EsAristaEnRutaOptima(AristaVial arista)
        {
            if (_ultimaRutaCalculada is null || !_ultimaRutaCalculada.RutaEncontrada)
                return false;

            AristaVial[] tramos = _ultimaRutaCalculada.TramosRuta;
            for (int i = 0; i < tramos.Length; i++)
            {
                if (string.Equals(tramos[i].OrigenId, arista.OrigenId, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(tramos[i].DestinoId, arista.DestinoId, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static void RegistrarEventoRuteo(string _)
        {
            // Bitácora visual removida; método conservado de forma segura.
        }

        #endregion

        #region Pestaña 5: Ordenamiento y Benchmarks

        private void ConstruirPestanaBenchmarks(TabPage tab)
        {
            tab.Padding = new Padding(12);

            TableLayoutPanel layoutPrincipal = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 495F));
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Panel panelIzquierdo = ConstruirPanelControlBenchmarks();
            Panel panelDerecho = ConstruirPanelVisualizacionBenchmarks();

            layoutPrincipal.Controls.Add(panelIzquierdo, 0, 0);
            layoutPrincipal.Controls.Add(panelDerecho, 1, 0);
            tab.Controls.Add(layoutPrincipal);
        }

        private Panel ConstruirPanelControlBenchmarks()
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
            pilaVertical.RowStyles.Add(new RowStyle(SizeType.Absolute, 345F));
            pilaVertical.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // 1. Configuración y Acciones de Benchmark
            GroupBox grpConfig = new()
            {
                Text = "Configuración de Ordenamiento",
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                BackColor = EstilosUI.ColorPanel,
                Padding = new Padding(10)
            };

            TableLayoutPanel layoutConfig = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            layoutConfig.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutConfig.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            TableLayoutPanel tblCampos = new()
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 2,
                RowCount = 4
            };
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));

            _cmbTamanoBenchmark = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = EstilosUI.FuenteNormal, Margin = new Padding(6, 2, 2, 2) };
            _cmbTamanoBenchmark.Items.Add("10,000 registros");
            _cmbTamanoBenchmark.Items.Add("50,000 registros");
            _cmbTamanoBenchmark.Items.Add("100,000 registros");
            _cmbTamanoBenchmark.Items.Add("Pedidos actuales (Almacén)");
            _cmbTamanoBenchmark.SelectedIndex = 0;

            _cmbEscenarioBenchmark = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = EstilosUI.FuenteNormal, Margin = new Padding(6, 2, 2, 2) };
            _cmbEscenarioBenchmark.Items.Add(EscenarioDatosBenchmark.Aleatorio);
            _cmbEscenarioBenchmark.Items.Add(EscenarioDatosBenchmark.YaOrdenado);
            _cmbEscenarioBenchmark.Items.Add(EscenarioDatosBenchmark.Inverso);
            _cmbEscenarioBenchmark.SelectedIndex = 0;

            _cmbCriterioOrdenamiento = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = EstilosUI.FuenteNormal, Margin = new Padding(6, 2, 2, 2) };
            _cmbCriterioOrdenamiento.Items.Add("PesoKg (Ascendente)");
            _cmbCriterioOrdenamiento.Items.Add("PesoKg (Descendente)");
            _cmbCriterioOrdenamiento.Items.Add("Prioridad (Express primero)");
            _cmbCriterioOrdenamiento.Items.Add("Número de Guía");
            _cmbCriterioOrdenamiento.Items.Add("Código Postal Destino");
            _cmbCriterioOrdenamiento.SelectedIndex = 0;

            _chkContrasteCuadratico = new CheckBox
            {
                Text = "Incluir contraste InsertionSort O(n²) [10k]",
                Checked = true,
                AutoSize = true,
                Font = EstilosUI.FuenteNormal,
                Margin = new Padding(6, 4, 14, 2)
            };

            AgregarFilaFormulario(tblCampos, 0, "Tamaño de Lote:", _cmbTamanoBenchmark);
            AgregarFilaFormulario(tblCampos, 1, "Escenario Datos:", _cmbEscenarioBenchmark);
            AgregarFilaFormulario(tblCampos, 2, "Criterio:", _cmbCriterioOrdenamiento);
            tblCampos.Controls.Add(_chkContrasteCuadratico, 0, 3);
            tblCampos.SetColumnSpan(_chkContrasteCuadratico, 2);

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

            Button btnEjecutar = new() { Text = "Ejecutar Benchmark", Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 2) };
            EstilosUI.EstilizarBoton(btnEjecutar, EstilosUI.ColorPrimario);
            btnEjecutar.Click += BtnEjecutarBenchmark_Click;

            Button btnBateria = new() { Text = "Ejecutar Batería Completa (10k / 50k / 100k)", Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 2) };
            EstilosUI.EstilizarBoton(btnBateria, EstilosUI.ColorSecundario);
            btnBateria.Click += BtnBateriaCompleta_Click;

            Button btnOrdenarMuestra = new() { Text = "Ordenar Lote Visible (Ver Muestra)", Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 2) };
            EstilosUI.EstilizarBoton(btnOrdenarMuestra, EstilosUI.ColorAdvertencia);
            btnOrdenarMuestra.Click += BtnOrdenarLoteVisible_Click;

            Button btnLimpiarBench = new() { Text = "Limpiar Resultados", Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 2) };
            EstilosUI.EstilizarBoton(btnLimpiarBench, EstilosUI.ColorPeligro);
            btnLimpiarBench.Click += BtnLimpiarBenchmarks_Click;

            tblBotones.Controls.Add(btnEjecutar, 0, 0);
            tblBotones.Controls.Add(btnBateria, 0, 1);
            tblBotones.Controls.Add(btnOrdenarMuestra, 0, 2);
            tblBotones.Controls.Add(btnLimpiarBench, 0, 3);

            layoutConfig.Controls.Add(tblCampos, 0, 0);
            layoutConfig.Controls.Add(tblBotones, 0, 1);
            grpConfig.Controls.Add(layoutConfig);

            pilaVertical.Controls.Add(grpConfig, 0, 0);
            pilaVertical.Controls.Add(new Panel { Dock = DockStyle.Fill }, 0, 1);
            contenedor.Controls.Add(pilaVertical);

            return contenedor;
        }

        private Panel ConstruirPanelVisualizacionBenchmarks()
        {
            Panel contenedor = new() { Dock = DockStyle.Fill };

            TableLayoutPanel layoutDerecho = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            layoutDerecho.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            layoutDerecho.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            // 1. Tabla de Resultados de Benchmarks
            GroupBox grpResultados = new()
            {
                Text = "Resultados Empíricos de Benchmarks (Stopwatch y Memoria Administrada)",
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                BackColor = EstilosUI.ColorPanel,
                Padding = new Padding(10)
            };

            _dgvResultadosBenchmark = new DataGridView { Dock = DockStyle.Fill };
            EstilosUI.ConfigurarGrid(_dgvResultadosBenchmark);
            _dgvResultadosBenchmark.Columns.Add("Algoritmo", "Algoritmo");
            _dgvResultadosBenchmark.Columns.Add("N", "N");
            _dgvResultadosBenchmark.Columns.Add("Escenario", "Escenario");
            _dgvResultadosBenchmark.Columns.Add("Criterio", "Criterio");
            _dgvResultadosBenchmark.Columns.Add("TiempoMs", "Tiempo (ms)");
            _dgvResultadosBenchmark.Columns.Add("Comparaciones", "Comparaciones");
            _dgvResultadosBenchmark.Columns.Add("Intercambios", "Intercambios");
            _dgvResultadosBenchmark.Columns.Add("Memoria", "Mem. (KB)");
            _dgvResultadosBenchmark.Columns.Add("Estado", "Estado");

            _dgvResultadosBenchmark.Columns["Algoritmo"]!.FillWeight = 135;
            _dgvResultadosBenchmark.Columns["N"]!.FillWeight = 60;
            _dgvResultadosBenchmark.Columns["TiempoMs"]!.FillWeight = 75;
            _dgvResultadosBenchmark.Columns["Memoria"]!.FillWeight = 65;
            grpResultados.Controls.Add(_dgvResultadosBenchmark);

            // 2. Muestra Ordenada
            GroupBox grpMuestra = new()
            {
                Text = "Muestra de Lote Ordenado (Primeros 200 Registros)",
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                BackColor = EstilosUI.ColorPanel,
                Padding = new Padding(10)
            };

            TableLayoutPanel layoutMuestra = new() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            layoutMuestra.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutMuestra.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            _lblResumenMuestra = new Label
            {
                AutoSize = true,
                Font = EstilosUI.FuenteNormal,
                ForeColor = EstilosUI.ColorTextoSecundario,
                Text = "Presione 'Ordenar Lote Visible' para inspeccionar el resultado ordenado.",
                Margin = new Padding(0, 2, 0, 6)
            };

            _dgvMuestraOrdenada = new DataGridView { Dock = DockStyle.Fill };
            EstilosUI.ConfigurarGrid(_dgvMuestraOrdenada);
            _dgvMuestraOrdenada.Columns.Add("Pos", "Pos.");
            _dgvMuestraOrdenada.Columns.Add("IdPedido", "ID Pedido");
            _dgvMuestraOrdenada.Columns.Add("Guia", "Núm. Guía");
            _dgvMuestraOrdenada.Columns.Add("Peso", "Peso (kg)");
            _dgvMuestraOrdenada.Columns.Add("Prioridad", "Prioridad");
            _dgvMuestraOrdenada.Columns.Add("CP", "CP Destino");
            _dgvMuestraOrdenada.Columns.Add("Estado", "Estado");
            _dgvMuestraOrdenada.Columns["Pos"]!.FillWeight = 45;
            _dgvMuestraOrdenada.Columns["Peso"]!.FillWeight = 65;

            layoutMuestra.Controls.Add(_lblResumenMuestra, 0, 0);
            layoutMuestra.Controls.Add(_dgvMuestraOrdenada, 0, 1);
            grpMuestra.Controls.Add(layoutMuestra);

            layoutDerecho.Controls.Add(grpResultados, 0, 0);
            layoutDerecho.Controls.Add(grpMuestra, 0, 1);
            contenedor.Controls.Add(layoutDerecho);

            return contenedor;
        }

        private void BtnEjecutarBenchmark_Click(object? sender, EventArgs e)
        {
            CriterioOrdenamiento criterio = ObtenerCriterioOrdenamientoSeleccionado();
            EscenarioDatosBenchmark escenario = _cmbEscenarioBenchmark.SelectedItem is EscenarioDatosBenchmark esc
                ? esc
                : EscenarioDatosBenchmark.Aleatorio;

            try
            {
                Cursor = Cursors.WaitCursor;

                if (_cmbTamanoBenchmark.SelectedIndex == 3)
                {
                    Pedido[] ordenados = _benchmarkService.OrdenarLote(
                        0,
                        escenario,
                        criterio,
                        _recepcionService.AlmacenDinamico,
                        out ResultadoBenchmarkOrdenamiento res);

                    MostrarMuestraOrdenada(ordenados, res);
                    ActualizarTablaBenchmarks();
                    RegistrarEventoBenchmarks(
                        $"[ALMACÉN ACTUAL N={res.TamanoN}] QuickSort={res.TiempoMs:F3} ms | {res.Comparaciones:N0} comp | {res.Intercambios:N0} swaps.");
                    return;
                }

                int tamano = ObtenerTamanoBenchmarkSeleccionado();
                ResultadoBenchmarkOrdenamiento[] resultados = _benchmarkService.EjecutarBenchmark(
                    tamano,
                    escenario,
                    criterio,
                    _chkContrasteCuadratico.Checked);

                ActualizarTablaBenchmarks();
                for (int i = 0; i < resultados.Length; i++)
                {
                    ResultadoBenchmarkOrdenamiento r = resultados[i];
                    RegistrarEventoBenchmarks(
                        $"[{r.Algoritmo}] N={r.TamanoN:N0} | {r.Escenario} | {r.TiempoMs:F2} ms | " +
                        $"{r.Comparaciones:N0} comp | {r.Intercambios:N0} swaps | {r.Estado}");
                }
            }
            catch (InvalidOperationException ex)
            {
                RegistrarEventoBenchmarks($"[AVISO] {ex.Message}");
                MessageBox.Show(ex.Message, "Lote no disponible", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void BtnBateriaCompleta_Click(object? sender, EventArgs e)
        {
            CriterioOrdenamiento criterio = ObtenerCriterioOrdenamientoSeleccionado();
            try
            {
                Cursor = Cursors.WaitCursor;
                RegistrarEventoBenchmarks($"[BATERÍA INICIADA] Ejecutando 10k, 50k y 100k en Aleatorio, YaOrdenado e Inverso ({criterio})...");

                ResultadoBenchmarkOrdenamiento[] resultados = _benchmarkService.EjecutarBateriaCompleta(
                    criterio,
                    _chkContrasteCuadratico.Checked);

                ActualizarTablaBenchmarks();
                RegistrarEventoBenchmarks($"[BATERÍA COMPLETADA] {resultados.Length} corrida(s) registradas.");
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void BtnOrdenarLoteVisible_Click(object? sender, EventArgs e)
        {
            CriterioOrdenamiento criterio = ObtenerCriterioOrdenamientoSeleccionado();
            EscenarioDatosBenchmark escenario = _cmbEscenarioBenchmark.SelectedItem is EscenarioDatosBenchmark esc
                ? esc
                : EscenarioDatosBenchmark.Aleatorio;

            try
            {
                Cursor = Cursors.WaitCursor;
                bool usarAlmacen = _cmbTamanoBenchmark.SelectedIndex == 3;
                int tamano = usarAlmacen ? 0 : ObtenerTamanoBenchmarkSeleccionado();

                Pedido[] ordenados = _benchmarkService.OrdenarLote(
                    tamano,
                    escenario,
                    criterio,
                    usarAlmacen ? _recepcionService.AlmacenDinamico : null,
                    out ResultadoBenchmarkOrdenamiento res);

                MostrarMuestraOrdenada(ordenados, res);
                ActualizarTablaBenchmarks();
                RegistrarEventoBenchmarks(
                    $"[MUESTRA ORDENADA] {res.TamanoN:N0} registros por {criterio} en {res.TiempoMs:F2} ms ({res.Estado}).");
            }
            catch (InvalidOperationException ex)
            {
                RegistrarEventoBenchmarks($"[AVISO] {ex.Message}");
                MessageBox.Show(ex.Message, "Almacén vacío", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void BtnLimpiarBenchmarks_Click(object? sender, EventArgs e)
        {
            _benchmarkService.LimpiarHistorial();
            _dgvResultadosBenchmark.Rows.Clear();
            _dgvMuestraOrdenada.Rows.Clear();
            _lblResumenMuestra.Text = "Resultados limpiados.";
            RegistrarEventoBenchmarks("[LIMPIEZA] Historial de benchmarks limpiado.");
        }

        private int ObtenerTamanoBenchmarkSeleccionado() =>
            _cmbTamanoBenchmark.SelectedIndex switch
            {
                1 => 50000,
                2 => 100000,
                _ => 10000
            };

        private CriterioOrdenamiento ObtenerCriterioOrdenamientoSeleccionado() =>
            _cmbCriterioOrdenamiento.SelectedIndex switch
            {
                1 => CriterioOrdenamiento.PesoDescendente,
                2 => CriterioOrdenamiento.PrioridadExpressPrimero,
                3 => CriterioOrdenamiento.NumeroGuia,
                4 => CriterioOrdenamiento.CodigoPostalDestino,
                _ => CriterioOrdenamiento.PesoAscendente
            };

        private void ActualizarTablaBenchmarks()
        {
            var historial = _benchmarkService.HistorialResultados;
            _dgvResultadosBenchmark.SuspendLayout();
            _dgvResultadosBenchmark.Rows.Clear();

            for (int i = historial.Cantidad - 1; i >= 0; i--)
            {
                ResultadoBenchmarkOrdenamiento r = historial[i];
                _dgvResultadosBenchmark.Rows.Add(
                    r.Algoritmo,
                    r.TamanoN.ToString("N0"),
                    r.Escenario.ToString(),
                    r.Criterio.ToString(),
                    r.TiempoMs.ToString("F3"),
                    r.Comparaciones.ToString("N0"),
                    r.Intercambios.ToString("N0"),
                    (r.MemoriaAproximadaBytes / 1024.0).ToString("F1"),
                    r.Estado);
            }

            _dgvResultadosBenchmark.ResumeLayout();
        }

        private void MostrarMuestraOrdenada(Pedido[] ordenados, ResultadoBenchmarkOrdenamiento res)
        {
            int limite = Math.Min(200, ordenados.Length);
            _lblResumenMuestra.Text =
                $"Mostrando {limite} de {ordenados.Length:N0} registros | Criterio: {res.Criterio} | " +
                $"Tiempo: {res.TiempoMs:F3} ms | {res.Estado}";

            _dgvMuestraOrdenada.SuspendLayout();
            _dgvMuestraOrdenada.Rows.Clear();

            for (int i = 0; i < limite; i++)
            {
                Pedido p = ordenados[i];
                _dgvMuestraOrdenada.Rows.Add(
                    i + 1,
                    p.IdPedido,
                    p.Paquete.NumeroGuia,
                    p.Paquete.PesoKg.ToString("F2"),
                    p.Paquete.Prioridad.ToString(),
                    p.Paquete.CodigoPostalDestino,
                    p.Paquete.Estado.ToString());
            }

            _dgvMuestraOrdenada.ResumeLayout();
        }

        private static void RegistrarEventoBenchmarks(string _)
        {
            // Bitácora visual removida; método conservado de forma segura.
        }

        #endregion

        #region Pestaña 6: Pruebas y Casos Borde

        private void ConstruirPestanaPruebas(TabPage tab)
        {
            tab.Padding = new Padding(12);

            TableLayoutPanel layoutPrincipal = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 495F));
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Panel panelIzquierdo = ConstruirPanelControlPruebas();
            Panel panelDerecho = ConstruirPanelVisualizacionPruebas();

            layoutPrincipal.Controls.Add(panelIzquierdo, 0, 0);
            layoutPrincipal.Controls.Add(panelDerecho, 1, 0);
            tab.Controls.Add(layoutPrincipal);
        }

        private Panel ConstruirPanelControlPruebas()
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
            pilaVertical.RowStyles.Add(new RowStyle(SizeType.Absolute, 430F));
            pilaVertical.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            GroupBox grpAcciones = new()
            {
                Text = "Suite de Pruebas Unitarias y Casos Borde",
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                BackColor = EstilosUI.ColorPanel,
                Padding = new Padding(10)
            };

            TableLayoutPanel tblBotones = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 9
            };
            for (int r = 0; r < 9; r++)
                tblBotones.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / 9F));

            Button btnTodas = new() { Text = "Ejecutar Todas las Pruebas y Casos Borde", Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 6) };
            EstilosUI.EstilizarBoton(btnTodas, EstilosUI.ColorPrimario);
            btnTodas.Click += (_, _) => MostrarResultadosPruebas("Batería Completa", _suitePruebas.EjecutarTodas());

            Button btnBuffer = new() { Text = "1. BufferEstático (Overflow / Underflow)", Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 2) };
            EstilosUI.EstilizarBoton(btnBuffer, EstilosUI.ColorSecundario);
            btnBuffer.Click += (_, _) => MostrarResultadosPruebas("BufferEstático", _suitePruebas.ProbarDesbordamientoYSubdesbordamientoBuffer());

            Button btnArreglo = new() { Text = "2. ArregloDinámico (Crecimiento / Borrado)", Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 2) };
            EstilosUI.EstilizarBoton(btnArreglo, EstilosUI.ColorSecundario);
            btnArreglo.Click += (_, _) => MostrarResultadosPruebas("ArregloDinámico", _suitePruebas.ProbarArregloDinamicoCrecimientoYEliminacion());

            Button btnPilaCola = new() { Text = "3. ColaPrioridad y Pila (Vacías / Orden)", Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 2) };
            EstilosUI.EstilizarBoton(btnPilaCola, EstilosUI.ColorSecundario);
            btnPilaCola.Click += (_, _) => MostrarResultadosPruebas("ColaPrioridad y Pila", _suitePruebas.ProbarPilaYColaPrioridadVaciasYOrden());

            Button btnCapacidad = new() { Text = "4. Flota (Sobrepeso) y Pila Undo", Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 2) };
            EstilosUI.EstilizarBoton(btnCapacidad, EstilosUI.ColorAdvertencia);
            btnCapacidad.Click += (_, _) => MostrarResultadosPruebas("Flota y Undo", _suitePruebas.ProbarExcesoCapacidadVehiculoYUndo());

            Button btnHash = new() { Text = "5. TablaHash (Duplicados / Inexistentes)", Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 2) };
            EstilosUI.EstilizarBoton(btnHash, EstilosUI.ColorAdvertencia);
            btnHash.Click += (_, _) => MostrarResultadosPruebas("TablaHashPaquetes", _suitePruebas.ProbarTablaHashDuplicadosEInexistentes());

            Button btnDijkstra = new() { Text = "6. Dijkstra (Vértice Aislado / Inexistente)", Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 2) };
            EstilosUI.EstilizarBoton(btnDijkstra, EstilosUI.ColorAdvertencia);
            btnDijkstra.Click += (_, _) => MostrarResultadosPruebas("GrafoLogistico y Dijkstra", _suitePruebas.ProbarGrafoYRutaInalcanzableOInexistente());

            Button btnQuickSort = new() { Text = "7. QuickSort (Vacío / 1 Elem. / Null)", Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 2) };
            EstilosUI.EstilizarBoton(btnQuickSort, EstilosUI.ColorTextoSecundario);
            btnQuickSort.Click += (_, _) => MostrarResultadosPruebas("Ordenamiento QuickSort", _suitePruebas.ProbarQuickSortCasosBordeYOrden());

            Button btnEntidades = new() { Text = "8. Validaciones Defensivas de Entidades", Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 2) };
            EstilosUI.EstilizarBoton(btnEntidades, EstilosUI.ColorTextoSecundario);
            btnEntidades.Click += (_, _) => MostrarResultadosPruebas("Dominio y Entidades", _suitePruebas.ProbarValidacionesEntidadesDominio());

            tblBotones.Controls.Add(btnTodas, 0, 0);
            tblBotones.Controls.Add(btnBuffer, 0, 1);
            tblBotones.Controls.Add(btnArreglo, 0, 2);
            tblBotones.Controls.Add(btnPilaCola, 0, 3);
            tblBotones.Controls.Add(btnCapacidad, 0, 4);
            tblBotones.Controls.Add(btnHash, 0, 5);
            tblBotones.Controls.Add(btnDijkstra, 0, 6);
            tblBotones.Controls.Add(btnQuickSort, 0, 7);
            tblBotones.Controls.Add(btnEntidades, 0, 8);
            grpAcciones.Controls.Add(tblBotones);

            pilaVertical.Controls.Add(grpAcciones, 0, 0);
            pilaVertical.Controls.Add(new Panel { Dock = DockStyle.Fill }, 0, 1);
            contenedor.Controls.Add(pilaVertical);

            return contenedor;
        }

        private Panel ConstruirPanelVisualizacionPruebas()
        {
            Panel contenedor = new() { Dock = DockStyle.Fill };

            GroupBox grpResultados = new()
            {
                Text = "Resultados de Verificación (PASS / FAIL) y Casos Borde",
                Dock = DockStyle.Fill,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoPrincipal,
                BackColor = EstilosUI.ColorPanel,
                Padding = new Padding(10)
            };

            TableLayoutPanel layout = new() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            _lblResumenPruebas = new Label
            {
                AutoSize = true,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.ColorTextoSecundario,
                Text = "Presione 'Ejecutar Todas las Pruebas y Casos Borde' para validar todos los módulos.",
                Margin = new Padding(0, 2, 0, 8)
            };

            _dgvResultadosPruebas = new DataGridView { Dock = DockStyle.Fill };
            EstilosUI.ConfigurarGrid(_dgvResultadosPruebas);
            _dgvResultadosPruebas.Columns.Add("Estado", "Estado");
            _dgvResultadosPruebas.Columns.Add("Categoria", "Categoría");
            _dgvResultadosPruebas.Columns.Add("Prueba", "Prueba");
            _dgvResultadosPruebas.Columns.Add("Duracion", "Duración (ms)");
            _dgvResultadosPruebas.Columns.Add("Detalle", "Detalle");

            _dgvResultadosPruebas.Columns["Estado"]!.FillWeight = 45;
            _dgvResultadosPruebas.Columns["Categoria"]!.FillWeight = 95;
            _dgvResultadosPruebas.Columns["Prueba"]!.FillWeight = 145;
            _dgvResultadosPruebas.Columns["Duracion"]!.FillWeight = 60;
            _dgvResultadosPruebas.Columns["Detalle"]!.FillWeight = 210;

            layout.Controls.Add(_lblResumenPruebas, 0, 0);
            layout.Controls.Add(_dgvResultadosPruebas, 0, 1);
            grpResultados.Controls.Add(layout);
            contenedor.Controls.Add(grpResultados);

            return contenedor;
        }

        private void MostrarResultadosPruebas(string nombreEjecucion, ResultadoPruebaSistema[] resultados)
        {
            int aprobadas = 0;
            int fallidas = 0;
            double tiempoTotal = 0.0;

            _dgvResultadosPruebas.SuspendLayout();
            _dgvResultadosPruebas.Rows.Clear();

            for (int i = 0; i < resultados.Length; i++)
            {
                ResultadoPruebaSistema r = resultados[i];
                if (r.Paso)
                    aprobadas++;
                else
                    fallidas++;

                tiempoTotal += r.DuracionMs;

                int idxFila = _dgvResultadosPruebas.Rows.Add(
                    r.EstadoTexto,
                    r.Categoria,
                    r.NombrePrueba,
                    r.DuracionMs.ToString("F3"),
                    r.Detalle);

                DataGridViewCell celdaEstado = _dgvResultadosPruebas.Rows[idxFila].Cells["Estado"];
                celdaEstado.Style.Font = EstilosUI.FuenteSubtitulo;
                celdaEstado.Style.ForeColor = r.Paso ? EstilosUI.ColorSecundario : EstilosUI.ColorPeligro;

                RegistrarEventoPruebas($"[{r.EstadoTexto}] {r.NombrePrueba}: {r.Detalle}");
            }

            _dgvResultadosPruebas.ResumeLayout();

            _lblResumenPruebas.Text =
                $"Ejecución '{nombreEjecucion}' — Total: {resultados.Length} | " +
                $"Aprobadas (PASS): {aprobadas} | Fallidas (FAIL): {fallidas} | Tiempo: {tiempoTotal:F2} ms";
            _lblResumenPruebas.ForeColor = fallidas == 0 ? EstilosUI.ColorSecundario : EstilosUI.ColorPeligro;
        }

        private static void RegistrarEventoPruebas(string _)
        {
            // Bitácora visual removida; método conservado de forma segura.
        }

        #endregion
    }
}
