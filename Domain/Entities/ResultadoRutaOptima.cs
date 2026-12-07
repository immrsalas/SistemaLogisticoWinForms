using SistemaLogisticoWinForms.Domain.Enums;

namespace SistemaLogisticoWinForms.Domain.Entities
{
    /// <summary>
    /// Encapsula el resultado completo del cálculo de ruta óptima mediante Dijkstra,
    /// incluyendo la secuencia reconstruida recursivamente y la hoja de ruta por tramos.
    /// </summary>
    public sealed class ResultadoRutaOptima
    {
        /// <summary>
        /// Identificador del nodo de origen solicitado.
        /// </summary>
        public string OrigenId { get; }

        /// <summary>
        /// Identificador del nodo de destino solicitado.
        /// </summary>
        public string DestinoId { get; }

        /// <summary>
        /// Criterio utilizado para optimizar la ruta.
        /// </summary>
        public CriterioOptimizacionRuta Criterio { get; }

        /// <summary>
        /// Indica si existe una ruta dirigida válida entre origen y destino.
        /// </summary>
        public bool RutaEncontrada { get; }

        /// <summary>
        /// Distancia total acumulada de la ruta en kilómetros.
        /// </summary>
        public double DistanciaTotalKm { get; }

        /// <summary>
        /// Tiempo total acumulado de la ruta en minutos.
        /// </summary>
        public double TiempoTotalMinutos { get; }

        /// <summary>
        /// Costo operativo total acumulado de la ruta.
        /// </summary>
        public decimal CostoTotal { get; }

        /// <summary>
        /// Secuencia ordenada de nodos desde el origen hasta el destino.
        /// </summary>
        public NodoDistribucion[] SecuenciaNodos { get; }

        /// <summary>
        /// Aristas viales que conforman cada tramo de la hoja de ruta.
        /// </summary>
        public AristaVial[] TramosRuta { get; }

        /// <summary>
        /// Mensaje descriptivo del resultado o diagnóstico (por ejemplo, destino inalcanzable).
        /// </summary>
        public string MensajeEstado { get; }

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="ResultadoRutaOptima"/>.
        /// </summary>
        public ResultadoRutaOptima(
            string origenId,
            string destinoId,
            CriterioOptimizacionRuta criterio,
            bool rutaEncontrada,
            double distanciaTotalKm,
            double tiempoTotalMinutos,
            decimal costoTotal,
            NodoDistribucion[] secuenciaNodos,
            AristaVial[] tramosRuta,
            string mensajeEstado)
        {
            OrigenId = origenId;
            DestinoId = destinoId;
            Criterio = criterio;
            RutaEncontrada = rutaEncontrada;
            DistanciaTotalKm = distanciaTotalKm;
            TiempoTotalMinutos = tiempoTotalMinutos;
            CostoTotal = costoTotal;
            SecuenciaNodos = secuenciaNodos ?? [];
            TramosRuta = tramosRuta ?? [];
            MensajeEstado = mensajeEstado;
        }
    }
}
