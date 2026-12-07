using SistemaLogisticoWinForms.DataStructures;
using SistemaLogisticoWinForms.Domain.Entities;
using SistemaLogisticoWinForms.Domain.Enums;

namespace SistemaLogisticoWinForms.Domain.Interfaces
{
    /// <summary>
    /// Define el contrato del servicio de ruteo óptimo sobre el grafo logístico.
    /// </summary>
    public interface IRuteoService
    {
        /// <summary>
        /// Grafo dirigido ponderado que modela la red de distribución.
        /// </summary>
        GrafoLogistico Grafo { get; }

        /// <summary>
        /// Calcula la ruta óptima desde <paramref name="origenId"/> hasta <paramref name="destinoId"/>
        /// mediante el algoritmo de Dijkstra y reconstrucción recursiva.
        /// </summary>
        /// <param name="origenId">Identificador del nodo de origen.</param>
        /// <param name="destinoId">Identificador del nodo de destino.</param>
        /// <param name="criterio">Criterio de optimización.</param>
        /// <returns>Resultado detallado de la ruta óptima.</returns>
        ResultadoRutaOptima CalcularRutaOptima(
            string origenId,
            string destinoId,
            CriterioOptimizacionRuta criterio);

        /// <summary>
        /// Restablece la red logística a su topología inicial precargada.
        /// </summary>
        void CargarRedInicial();
    }
}
