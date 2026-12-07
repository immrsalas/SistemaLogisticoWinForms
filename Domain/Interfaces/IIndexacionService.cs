using SistemaLogisticoWinForms.DataStructures;
using SistemaLogisticoWinForms.Domain.Entities;

namespace SistemaLogisticoWinForms.Domain.Interfaces
{
    /// <summary>
    /// Define el contrato del servicio de indexación en Tabla Hash y contraste
    /// con búsqueda secuencial sobre el catálogo de paquetería.
    /// </summary>
    public interface IIndexacionService
    {
        /// <summary>
        /// Tabla hash indexada por número de guía.
        /// </summary>
        TablaHashPaquetes TablaHash { get; }

        /// <summary>
        /// Arreglo dinámico secuencial mantenido para contraste de búsqueda O(n).
        /// </summary>
        ArregloDinamico<Pedido> CatalogoSecuencial { get; }

        /// <summary>
        /// Importa los pedidos del almacén dinámico al índice hash y catálogo secuencial.
        /// </summary>
        /// <param name="almacen">Almacén dinámico de origen.</param>
        /// <returns>Cantidad de pedidos nuevos indexados.</returns>
        int ImportarDesdeAlmacen(ArregloDinamico<Pedido> almacen);

        /// <summary>
        /// Registra e indexa un pedido individual en ambas estructuras.
        /// </summary>
        /// <param name="pedido">Pedido a indexar.</param>
        void RegistrarYIndexar(Pedido pedido);

        /// <summary>
        /// Genera e indexa un lote masivo de pedidos de prueba.
        /// </summary>
        /// <param name="cantidad">Cantidad de guías a generar.</param>
        /// <returns>Cantidad de pedidos generados e indexados.</returns>
        int GenerarLotePrueba(int cantidad);

        /// <summary>
        /// Ejecuta una búsqueda secuencial O(n) clásica sobre el catálogo.
        /// </summary>
        /// <param name="numeroGuia">Número de guía a localizar.</param>
        /// <param name="comparaciones">Comparaciones realizadas.</param>
        /// <returns>El pedido encontrado o <c>null</c>.</returns>
        Pedido? BusquedaSecuencial(string numeroGuia, out int comparaciones);

        /// <summary>
        /// Ejecuta y mide la búsqueda de una guía tanto en Tabla Hash como en Búsqueda Secuencial.
        /// </summary>
        /// <param name="numeroGuia">Número de guía a buscar.</param>
        /// <returns>Métricas comparativas de tiempo y comparaciones.</returns>
        ResultadoBusquedaComparativa CompararBusquedas(string numeroGuia);

        /// <summary>
        /// Elimina una guía de ambas estructuras.
        /// </summary>
        /// <param name="numeroGuia">Número de guía a eliminar.</param>
        /// <returns><c>true</c> si se eliminó; <c>false</c> si no existía.</returns>
        bool EliminarGuia(string numeroGuia);

        /// <summary>
        /// Limpia completamente el índice hash y el catálogo secuencial.
        /// </summary>
        void LimpiarIndice();
    }
}
