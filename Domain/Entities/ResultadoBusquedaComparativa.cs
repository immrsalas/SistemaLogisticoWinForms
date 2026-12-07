namespace SistemaLogisticoWinForms.Domain.Entities
{
    /// <summary>
    /// Encapsula las métricas comparativas de rendimiento entre la búsqueda O(1) en
    /// Tabla Hash y la búsqueda secuencial O(n) para un mismo número de guía.
    /// </summary>
    public sealed class ResultadoBusquedaComparativa
    {
        /// <summary>
        /// Número de guía normalizado que fue buscado.
        /// </summary>
        public string NumeroGuiaBuscada { get; }

        /// <summary>
        /// Pedido encontrado (o <c>null</c> si no existe en el catálogo).
        /// </summary>
        public Pedido? PedidoEncontrado { get; }

        /// <summary>
        /// Indica si la guía fue localizada en el catálogo.
        /// </summary>
        public bool Encontrado => PedidoEncontrado is not null;

        /// <summary>
        /// Tiempo empleado por la Tabla Hash en microsegundos.
        /// </summary>
        public double TiempoHashMicrosegundos { get; }

        /// <summary>
        /// Tiempo empleado por la Tabla Hash en milisegundos.
        /// </summary>
        public double TiempoHashMilisegundos { get; }

        /// <summary>
        /// Cantidad de comparaciones de clave realizadas en la Tabla Hash.
        /// </summary>
        public int ComparacionesHash { get; }

        /// <summary>
        /// Tiempo empleado por la búsqueda secuencial en microsegundos.
        /// </summary>
        public double TiempoSecuencialMicrosegundos { get; }

        /// <summary>
        /// Tiempo empleado por la búsqueda secuencial en milisegundos.
        /// </summary>
        public double TiempoSecuencialMilisegundos { get; }

        /// <summary>
        /// Cantidad de comparaciones de clave realizadas en la búsqueda secuencial.
        /// </summary>
        public int ComparacionesSecuencial { get; }

        /// <summary>
        /// Factor de aceleración aproximado (tiempo secuencial / tiempo hash).
        /// </summary>
        public double FactorAceleracion =>
            TiempoHashMicrosegundos > 0 ? TiempoSecuencialMicrosegundos / TiempoHashMicrosegundos : 0.0;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="ResultadoBusquedaComparativa"/>.
        /// </summary>
        public ResultadoBusquedaComparativa(
            string numeroGuiaBuscada,
            Pedido? pedidoEncontrado,
            double tiempoHashMicrosegundos,
            double tiempoHashMilisegundos,
            int comparacionesHash,
            double tiempoSecuencialMicrosegundos,
            double tiempoSecuencialMilisegundos,
            int comparacionesSecuencial)
        {
            NumeroGuiaBuscada = numeroGuiaBuscada;
            PedidoEncontrado = pedidoEncontrado;
            TiempoHashMicrosegundos = tiempoHashMicrosegundos;
            TiempoHashMilisegundos = tiempoHashMilisegundos;
            ComparacionesHash = comparacionesHash;
            TiempoSecuencialMicrosegundos = tiempoSecuencialMicrosegundos;
            TiempoSecuencialMilisegundos = tiempoSecuencialMilisegundos;
            ComparacionesSecuencial = comparacionesSecuencial;
        }
    }
}
