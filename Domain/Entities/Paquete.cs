using SistemaLogisticoWinForms.Domain.Enums;

namespace SistemaLogisticoWinForms.Domain.Entities
{
    /// <summary>
    /// Representa un paquete físico gestionado para envío en el sistema logístico.
    /// </summary>
    public sealed class Paquete
    {
        private string _descripcion = string.Empty;
        private double _pesoKg;
        private string _codigoPostalDestino = string.Empty;

        /// <summary>
        /// Número de guía único que identifica al paquete.
        /// </summary>
        public string NumeroGuia { get; }

        /// <summary>
        /// Descripción del contenido del paquete.
        /// </summary>
        public string Descripcion
        {
            get => _descripcion;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("La descripción del paquete no puede estar vacía.", nameof(Descripcion));
                _descripcion = value.Trim();
            }
        }

        /// <summary>
        /// Peso del paquete en kilogramos (mayor a 0).
        /// </summary>
        public double PesoKg
        {
            get => _pesoKg;
            private set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(PesoKg), "El peso del paquete debe ser mayor que cero.");
                _pesoKg = value;
            }
        }

        /// <summary>
        /// Código postal de destino del paquete.
        /// </summary>
        public string CodigoPostalDestino
        {
            get => _codigoPostalDestino;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El código postal de destino es obligatorio.", nameof(CodigoPostalDestino));
                _codigoPostalDestino = value.Trim();
            }
        }

        /// <summary>
        /// Nivel de prioridad asignado al paquete.
        /// </summary>
        public TipoPrioridad Prioridad { get; private set; }

        /// <summary>
        /// Estado actual del paquete dentro del flujo logístico.
        /// </summary>
        public EstadoPedido Estado { get; private set; }

        /// <summary>
        /// Fecha y hora de registro del paquete en el sistema.
        /// </summary>
        public DateTime FechaRegistro { get; }

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="Paquete"/>.
        /// </summary>
        /// <param name="numeroGuia">Número de guía único.</param>
        /// <param name="descripcion">Descripción del contenido.</param>
        /// <param name="pesoKg">Peso en kilogramos.</param>
        /// <param name="codigoPostalDestino">Código postal de destino.</param>
        /// <param name="prioridad">Prioridad de envío.</param>
        public Paquete(
            string numeroGuia,
            string descripcion,
            double pesoKg,
            string codigoPostalDestino,
            TipoPrioridad prioridad)
        {
            if (string.IsNullOrWhiteSpace(numeroGuia))
                throw new ArgumentException("El número de guía es obligatorio.", nameof(numeroGuia));

            NumeroGuia = numeroGuia.Trim().ToUpperInvariant();
            Descripcion = descripcion;
            PesoKg = pesoKg;
            CodigoPostalDestino = codigoPostalDestino;
            Prioridad = prioridad;
            Estado = EstadoPedido.Recibido;
            FechaRegistro = DateTime.Now;
        }

        /// <summary>
        /// Actualiza el estado operativo del paquete validando transiciones básicas.
        /// </summary>
        /// <param name="nuevoEstado">Nuevo estado a asignar.</param>
        public void CambiarEstado(EstadoPedido nuevoEstado)
        {
            if (Estado == EstadoPedido.Entregado && nuevoEstado != EstadoPedido.Entregado)
                throw new InvalidOperationException("No se puede cambiar el estado de un paquete ya entregado.");

            if (Estado == EstadoPedido.Cancelado && nuevoEstado != EstadoPedido.Cancelado)
                throw new InvalidOperationException("No se puede reactivar un paquete cancelado.");

            Estado = nuevoEstado;
        }

        /// <summary>
        /// Restaura explícitamente un estado previo durante una operación de reversión (Undo) en auditoría.
        /// </summary>
        /// <param name="estadoAnterior">Estado previo a restaurar.</param>
        internal void RevertirEstado(EstadoPedido estadoAnterior)
        {
            Estado = estadoAnterior;
        }

        /// <inheritdoc />
        public override string ToString() => $"{NumeroGuia} | {Descripcion} ({PesoKg:F2} kg) [{Prioridad}] - {Estado}";
    }
}
