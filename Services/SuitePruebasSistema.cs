using System.Diagnostics;
using SistemaLogisticoWinForms.DataStructures;
using SistemaLogisticoWinForms.Domain.Entities;
using SistemaLogisticoWinForms.Domain.Enums;

namespace SistemaLogisticoWinForms.Services
{
    /// <summary>
    /// Suite verificable de pruebas unitarias y de integración para validar el dominio,
    /// las estructuras de datos implementadas desde cero y los casos borde críticos.
    /// </summary>
    public sealed class SuitePruebasSistema
    {
        /// <summary>
        /// Ejecuta toda la batería de pruebas del sistema y devuelve los resultados estructurados.
        /// </summary>
        /// <returns>Arreglo de resultados de prueba.</returns>
        public ResultadoPruebaSistema[] EjecutarTodas()
        {
            ArregloDinamico<ResultadoPruebaSistema> resultados = new(16);

            AgregarResultados(resultados, ProbarValidacionesEntidadesDominio());
            AgregarResultados(resultados, ProbarDesbordamientoYSubdesbordamientoBuffer());
            AgregarResultados(resultados, ProbarArregloDinamicoCrecimientoYEliminacion());
            AgregarResultados(resultados, ProbarPilaYColaPrioridadVaciasYOrden());
            AgregarResultados(resultados, ProbarExcesoCapacidadVehiculoYUndo());
            AgregarResultados(resultados, ProbarTablaHashDuplicadosEInexistentes());
            AgregarResultados(resultados, ProbarGrafoYRutaInalcanzableOInexistente());
            AgregarResultados(resultados, ProbarQuickSortCasosBordeYOrden());

            ResultadoPruebaSistema[] salida = new ResultadoPruebaSistema[resultados.Cantidad];
            for (int i = 0; i < resultados.Cantidad; i++)
            {
                salida[i] = resultados[i];
            }

            return salida;
        }

        /// <summary>
        /// Valida excepciones defensivas en entidades del dominio (cadenas vacías, pesos <= 0, valores negativos).
        /// </summary>
        public ResultadoPruebaSistema[] ProbarValidacionesEntidadesDominio()
        {
            return
            [
                EjecutarCaso("Entidades: Rechazar nombre vacío en Cliente", "Dominio y Entidades", () =>
                {
                    bool lanzo = CapturarExcepcion<ArgumentException>(() =>
                        _ = new Cliente("CLI-1", "   ", "Dir 1", "555", "44100"));
                    return (lanzo, lanzo
                        ? "ArgumentException lanzada correctamente ante nombre vacío."
                        : "No se lanzó ArgumentException.");
                }),
                EjecutarCaso("Entidades: Rechazar peso <= 0 en Paquete", "Dominio y Entidades", () =>
                {
                    bool lanzo = CapturarExcepcion<ArgumentOutOfRangeException>(() =>
                        _ = new Paquete("G-1", "Caja", 0.0, "44100", TipoPrioridad.Estandar));
                    return (lanzo, lanzo
                        ? "ArgumentOutOfRangeException lanzada correctamente ante peso 0."
                        : "No se lanzó ArgumentOutOfRangeException.");
                }),
                EjecutarCaso("Entidades: Rechazar arista con distancia/costo negativo", "Dominio y Entidades", () =>
                {
                    bool lanzoDist = CapturarExcepcion<ArgumentOutOfRangeException>(() =>
                        _ = new AristaVial("A", "B", -5.0, 10.0, 10m));
                    bool lanzoCosto = CapturarExcepcion<ArgumentOutOfRangeException>(() =>
                        _ = new AristaVial("A", "B", 5.0, 10.0, -1m));
                    bool ok = lanzoDist && lanzoCosto;
                    return (ok, ok
                        ? "Validaciones de distancia y costo no negativos verificadas."
                        : "Faltó validar distancia o costo negativo.");
                })
            ];
        }

