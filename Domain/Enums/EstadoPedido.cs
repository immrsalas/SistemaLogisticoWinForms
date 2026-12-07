namespace SistemaLogisticoWinForms.Domain.Enums
{
    /// <summary>
    /// Representa los estados posibles del ciclo de vida de un paquete o pedido.
    /// </summary>
    public enum EstadoPedido
    {
        /// <summary>
        /// El pedido ha sido recibido en el buffer de entrada.
        /// </summary>
        Recibido = 0,

        /// <summary>
        /// El pedido ha sido ingresado y almacenado en el inventario del centro.
        /// </summary>
        EnAlmacen = 1,

        /// <summary>
        /// El pedido se encuentra asignado a un vehículo en tránsito.
        /// </summary>
        EnRuta = 2,

        /// <summary>
        /// El pedido fue entregado satisfactoriamente al destinatario.
        /// </summary>
        Entregado = 3,

        /// <summary>
        /// El pedido fue cancelado antes de completarse la entrega.
        /// </summary>
        Cancelado = 4
    }
}
