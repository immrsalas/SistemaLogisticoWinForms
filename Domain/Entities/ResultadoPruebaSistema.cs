namespace SistemaLogisticoWinForms.Domain.Entities
{
    /// <summary>
    /// Representa el resultado estructurado de una prueba unitaria o de integración
    /// ejecutada sobre el dominio y las estructuras de datos del sistema.
    /// </summary>
    public sealed class ResultadoPruebaSistema
    {
        /// <summary>
        /// Nombre descriptivo de la prueba ejecutada.
        /// </summary>
        public string NombrePrueba { get; }

        /// <summary>
        /// Módulo o categoría a la que pertenece la prueba.
        /// </summary>
        public string Categoria { get; }

        /// <summary>
        /// Indica si la prueba aprobó (<c>true</c> = PASS, <c>false</c> = FAIL).
        /// </summary>
        public bool Paso { get; }

        /// <summary>
        /// Etiqueta de estado legible (<c>PASS</c> o <c>FAIL</c>).
        /// </summary>
        public string EstadoTexto => Paso ? "PASS" : "FAIL";

        /// <summary>
        /// Detalle técnico o mensaje de diagnóstico del resultado.
        /// </summary>
        public string Detalle { get; }

        /// <summary>
        /// Duración de la prueba en milisegundos.
        /// </summary>
        public double DuracionMs { get; }

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="ResultadoPruebaSistema"/>.
        /// </summary>
        public ResultadoPruebaSistema(
            string nombrePrueba,
            string categoria,
            bool paso,
            string detalle,
            double duracionMs)
        {
            NombrePrueba = nombrePrueba;
            Categoria = categoria;
            Paso = paso;
            Detalle = detalle;
            DuracionMs = duracionMs;
        }
    }
}