        /// <summary>
        /// Valida desbordamiento (OverflowException), subdesbordamiento (InvalidOperationException)
        /// y comportamiento circular en <see cref="BufferEstatico{T}"/>.
        /// </summary>
        public ResultadoPruebaSistema[] ProbarDesbordamientoYSubdesbordamientoBuffer()
        {
            return
            [
                EjecutarCaso("BufferEstático: OverflowException al superar capacidad", "BufferEstático", () =>
                {
                    BufferEstatico<string> buf = new(2);
                    buf.Encolar("A");
                    buf.Encolar("B");
                    bool lanzo = CapturarExcepcion<OverflowException>(() => buf.Encolar("C"));
                    bool ok = lanzo && buf.EstaLleno && buf.DesbordamientosDetectados == 1;
                    return (ok, ok
                        ? "OverflowException capturada; contador de desbordamientos = 1."
                        : "No se controló correctamente el desbordamiento del buffer.");
                }),
                EjecutarCaso("BufferEstático: InvalidOperationException en buffer vacío y wrap-around", "BufferEstático", () =>
                {
                    BufferEstatico<string> buf = new(2);
                    bool lanzoVacio = CapturarExcepcion<InvalidOperationException>(() => _ = buf.Desencolar());
                    buf.Encolar("X");
                    string primero = buf.Desencolar();
                    buf.Encolar("Y");
                    buf.Encolar("Z");
                    bool ok = lanzoVacio && primero == "X" && buf.ObtenerEn(0) == "Y" && buf.ObtenerEn(1) == "Z";
                    return (ok, ok
                        ? "Subdesbordamiento controlado y punteros circulares verificados."
                        : "Fallo en subdesbordamiento o índice circular.");
                })
            ];
        }

        /// <summary>
        /// Valida crecimiento manual controlado, inserción, eliminación y validación de índices en <see cref="ArregloDinamico{T}"/>.
        /// </summary>
        public ResultadoPruebaSistema[] ProbarArregloDinamicoCrecimientoYEliminacion()
        {
            return
            [
                EjecutarCaso("ArregloDinámico: Redimensionamiento manual 2x y eliminación O(n)", "ArregloDinámico", () =>
                {
                    ArregloDinamico<int> arr = new(2);
                    arr.Agregar(10);
                    arr.Agregar(20);
                    arr.Agregar(30); // debe redimensionar a 4
                    int eliminado = arr.EliminarEn(1); // elimina 20
                    bool lanzoFueraRango = CapturarExcepcion<ArgumentOutOfRangeException>(() => _ = arr[5]);
                    bool ok = arr.Capacidad == 4 && arr.TotalRedimensionamientos == 1 &&
                              eliminado == 20 && arr.Cantidad == 2 && arr[1] == 30 && lanzoFueraRango;
                    return (ok, ok
                        ? "Crecimiento 2x, desplazamiento al eliminar e índice fuera de rango verificados."
                        : "Error en redimensionamiento o eliminación.");
                })
            ];
        }

        /// <summary>
        /// Valida orden Express/Estándar + FIFO en <see cref="ColaPrioridad{T}"/> y LIFO + excepciones en <see cref="Pila{T}"/>.
        /// </summary>
        public ResultadoPruebaSistema[] ProbarPilaYColaPrioridadVaciasYOrden()
        {
            return
            [
                EjecutarCaso("ColaPrioridad: Express antes que Estándar, FIFO en empate y excepción vacía", "ColaPrioridad y Pila", () =>
                {
                    ColaPrioridad<string> cola = new();
                    bool lanzoVacia = CapturarExcepcion<InvalidOperationException>(() => _ = cola.Desencolar());
                    cola.Encolar("STD-1", 2);
                    cola.Encolar("EXP-1", 1);
                    cola.Encolar("STD-2", 2);
                    cola.Encolar("EXP-2", 1);

                    bool ordenOk = cola.Desencolar() == "EXP-1" &&
                                   cola.Desencolar() == "EXP-2" &&
                                   cola.Desencolar() == "STD-1" &&
                                   cola.Desencolar() == "STD-2" &&
                                   cola.EstaVacia;
                    bool ok = lanzoVacia && ordenOk;
                    return (ok, ok
                        ? "Orden Min-Heap Express -> Estándar con desempate FIFO y excepción vacía verificados."
                        : "Fallo en orden de prioridad o excepción de cola vacía.");
                }),
                EjecutarCaso("Pila: Pop/Peek en pila vacía y orden LIFO", "ColaPrioridad y Pila", () =>
                {
                    Pila<string> pila = new();
                    bool lanzoPop = CapturarExcepcion<InvalidOperationException>(() => _ = pila.Pop());
                    bool lanzoPeek = CapturarExcepcion<InvalidOperationException>(() => _ = pila.Peek());
                    pila.Push("OP-1");
                    pila.Push("OP-2");
                    bool ok = lanzoPop && lanzoPeek && pila.Peek() == "OP-2" && pila.Pop() == "OP-2" && pila.Pop() == "OP-1" && pila.EstaVacia;
                    return (ok, ok
                        ? "Excepciones Pop/Peek en pila vacía y orden LIFO verificados."
                        : "Fallo en operaciones de Pila.");
                })
            ];
        }

