namespace SistemaLogisticoWinForms.Domain.Enums
{
    /// <summary>
    /// Clasifica los tipos de nodos dentro de la red de distribución logística.
    /// </summary>
    public enum TipoNodoLogistico
    {
        /// <summary>
        /// Almacén principal de recepción, consolidación y despacho.
        /// </summary>
        AlmacenCentral = 0,

        /// <summary>
        /// Centro regional o intermedio de acopio y transferencia.
        /// </summary>
        CentroAcopio = 1,

        /// <summary>
        /// Punto final de entrega al cliente destinatario.
        /// </summary>
        DomicilioEntrega = 2
    }
}
