using SistemaLogisticoWinForms.DataStructures;
using SistemaLogisticoWinForms.Domain.Entities;
using SistemaLogisticoWinForms.Domain.Enums;

namespace SistemaLogisticoWinForms.Domain.Interfaces
{
    /// <summary>
    /// Define el contrato del servicio de ordenamiento y benchmarking empírico
    /// sobre lotes de pedidos y paquetes.
    /// </summary>
    public interface IBenchmarkOrdenamientoService
    {
        /// <summary>
        /// Historial acumulado de resultados de benchmark ejecutados.
        /// </summary>
        ArregloDinamico<ResultadoBenchmarkOrdenamiento> HistorialResultados { get; }

        /// <summary>
        /// Ejecuta una corrida de benchmark con QuickSort (y opcionalmente InsertionSort O(n²) de contraste)
        /// para el tamaño, escenario y criterio especificados.
        /// </summary>
        ResultadoBenchmarkOrdenamiento[] EjecutarBenchmark(
            int tamanoN,
            EscenarioDatosBenchmark escenario,
            CriterioOrdenamiento criterio,
            bool incluirContrasteCuadratico);

        /// <summary>
        /// Ejecuta la batería completa de benchmarks para 10,000, 50,000 y 100,000 registros
        /// en los escenarios Aleatorio, YaOrdenado e Inverso.
        /// </summary>
        ResultadoBenchmarkOrdenamiento[] EjecutarBateriaCompleta(
            CriterioOrdenamiento criterio,
            bool incluirContrasteCuadratico);

        /// <summary>
        /// Ordena un lote (sintético o proveniente del almacén dinámico) y retorna el arreglo ordenado
        /// junto con las métricas de la ejecución.
        /// </summary>
        Pedido[] OrdenarLote(
            int tamanoN,
            EscenarioDatosBenchmark escenario,
            CriterioOrdenamiento criterio,
            ArregloDinamico<Pedido>? almacenActual,
            out ResultadoBenchmarkOrdenamiento resultado);

        /// <summary>
        /// Limpia el historial acumulado de resultados de benchmark.
        /// </summary>
        void LimpiarHistorial();
    }
}