        /// <summary>
        /// Valida control de sobrepeso en <see cref="Vehiculo"/> y reversión Undo en <see cref="ServicioDespacho"/>.
        /// </summary>
        public ResultadoPruebaSistema[] ProbarExcesoCapacidadVehiculoYUndo()
        {
            return
            [
                EjecutarCaso("Despacho/Flota: Rechazo por sobrepeso sin perder pedido y Undo completo", "ServicioDespacho", () =>
                {
                    ArregloDinamico<Pedido> almacen = new(4);
                    Pedido pesado = CrearPedidoPrueba("PED-T1", "GUIA-T1", 30.0, TipoPrioridad.Express);
                    Pedido ligero = CrearPedidoPrueba("PED-T2", "GUIA-T2", 10.0, TipoPrioridad.Estandar);
                    pesado.Paquete.CambiarEstado(EstadoPedido.EnAlmacen);
                    ligero.Paquete.CambiarEstado(EstadoPedido.EnAlmacen);
                    almacen.Agregar(pesado);
                    almacen.Agregar(ligero);

                    ServicioDespacho despacho = new();
                    despacho.ImportarDesdeAlmacen(almacen);

                    // VEH-01 tiene capacidad 25 kg -> debe rechazar 30 kg sin sacar PED-T1 de la cola
                    bool lanzoSobrepeso = CapturarExcepcion<InvalidOperationException>(() =>
                        _ = despacho.DespacharSiguienteAVehiculo("VEH-01"));

                    // Despachar PED-T1 a VEH-02 (100 kg): queda Cargado en patio, luego Salir a Ruta y Undo
                    Pedido desp = despacho.DespacharSiguienteAVehiculo("VEH-02");
                    bool cargadoEnPatio = desp.Paquete.Estado == EstadoPedido.Cargado &&
                                          despacho.Flota[1].CargaActualKg == 30.0 &&
                                          despacho.Flota[1].Disponible;

                    int enRutaCount = despacho.CerrarCargaYSalirARuta("VEH-02");
                    bool salioARuta = enRutaCount == 1 &&
                                      desp.Paquete.Estado == EstadoPedido.EnRuta &&
                                      !despacho.Flota[1].Disponible;

                    // Undo 1: revierte salida a ruta -> Cargado en patio
                    RegistroAuditoria undoRuta = despacho.RevertirUltimaAccion(almacen);
                    bool undoRutaOk = undoRuta.IdPedido == "PED-T1" &&
                                      desp.Paquete.Estado == EstadoPedido.Cargado &&
                                      despacho.Flota[1].Disponible;

                    // Undo 2: revierte carga -> EnAlmacen, 0 kg y reencolado
                    RegistroAuditoria revertido = despacho.RevertirUltimaAccion(almacen);
                    bool undoCargaOk = revertido.IdPedido == "PED-T1" &&
                                       desp.Paquete.Estado == EstadoPedido.EnAlmacen &&
                                       despacho.Flota[1].CargaActualKg == 0.0 &&
                                       despacho.ColaDespacho.Cantidad == 2;

                    despacho.ReiniciarFlota();
                    bool flotaLimpia = despacho.Flota[1].CargaActualKg == 0.0 && despacho.Flota[1].Disponible;

                    bool ok = lanzoSobrepeso && cargadoEnPatio && salioARuta && undoRutaOk && undoCargaOk && flotaLimpia;
                    return (ok, ok
                        ? "Sobrepeso rechazado, carga en patio, salida a ruta, doble Undo y reinicio de flota verificados."
                        : "Fallo en validación de capacidad, salida a ruta o reversión Undo.");
                })
            ];
        }

