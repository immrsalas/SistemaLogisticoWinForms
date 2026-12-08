namespace SistemaLogisticoWinForms.Domain.Enums
{
    /// <summary>
    /// Define los criterios disponibles para ordenar colecciones de pedidos y paquetes.
    /// </summary>
    public enum CriterioOrdenamiento
    {
        /// <summary>
        /// Ordena por peso en kilogramos de menor a mayor.
        /// </summary>
        PesoAscendente = 0,

        /// <summary>
        /// Ordena por peso en kilogramos de mayor a menor.
        /// </summary>
        PesoDescendente = 1,

        /// <summary>
        /// Ordena ubicando primero los envíos Express y luego Estándar,
        /// desempatando por identificador de pedido.
        /// </summary>
        PrioridadExpressPrimero = 2,

        /// <summary>
        /// Ordena alfabéticamente por número de guía.
        /// </summary>
        NumeroGuia = 3,

        /// <summary>
        /// Ordena por código postal de destino ascendente.
        /// </summary>
        CodigoPostalDestino = 4
    }
}
