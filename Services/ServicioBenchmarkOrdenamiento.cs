using System.Diagnostics;
using SistemaLogisticoWinForms.DataStructures;
using SistemaLogisticoWinForms.Domain.Entities;
using SistemaLogisticoWinForms.Domain.Enums;
using SistemaLogisticoWinForms.Domain.Interfaces;

namespace SistemaLogisticoWinForms.Services
{
    /// <summary>
    /// Servicio encargado de generar escenarios de prueba (Aleatorio, YaOrdenado, Inverso),
    /// ejecutar mediciones empíricas con <see cref="Stopwatch"/> y memoria administrada,
    /// y contrastar QuickSort O(n log n) frente a InsertionSort O(n²).
    /// </summary>
    public sealed class ServicioBenchmarkOrdenamiento : IBenchmarkOrdenamientoService
    {
        private const int LimiteInsertionSort = 10000;

        /// <inheritdoc />
        public ArregloDinamico<ResultadoBenchmarkOrdenamiento> HistorialResultados { get; }

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="ServicioBenchmarkOrdenamiento"/>.
        /// </summary>
        public ServicioBenchmarkOrdenamiento()
        {
            HistorialResultados = new ArregloDinamico<ResultadoBenchmarkOrdenamiento>(32);
        }

        /// <inheritdoc />
        public ResultadoBenchmarkOrdenamiento[] EjecutarBenchmark(
            int tamanoN,
            EscenarioDatosBenchmark escenario,
            CriterioOrdenamiento criterio,
            bool incluirContrasteCuadratico)
        {
            if (tamanoN <= 0)
                throw new ArgumentOutOfRangeException(nameof(tamanoN), "El tamaño del lote debe ser mayor que cero.");

            Pedido[] loteBase = GenerarLote(tamanoN, escenario, criterio);
            Pedido[] copiaQuick = ClonarArreglo(loteBase, loteBase.Length);

            ResultadoBenchmarkOrdenamiento resQuick = MedirQuickSort(copiaQuick, escenario, criterio);
            HistorialResultados.Agregar(resQuick);

            if (!incluirContrasteCuadratico)
                return [resQuick];

            int nCuadratico = Math.Min(tamanoN, LimiteInsertionSort);
            Pedido[] copiaIns = ClonarArreglo(loteBase, nCuadratico);
            string nombreAlgoritmo = tamanoN > LimiteInsertionSort
                ? $"InsertionSort O(n²) [Muestra {nCuadratico:N0}]"
                : "InsertionSort O(n²)";

            ResultadoBenchmarkOrdenamiento resIns = MedirInsertionSort(
                copiaIns,
                nombreAlgoritmo,
                escenario,
                criterio,
                tamanoN > LimiteInsertionSort ? $"OK (acotado a {nCuadratico:N0})" : null);

            HistorialResultados.Agregar(resIns);
            return [resQuick, resIns];
        }

        /// <inheritdoc />
        public ResultadoBenchmarkOrdenamiento[] EjecutarBateriaCompleta(
            CriterioOrdenamiento criterio,
            bool incluirContrasteCuadratico)
        {
            int[] tamanos = [10000, 50000, 100000];
            EscenarioDatosBenchmark[] escenarios =
            [
                EscenarioDatosBenchmark.Aleatorio,
                EscenarioDatosBenchmark.YaOrdenado,
                EscenarioDatosBenchmark.Inverso
            ];

            ArregloDinamico<ResultadoBenchmarkOrdenamiento> resultados = new(16);

            for (int t = 0; t < tamanos.Length; t++)
            {
                int n = tamanos[t];
                for (int e = 0; e < escenarios.Length; e++)
                {
                    bool correrContraste = incluirContrasteCuadratico && n == 10000;
                    ResultadoBenchmarkOrdenamiento[] parciales = EjecutarBenchmark(
                        n,
                        escenarios[e],
                        criterio,
                        correrContraste);

                    for (int p = 0; p < parciales.Length; p++)
                    {
                        resultados.Agregar(parciales[p]);
                    }
                }
            }

            ResultadoBenchmarkOrdenamiento[] salida = new ResultadoBenchmarkOrdenamiento[resultados.Cantidad];
            for (int i = 0; i < resultados.Cantidad; i++)
            {
                salida[i] = resultados[i];
            }

            return salida;
        }

        /// <inheritdoc />
        public Pedido[] OrdenarLote(
            int tamanoN,
            EscenarioDatosBenchmark escenario,
            CriterioOrdenamiento criterio,
            ArregloDinamico<Pedido>? almacenActual,
            out ResultadoBenchmarkOrdenamiento resultado)
        {
            Pedido[] datos;
            if (almacenActual is not null)
            {
                if (almacenActual.Cantidad == 0)
                    throw new InvalidOperationException("El Almacén Dinámico está vacío; registre o transfiera pedidos primero.");

                datos = new Pedido[almacenActual.Cantidad];
                for (int i = 0; i < almacenActual.Cantidad; i++)
                {
                    datos[i] = almacenActual[i];
                }
            }
            else
            {
                datos = GenerarLote(tamanoN, escenario, criterio);
            }

            resultado = MedirQuickSort(datos, escenario, criterio);
            HistorialResultados.Agregar(resultado);
            return datos;
        }