        /// <summary>
        /// Valida normalización de guía, duplicados, rehash y búsqueda/eliminación inexistente en <see cref="TablaHashPaquetes"/>.
        /// </summary>
        public ResultadoPruebaSistema[] ProbarTablaHashDuplicadosEInexistentes()
        {
            return
            [
                EjecutarCaso("TablaHash: Normalización, guía duplicada y guía inexistente", "TablaHashPaquetes", () =>
                {
                    TablaHashPaquetes hash = new(capacidadInicial: 5);
                    Pedido p1 = CrearPedidoPrueba("PED-H1", "guia-001", 2.0, TipoPrioridad.Express);
                    hash.Insertar(p1);

                    Pedido? encontrado = hash.Buscar("  GUIA-001 ");
                    bool lanzoDuplicado = CapturarExcepcion<InvalidOperationException>(() =>
                        hash.Insertar(CrearPedidoPrueba("PED-H2", "GUIA-001", 3.0, TipoPrioridad.Estandar)));
                    Pedido? noExiste = hash.Buscar("GUIA-INEXISTENTE");
                    bool eliminoNoExiste = hash.Eliminar("GUIA-INEXISTENTE");

                    bool ok = encontrado == p1 && lanzoDuplicado && noExiste is null && !eliminoNoExiste;
                    return (ok, ok
                        ? "Normalización, rechazo de duplicado y búsqueda/eliminación inexistente verificados."
                        : "Fallo en validaciones de TablaHashPaquetes.");
                })
            ];
        }

        /// <summary>
        /// Valida casos borde de <see cref="GrafoLogistico"/> y <see cref="ServicioRuteoDijkstra"/>
        /// (destino aislado, origen=destino, nodo inexistente, grafo vacío).
        /// </summary>
        public ResultadoPruebaSistema[] ProbarGrafoYRutaInalcanzableOInexistente()
        {
            return
            [
                EjecutarCaso("Dijkstra: Nodo aislado inalcanzable y origen == destino", "GrafoLogistico y Dijkstra", () =>
                {
                    ServicioRuteoDijkstra ruteo = new();
                    ResultadoRutaOptima aislado = ruteo.CalcularRutaOptima("ALM-CENTRAL", "DOM-AISLADO", CriterioOptimizacionRuta.DistanciaKm);
                    ResultadoRutaOptima mismo = ruteo.CalcularRutaOptima("ALM-CENTRAL", "ALM-CENTRAL", CriterioOptimizacionRuta.TiempoMinutos);

                    bool ok = !aislado.RutaEncontrada &&
                              mismo.RutaEncontrada &&
                              mismo.TramosRuta.Length == 0 &&
                              mismo.SecuenciaNodos.Length == 1;
                    return (ok, ok
                        ? "Destino aislado reportado inalcanzable y origen==destino resuelto con 0 tramos."
                        : "Fallo en caso borde de ruta aislada o reflexiva.");
                }),
                EjecutarCaso("Grafo/Dijkstra: Nodo inexistente y grafo vacío", "GrafoLogistico y Dijkstra", () =>
                {
                    ServicioRuteoDijkstra ruteo = new();
                    bool lanzoNodo = CapturarExcepcion<KeyNotFoundException>(() =>
                        _ = ruteo.CalcularRutaOptima("ALM-CENTRAL", "NO-EXISTE", CriterioOptimizacionRuta.Costo));

                    ruteo.Grafo.Limpiar();
                    bool lanzoVacio = CapturarExcepcion<InvalidOperationException>(() =>
                        _ = ruteo.CalcularRutaOptima("A", "B", CriterioOptimizacionRuta.DistanciaKm));

                    bool ok = lanzoNodo && lanzoVacio;
                    return (ok, ok
                        ? "KeyNotFoundException para nodo inexistente e InvalidOperationException para grafo vacío verificados."
                        : "Faltó lanzar excepción en nodo inexistente o grafo vacío.");
                })
            ];
        }

