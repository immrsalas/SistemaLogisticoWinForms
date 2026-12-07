using SistemaLogisticoWinForms.DataStructures;
using SistemaLogisticoWinForms.Domain.Entities;

namespace SistemaLogisticoWinForms.Domain.Interfaces
{
    /// <summary>
    /// Define el contrato para el servicio de recepción inicial de pedidos y transferencia
    /// desde el buffer estático hacia el almacenamiento dinámico.
    /// </summary>
    public interface IRecepcionService
    {
        /// <summary>
        /// Buffer circular estático de recepción inicial.
        /// </summary>
        BufferEstatico<Pedido> BufferRecepcion { get; }

        /// <summary>
        /// Arreglo dinámico de almacenamiento en almacén.
        /// </summary>
        ArregloDinamico<Pedido> AlmacenDinamico { get; }

        /// <summary>
        /// Registra un nuevo pedido en el buffer estático de recepción.
        /// </summary>
        /// <param name="pedido">Pedido a encolar.</param>
        void RegistrarEnBuffer(Pedido pedido);

        /// <summary>
        /// Transfiere el siguiente pedido del buffer estático hacia el arreglo dinámico.
        /// </summary>
        /// <returns>El pedido transferido.</returns>
        Pedido TransferirSiguiente();

        /// <summary>
        /// Transfiere todos los pedidos pendientes en el buffer estático hacia el arreglo dinámico.
        /// </summary>
        /// <returns>Cantidad de pedidos transferidos.</returns>
        int TransferirTodo();

        /// <summary>
        /// Elimina un pedido del arreglo dinámico por su índice.
        /// </summary>
        /// <param name="indice">Índice del elemento a eliminar.</param>
        /// <returns>Pedido eliminado.</returns>
        Pedido EliminarDeAlmacen(int indice);

        /// <summary>
        /// Limpia el buffer estático liberando todas sus referencias.
        /// </summary>
        void LimpiarBuffer();

        /// <summary>
        /// Limpia el arreglo dinámico liberando todas sus referencias.
        /// </summary>
        void LimpiarAlmacen();
    }
}
