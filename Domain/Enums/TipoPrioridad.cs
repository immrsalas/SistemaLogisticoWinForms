namespace SistemaLogisticoWinForms.Domain.Enums
{
    /// <summary>
    /// Define el nivel de prioridad de atención y despacho de un paquete.
    /// </summary>
    public enum TipoPrioridad
    {
        /// <summary>
        /// Envío estándar con tiempo de entrega regular.
        /// </summary>
        Estandar = 0,

        /// <summary>
        /// Envío urgente con prioridad alta en cola de despacho y ruteo.
        /// </summary>
        Express = 1
    }
}
