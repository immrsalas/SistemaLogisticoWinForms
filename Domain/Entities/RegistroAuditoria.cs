using SistemaLogisticoWinForms.Domain.Enums;

namespace SistemaLogisticoWinForms.Domain.Entities
{
    /// <summary>
    /// Representa un registro transaccional inmutable almacenado en la pila de auditoría
    /// para trazabilidad de operaciones y reversión (Undo).
    /// </summary>
    public sealed class RegistroAuditoria
    {
        /// <summary>
        /// Identificador único de la operación auditada.
        /// </summary>
        public string IdOperacion { get; }

        /// <summary>
        /// Fecha y hora exacta en que se ejecutó la operación.
        /// </summary>
        public DateTime FechaHora { get; }

        /// <summary>
        /// Identificador del pedido afectado.
        /// </summary>
        public string IdPedido { get; }

        /// <summary>
        /// Número de guía del paquete afectado.
        /// </summary>
        public string NumeroGuia { get; }

        /// <summary>
        /// Estado del paquete previo a la operación.
        /// </summary>
        public EstadoPedido EstadoAnterior { get; }

        /// <summary>
        /// Estado del paquete posterior a la operación.
        /// </summary>
        public EstadoPedido EstadoNuevo { get; }

        /// <summary>
        /// Descripción legible de la acción ejecutada.
        /// </summary>
        public string DescripcionAccion { get; }

        /// <summary>
        /// Identificador del vehículo asignado, si la operación involucró despacho de carga.
        /// </summary>
        public string? IdVehiculoAsignado { get; }

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="RegistroAuditoria"/>.
        /// </summary>
        public RegistroAuditoria(
            string idOperacion,
            string idPedido,
            string numeroGuia,
            EstadoPedido estadoAnterior,
            EstadoPedido estadoNuevo,
            string descripcionAccion,
            string? idVehiculoAsignado = null)
        {
            if (string.IsNullOrWhiteSpace(idOperacion))
                throw new ArgumentException("El identificador de operación es obligatorio.", nameof(idOperacion));
            if (string.IsNullOrWhiteSpace(idPedido))
                throw new ArgumentException("El identificador de pedido es obligatorio.", nameof(idPedido));
            if (string.IsNullOrWhiteSpace(numeroGuia))
                throw new ArgumentException("El número de guía es obligatorio.", nameof(numeroGuia));
            if (string.IsNullOrWhiteSpace(descripcionAccion))
                throw new ArgumentException("La descripción de la acción es obligatoria.", nameof(descripcionAccion));

            IdOperacion = idOperacion.Trim().ToUpperInvariant();
            FechaHora = DateTime.Now;
            IdPedido = idPedido.Trim().ToUpperInvariant();
            NumeroGuia = numeroGuia.Trim().ToUpperInvariant();
            EstadoAnterior = estadoAnterior;
            EstadoNuevo = estadoNuevo;
            DescripcionAccion = descripcionAccion.Trim();
            IdVehiculoAsignado = string.IsNullOrWhiteSpace(idVehiculoAsignado)
                ? null
                : idVehiculoAsignado.Trim().ToUpperInvariant();
        }

        /// <inheritdoc />
        public override string ToString() =>
            $"{IdOperacion} | {FechaHora:HH:mm:ss} | {IdPedido} ({EstadoAnterior} -> {EstadoNuevo}) | {DescripcionAccion}";
    }
}
