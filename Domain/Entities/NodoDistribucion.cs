using SistemaLogisticoWinForms.Domain.Enums;

namespace SistemaLogisticoWinForms.Domain.Entities
{
    /// <summary>
    /// Representa un nodo físico dentro del grafo de distribución logística.
    /// </summary>
    public sealed class NodoDistribucion
    {
        private string _nombre = string.Empty;
        private string _direccion = string.Empty;

        /// <summary>
        /// Identificador único del nodo en la red logística.
        /// </summary>
        public string Id { get; }

        /// <summary>
        /// Nombre descriptivo del nodo.
        /// </summary>
        public string Nombre
        {
            get => _nombre;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El nombre del nodo no puede estar vacío.", nameof(Nombre));
                _nombre = value.Trim();
            }
        }

        /// <summary>
        /// Clasificación operativa del nodo logístico.
        /// </summary>
        public TipoNodoLogistico Tipo { get; private set; }

        /// <summary>
        /// Dirección física del nodo.
        /// </summary>
        public string Direccion
        {
            get => _direccion;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("La dirección del nodo no puede estar vacía.", nameof(Direccion));
                _direccion = value.Trim();
            }
        }

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="NodoDistribucion"/>.
        /// </summary>
        /// <param name="id">Identificador único del nodo.</param>
        /// <param name="nombre">Nombre descriptivo.</param>
        /// <param name="tipo">Tipo de nodo logístico.</param>
        /// <param name="direccion">Dirección física.</param>
        public NodoDistribucion(string id, string nombre, TipoNodoLogistico tipo, string direccion)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("El identificador del nodo es obligatorio.", nameof(id));

            Id = id.Trim().ToUpperInvariant();
            Nombre = nombre;
            Tipo = tipo;
            Direccion = direccion;
        }

        /// <inheritdoc />
        public override string ToString() => $"{Id} - {Nombre} ({Tipo})";
    }
}