        /// <summary>
        /// Valida casos borde de <see cref="OrdenamientoLogistico.QuickSort"/> (nulo, 0 elementos, 1 elemento, Express primero).
        /// </summary>
        public ResultadoPruebaSistema[] ProbarQuickSortCasosBordeYOrden()
        {
            return
            [
                EjecutarCaso("QuickSort: Arreglo vacío, 1 elemento y nulo", "Ordenamiento QuickSort", () =>
                {
                    bool lanzoNulo = CapturarExcepcion<ArgumentNullException>(() =>
                        OrdenamientoLogistico.QuickSort(null!, CriterioOrdenamiento.PesoAscendente));

                    Pedido[] vacio = [];
                    EstadisticasOrdenamiento statsVacio = OrdenamientoLogistico.QuickSort(vacio, CriterioOrdenamiento.PesoAscendente);

                    Pedido[] uno = [CrearPedidoPrueba("PED-Q1", "GUIA-Q1", 5.0, TipoPrioridad.Express)];
                    EstadisticasOrdenamiento statsUno = OrdenamientoLogistico.QuickSort(uno, CriterioOrdenamiento.PesoAscendente);

                    bool ok = lanzoNulo &&
                              statsVacio.Comparaciones == 0 &&
                              statsUno.Comparaciones == 0 &&
                              OrdenamientoLogistico.EstaOrdenado(uno, CriterioOrdenamiento.PesoAscendente);
                    return (ok, ok
                        ? "Casos borde (nulo, 0 y 1 elemento) manejados sin errores."
                        : "Fallo en casos borde de QuickSort.");
                }),
                EjecutarCaso("QuickSort: Prioridad Express primero y verificación de orden", "Ordenamiento QuickSort", () =>
                {
                    Pedido[] datos =
                    [
                        CrearPedidoPrueba("PED-003", "G-3", 4.0, TipoPrioridad.Estandar),
                        CrearPedidoPrueba("PED-001", "G-1", 8.0, TipoPrioridad.Express),
                        CrearPedidoPrueba("PED-002", "G-2", 2.0, TipoPrioridad.Express)
                    ];

                    OrdenamientoLogistico.QuickSort(datos, CriterioOrdenamiento.PrioridadExpressPrimero);
                    bool ok = OrdenamientoLogistico.EstaOrdenado(datos, CriterioOrdenamiento.PrioridadExpressPrimero) &&
                              datos[0].Paquete.Prioridad == TipoPrioridad.Express &&
                              datos[1].Paquete.Prioridad == TipoPrioridad.Express &&
                              datos[2].Paquete.Prioridad == TipoPrioridad.Estandar;
                    return (ok, ok
                        ? "QuickSort ordenó correctamente Express antes que Estándar."
                        : "Orden incorrecto en QuickSort por prioridad.");
                })
            ];
        }

        private static ResultadoPruebaSistema EjecutarCaso(
            string nombre,
            string categoria,
            Func<(bool Paso, string Detalle)> accion)
        {
            Stopwatch sw = Stopwatch.StartNew();
            try
            {
                (bool paso, string detalle) = accion();
                sw.Stop();
                return new ResultadoPruebaSistema(nombre, categoria, paso, detalle, sw.Elapsed.TotalMilliseconds);
            }
            catch (Exception ex)
            {
                sw.Stop();
                return new ResultadoPruebaSistema(
                    nombre,
                    categoria,
                    false,
                    $"Excepción no esperada ({ex.GetType().Name}): {ex.Message}",
                    sw.Elapsed.TotalMilliseconds);
            }
        }

        private static bool CapturarExcepcion<TException>(Action accion) where TException : Exception
        {
            try
            {
                accion();
                return false;
            }
            catch (TException)
            {
                return true;
            }
        }

        private static void AgregarResultados(
            ArregloDinamico<ResultadoPruebaSistema> destino,
            ResultadoPruebaSistema[] origen)
        {
            for (int i = 0; i < origen.Length; i++)
            {
                destino.Agregar(origen[i]);
            }
        }

        private static Pedido CrearPedidoPrueba(
            string idPedido,
            string guia,
            double pesoKg,
            TipoPrioridad prioridad)
        {
            Cliente c = new($"CLI-{idPedido}", $"Cliente {idPedido}", "Dir Prueba", "555-0001", "44100");
            Paquete p = new(guia, "Paquete Prueba", pesoKg, "44100", prioridad);
            return new Pedido(idPedido, c, p, "ALM-CENTRAL", "DOM-001");
        }
    }
}
