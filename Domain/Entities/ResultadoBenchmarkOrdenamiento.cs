using SistemaLogisticoWinForms.Domain.Enums;

namespace SistemaLogisticoWinForms.Domain.Entities
{
    /// <summary>
    /// Encapsula las métricas empíricas obtenidas al ejecutar un algoritmo de ordenamiento
    /// sobre un lote determinado de pedidos.
    /// </summary>
    public sealed class ResultadoBenchmarkOrdenamiento
    {
        /// <summary>
        /// Nombre del algoritmo evaluado.
        /// </summary>
        public string Algoritmo { get; }

        /// <summary>
        /// Cantidad de registros ordenados (N).
        /// </summary>
        public int TamanoN { get; }

        /// <summary>
        /// Escenario de distribución inicial de los datos.
        /// </summary>
        public EscenarioDatosBenchmark Escenario { get; }

        /// <summary>
        /// Criterio de ordenamiento aplicado.
        /// </summary>
        public CriterioOrdenamiento Criterio { get; }

        /// <summary>
        /// Tiempo total de ejecución del algoritmo en milisegundos.
        /// </summary>
        public double TiempoMs { get; }

        /// <summary>
        /// Cantidad total de comparaciones entre elementos ejecutadas.
        /// </summary>
        public long Comparaciones { get; }

        /// <summary>
        /// Cantidad total de intercambios o desplazamientos ejecutados.
        /// </summary>
        public long Intercambios { get; }

        /// <summary>
        /// Variación aproximada de memoria administrada medida durante la prueba (en bytes).
        /// </summary>
        public long MemoriaAproximadaBytes { get; }

        /// <summary>
        /// Indica si la verificación posterior confirmó que el arreglo quedó correctamente ordenado.
        /// </summary>
        public bool OrdenVerificado { get; }

        /// <summary>
        /// Mensaje de estado del resultado.
        /// </summary>
        public string Estado { get; }

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="ResultadoBenchmarkOrdenamiento"/>.
        /// </summary>
        public ResultadoBenchmarkOrdenamiento(
            string algoritmo,
            int tamanoN,
            EscenarioDatosBenchmark escenario,
            CriterioOrdenamiento criterio,
            double tiempoMs,
            long comparaciones,
            long intercambios,
            long memoriaAproximadaBytes,
            bool ordenVerificado,
            string estado)
        {
            Algoritmo = algoritmo;
            TamanoN = tamanoN;
            Escenario = escenario;
            Criterio = criterio;
            TiempoMs = tiempoMs;
            Comparaciones = comparaciones;
            Intercambios = intercambios;
            MemoriaAproximadaBytes = memoriaAproximadaBytes;
            OrdenVerificado = ordenVerificado;
            Estado = estado;
        }
    }
}
