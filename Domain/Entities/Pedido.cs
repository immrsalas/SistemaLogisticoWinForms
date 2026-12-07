namespace SistemaLogisticoWinForms.Domain.Entities
{
    /// <summary>
    /// Representa una orden de envío que vincula un cliente, un paquete y los nodos de origen y destino.
    /// </summary>
    public sealed class Pedido
    {
        /// <summary>
        /// Identificador único del pedido.
        /// </summary>
        public string IdPedido { get; }

        /// <summary>
        /// Cliente asociado al pedido.
        /// </summary>
        public Cliente Cliente { get; }

        /// <summary>
        /// Paquete físico incluido en el pedido.
        /// </summary>
        public Paquete Paquete { get; }

        /// <summary>
        /// Identificador del nodo logístico de origen.
        /// </summary>
        public string NodoOrigenId { get; private set; }

        /// <summary>
        /// Identificador del nodo logístico de destino.
        /// </summary>
        public string NodoDestinoId { get; private set; }

        /// <summary>
        /// Fecha y hora de creación del pedido.
        /// </summary>
        public DateTime FechaCreacion { get; }

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="Pedido"/>.
        /// </summary>
        /// <param name="idPedido">Identificador único del pedido.</param>
        /// <param name="cliente">Cliente solicitante.</param>
        /// <param name="paquete">Paquete a enviar.</param>
        /// <param name="nodoOrigenId">Identificador del nodo de origen.</param>
        /// <param name="nodoDestinoId">Identificador del nodo de destino.</param>
        public Pedido(
            string idPedido,
            Cliente cliente,
            Paquete paquete,
            string nodoOrigenId,
            string nodoDestinoId)
        {
            if (string.IsNullOrWhiteSpace(idPedido))
                throw new ArgumentException("El identificador del pedido es obligatorio.", nameof(idPedido));
            if (string.IsNullOrWhiteSpace(nodoOrigenId))
                throw new ArgumentException("El nodo de origen es obligatorio.", nameof(nodoOrigenId));
            if (string.IsNullOrWhiteSpace(nodoDestinoId))
                throw new ArgumentException("El nodo de destino es obligatorio.", nameof(nodoDestinoId));

            IdPedido = idPedido.Trim().ToUpperInvariant();
            Cliente = cliente ?? throw new ArgumentNullException(nameof(cliente));
            Paquete = paquete ?? throw new ArgumentNullException(nameof(paquete));
            NodoOrigenId = nodoOrigenId.Trim();
            NodoDestinoId = nodoDestinoId.Trim();
            FechaCreacion = DateTime.Now;
        }

        /// <summary>
        /// Actualiza los nodos de origen y destino asignados al pedido.
        /// </summary>
        /// <param name="nuevoOrigenId">Nuevo identificador de nodo origen.</param>
        /// <param name="nuevoDestinoId">Nuevo identificador de nodo destino.</param>
        public void ReasignarRutaNodos(string nuevoOrigenId, string nuevoDestinoId)
        {
            if (string.IsNullOrWhiteSpace(nuevoOrigenId))
                throw new ArgumentException("El nodo de origen no puede estar vacío.", nameof(nuevoOrigenId));
            if (string.IsNullOrWhiteSpace(nuevoDestinoId))
                throw new ArgumentException("El nodo de destino no puede estar vacío.", nameof(nuevoDestinoId));

            NodoOrigenId = nuevoOrigenId.Trim();
            NodoDestinoId = nuevoDestinoId.Trim();
        }

        /// <inheritdoc />
        public override string ToString() =>
            $"{IdPedido} | Guía: {Paquete.NumeroGuia} | Cliente: {Cliente.Nombre} | {NodoOrigenId} -> {NodoDestinoId}";
    }
}
