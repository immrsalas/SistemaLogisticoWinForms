namespace SistemaLogisticoWinForms.Domain.Entities
{
    /// <summary>
    /// Representa a un cliente remitente o destinatario dentro del sistema logístico.
    /// </summary>
    public sealed class Cliente
    {
        private string _nombre = string.Empty;
        private string _direccion = string.Empty;
        private string _telefono = string.Empty;
        private string _codigoPostal = string.Empty;

        /// <summary>
        /// Identificador único del cliente.
        /// </summary>
        public string Id { get; }

        /// <summary>
        /// Nombre completo o razón social del cliente.
        /// </summary>
        public string Nombre
        {
            get => _nombre;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El nombre del cliente no puede estar vacío.", nameof(Nombre));
                _nombre = value.Trim();
            }
        }

        /// <summary>
        /// Dirección física del cliente.
        /// </summary>
        public string Direccion
        {
            get => _direccion;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("La dirección del cliente no puede estar vacía.", nameof(Direccion));
                _direccion = value.Trim();
            }
        }

        /// <summary>
        /// Número telefónico de contacto del cliente.
        /// </summary>
        public string Telefono
        {
            get => _telefono;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El teléfono del cliente no puede estar vacío.", nameof(Telefono));
                _telefono = value.Trim();
            }
        }

        /// <summary>
        /// Código postal asociado a la dirección del cliente.
        /// </summary>
        public string CodigoPostal
        {
            get => _codigoPostal;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El código postal no puede estar vacío.", nameof(CodigoPostal));
                _codigoPostal = value.Trim();
            }
        }

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="Cliente"/>.
        /// </summary>
        /// <param name="id">Identificador único del cliente.</param>
        /// <param name="nombre">Nombre completo o razón social.</param>
        /// <param name="direccion">Dirección física.</param>
        /// <param name="telefono">Teléfono de contacto.</param>
        /// <param name="codigoPostal">Código postal.</param>
        public Cliente(string id, string nombre, string direccion, string telefono, string codigoPostal)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("El identificador del cliente es obligatorio.", nameof(id));

            Id = id.Trim();
            Nombre = nombre;
            Direccion = direccion;
            Telefono = telefono;
            CodigoPostal = codigoPostal;
        }

        /// <summary>
        /// Actualiza los datos de contacto y ubicación del cliente.
        /// </summary>
        /// <param name="direccion">Nueva dirección física.</param>
        /// <param name="telefono">Nuevo teléfono de contacto.</param>
        /// <param name="codigoPostal">Nuevo código postal.</param>
        public void ActualizarContacto(string direccion, string telefono, string codigoPostal)
        {
            Direccion = direccion;
            Telefono = telefono;
            CodigoPostal = codigoPostal;
        }

        /// <inheritdoc />
        public override string ToString() => $"{Id} - {Nombre} (CP: {CodigoPostal})";
    }
}
