namespace SistemaLogisticoWinForms.Domain.Entities
{
    /// <summary>
    /// Representa una conexión vial dirigida y ponderada entre dos nodos de distribución.
    /// </summary>
    public sealed class AristaVial
    {
        /// <summary>
        /// Identificador del nodo de origen.
        /// </summary>
        public string OrigenId { get; }

        /// <summary>
        /// Identificador del nodo de destino.
        /// </summary>
        public string DestinoId { get; }

        /// <summary>
        /// Distancia del tramo en kilómetros.
        /// </summary>
        public double DistanciaKm { get; }

        /// <summary>
        /// Tiempo estimado de recorrido en minutos.
        /// </summary>
        public double TiempoMinutos { get; }

        /// <summary>
        /// Costo operativo estimado del tramo.
        /// </summary>
        public decimal Costo { get; }

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="AristaVial"/>.
        /// </summary>
        /// <param name="origenId">Identificador del nodo origen.</param>
        /// <param name="destinoId">Identificador del nodo destino.</param>
        /// <param name="distanciaKm">Distancia en kilómetros (mayor o igual a 0).</param>
        /// <param name="tiempoMinutos">Tiempo estimado en minutos (mayor o igual a 0).</param>
        /// <param name="costo">Costo operativo del tramo (mayor o igual a 0).</param>
        public AristaVial(string origenId, string destinoId, double distanciaKm, double tiempoMinutos, decimal costo)
        {
            if (string.IsNullOrWhiteSpace(origenId))
                throw new ArgumentException("El nodo de origen es obligatorio.", nameof(origenId));
            if (string.IsNullOrWhiteSpace(destinoId))
                throw new ArgumentException("El nodo de destino es obligatorio.", nameof(destinoId));
            if (distanciaKm < 0)
                throw new ArgumentOutOfRangeException(nameof(distanciaKm), "La distancia no puede ser negativa.");
            if (tiempoMinutos < 0)
                throw new ArgumentOutOfRangeException(nameof(tiempoMinutos), "El tiempo no puede ser negativo.");
            if (costo < 0)
                throw new ArgumentOutOfRangeException(nameof(costo), "El costo no puede ser negativo.");

            OrigenId = origenId.Trim().ToUpperInvariant();
            DestinoId = destinoId.Trim().ToUpperInvariant();
            DistanciaKm = distanciaKm;
            TiempoMinutos = tiempoMinutos;
            Costo = costo;
        }

        /// <inheritdoc />
        public override string ToString() =>
            $"{OrigenId} -> {DestinoId} ({DistanciaKm:F1} km, {TiempoMinutos:F0} min, ${Costo:F2})";
    }
}