        /// <inheritdoc />
        public void LimpiarHistorial() => HistorialResultados.Limpiar();

        private static ResultadoBenchmarkOrdenamiento MedirQuickSort(
            Pedido[] datos,
            EscenarioDatosBenchmark escenario,
            CriterioOrdenamiento criterio)
        {
            long memAntes = GC.GetTotalMemory(false);
            Stopwatch sw = Stopwatch.StartNew();

            EstadisticasOrdenamiento stats = OrdenamientoLogistico.QuickSort(datos, criterio);

            sw.Stop();
            long memDespues = GC.GetTotalMemory(false);

            bool verificado = OrdenamientoLogistico.EstaOrdenado(datos, criterio);
            long deltaMem = Math.Max(0, memDespues - memAntes);

            return new ResultadoBenchmarkOrdenamiento(
                "QuickSort (Mediana de 3)",
                datos.Length,
                escenario,
                criterio,
                sw.Elapsed.TotalMilliseconds,
                stats.Comparaciones,
                stats.Intercambios,
                deltaMem,
                verificado,
                verificado ? "OK (Orden verificado)" : "ERROR de orden");
        }

        private static ResultadoBenchmarkOrdenamiento MedirInsertionSort(
            Pedido[] datos,
            string nombreAlgoritmo,
            EscenarioDatosBenchmark escenario,
            CriterioOrdenamiento criterio,
            string? estadoPersonalizado)
        {
            long memAntes = GC.GetTotalMemory(false);
            Stopwatch sw = Stopwatch.StartNew();

            EstadisticasOrdenamiento stats = OrdenamientoLogistico.InsertionSort(datos, criterio);

            sw.Stop();
            long memDespues = GC.GetTotalMemory(false);

            bool verificado = OrdenamientoLogistico.EstaOrdenado(datos, criterio);
            long deltaMem = Math.Max(0, memDespues - memAntes);
            string estado = estadoPersonalizado ?? (verificado ? "OK (Orden verificado)" : "ERROR de orden");

            return new ResultadoBenchmarkOrdenamiento(
                nombreAlgoritmo,
                datos.Length,
                escenario,
                criterio,
                sw.Elapsed.TotalMilliseconds,
                stats.Comparaciones,
                stats.Intercambios,
                deltaMem,
                verificado,
                estado);
        }

        private static Pedido[] GenerarLote(
            int cantidad,
            EscenarioDatosBenchmark escenario,
            CriterioOrdenamiento criterio)
        {
            Pedido[] lote = new Pedido[cantidad];
            Random rng = new(42026);

            for (int i = 0; i < cantidad; i++)
            {
                int idNum = i + 1;
                string cp = $"{44000 + rng.Next(0, 999):D5}";
                Cliente cliente = new(
                    $"CLI-B{idNum:D6}",
                    $"Cliente Bench {idNum}",
                    $"Calle {idNum}",
                    "555-0000",
                    cp);

                TipoPrioridad prioridad = rng.Next(0, 4) == 0 ? TipoPrioridad.Express : TipoPrioridad.Estandar;
                double peso = Math.Round(0.5 + rng.NextDouble() * 99.5, 2);

                Paquete paquete = new(
                    $"GUIA-B{idNum:D6}",
                    "Carga Benchmark",
                    peso,
                    cp,
                    prioridad);

                lote[i] = new Pedido($"PED-B{idNum:D6}", cliente, paquete, "ALM-CENTRAL", $"DOM-{idNum:D6}");
            }

            if (escenario == EscenarioDatosBenchmark.YaOrdenado || escenario == EscenarioDatosBenchmark.Inverso)
            {
                OrdenamientoLogistico.QuickSort(lote, criterio);

                if (escenario == EscenarioDatosBenchmark.Inverso)
                {
                    int izq = 0;
                    int der = lote.Length - 1;
                    while (izq < der)
                    {
                        Pedido tmp = lote[izq];
                        lote[izq] = lote[der];
                        lote[der] = tmp;
                        izq++;
                        der--;
                    }
                }
            }

            return lote;
        }

        private static Pedido[] ClonarArreglo(Pedido[] origen, int cantidad)
        {
            Pedido[] copia = new Pedido[cantidad];
            for (int i = 0; i < cantidad; i++)
            {
                copia[i] = origen[i];
            }

            return copia;
        }
    }
}
