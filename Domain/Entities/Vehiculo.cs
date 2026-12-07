namespace SistemaLogisticoWinForms.Domain.Entities
{
    /// <summary>
    /// Representa un vehículo de transporte perteneciente a la flotilla logística.
    /// </summary>
    public sealed class Vehiculo
    {
        private string _placa = string.Empty;

        /// <summary>
        /// Identificador único del vehículo.
        /// </summary>
        public string IdVehiculo { get; }

        /// <summary>
        /// Placa o matrícula oficial del vehículo.
        /// </summary>
        public string Placa
        {
            get => _placa;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("La placa del vehículo no puede estar vacía.", nameof(Placa));
                _placa = value.Trim().ToUpperInvariant();
            }
        }

        /// <summary>
        /// Capacidad máxima de carga del vehículo en kilogramos.
        /// </summary>
        public double CapacidadKg { get; }

        /// <summary>
        /// Carga actual asignada al vehículo en kilogramos.
        /// </summary>
        public double CargaActualKg { get; private set; }

        /// <summary>
        /// Indica si el vehículo está disponible para nuevas asignaciones de ruta.
        /// </summary>
        public bool Disponible { get; private set; }

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="Vehiculo"/>.
        /// </summary>
        /// <param name="idVehiculo">Identificador único del vehículo.</param>
        /// <param name="placa">Placa del vehículo.</param>
        /// <param name="capacidadKg">Capacidad máxima en kilogramos.</param>
        /// <param name="disponible">Disponibilidad inicial.</param>
        public Vehiculo(string idVehiculo, string placa, double capacidadKg, bool disponible = true)
        {
            if (string.IsNullOrWhiteSpace(idVehiculo))
                throw new ArgumentException("El identificador del vehículo es obligatorio.", nameof(idVehiculo));
            if (capacidadKg <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacidadKg), "La capacidad debe ser mayor que cero.");

            IdVehiculo = idVehiculo.Trim().ToUpperInvariant();
            Placa = placa;
            CapacidadKg = capacidadKg;
            CargaActualKg = 0;
            Disponible = disponible;
        }

        /// <summary>
        /// Agrega peso al vehículo verificando que no exceda su capacidad máxima.
        /// </summary>
        /// <param name="pesoKg">Peso a cargar en kilogramos.</param>
        public void Cargar(double pesoKg)
        {
            if (pesoKg <= 0)
                throw new ArgumentOutOfRangeException(nameof(pesoKg), "El peso a cargar debe ser mayor que cero.");
            if (CargaActualKg + pesoKg > CapacidadKg)
                throw new InvalidOperationException(
                    $"Capacidad excedida en vehículo {IdVehiculo}: {CargaActualKg + pesoKg:F2} kg > {CapacidadKg:F2} kg.");

            CargaActualKg += pesoKg;
        }

        /// <summary>
        /// Descarga peso del vehículo validando que no quede carga negativa.
        /// </summary>
        /// <param name="pesoKg">Peso a descargar en kilogramos.</param>
        public void Descargar(double pesoKg)
        {
            if (pesoKg <= 0)
                throw new ArgumentOutOfRangeException(nameof(pesoKg), "El peso a descargar debe ser mayor que cero.");
            if (pesoKg > CargaActualKg)
                throw new InvalidOperationException("No se puede descargar más peso del que transporta el vehículo.");

            CargaActualKg -= pesoKg;
        }

        /// <summary>
        /// Cambia el estado de disponibilidad del vehículo.
        /// </summary>
        /// <param name="disponible">Nuevo estado de disponibilidad.</param>
        public void EstablecerDisponibilidad(bool disponible) => Disponible = disponible;

        /// <inheritdoc />
        public override string ToString() =>
            $"{IdVehiculo} [{Placa}] {CargaActualKg:F1}/{CapacidadKg:F1} kg ({(Disponible ? "Disponible" : "En Ruta")})";
    }
}
