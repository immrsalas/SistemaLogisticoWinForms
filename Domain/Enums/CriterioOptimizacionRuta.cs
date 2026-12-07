namespace SistemaLogisticoWinForms.Domain.Enums
{
    /// <summary>
    /// Define la métrica de ponderación empleada por el algoritmo de Dijkstra
    /// para calcular la ruta óptima en la red logística.
    /// </summary>
    public enum CriterioOptimizacionRuta
    {
        /// <summary>
        /// Minimiza la distancia total recorrida en kilómetros.
        /// </summary>
        DistanciaKm = 0,

        /// <summary>
        /// Minimiza el tiempo total estimado de recorrido en minutos.
        /// </summary>
        TiempoMinutos = 1,

        /// <summary>
        /// Minimiza el costo operativo total de los tramos viales.
        /// </summary>
        Costo = 2
    }
}
