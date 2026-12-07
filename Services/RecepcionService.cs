using SistemaLogisticoWinForms.DataStructures;
using SistemaLogisticoWinForms.Domain.Entities;
using SistemaLogisticoWinForms.Domain.Enums;
using SistemaLogisticoWinForms.Domain.Interfaces;

namespace SistemaLogisticoWinForms.Services
{
    /// <summary>
    /// Servicio encargado de coordinar la recepción de pedidos en un <see cref="BufferEstatico{T}"/>
    /// y su transferencia controlada hacia un <see cref="ArregloDinamico{T}"/>.
    /// </summary>
    public sealed class RecepcionService : IRecepcionService
    {
        private int _secuenciaPedido = 1;

        /// <inheritdoc />
        public BufferEstatico<Pedido> BufferRecepcion { get; }

        /// <inheritdoc />
        public ArregloDinamico<Pedido> AlmacenDinamico { get; }

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="RecepcionService"/>.
        /// </summary>
        /// <param name="capacidadBuffer">Capacidad fija del buffer de recepción (por defecto 5).</param>
        /// <param name="capacidadInicialAlmacen">Capacidad inicial del arreglo dinámico (por defecto 4).</param>
        public RecepcionService(int capacidadBuffer = 5, int capacidadInicialAlmacen = 4)
        {
            BufferRecepcion = new BufferEstatico<Pedido>(capacidadBuffer);
            AlmacenDinamico = new ArregloDinamico<Pedido>(capacidadInicialAlmacen);
        }

        /// <summary>
        /// Genera un identificador correlativo sugerido para nuevos pedidos.
        /// </summary>
        /// <returns>Identificador con formato PED-XXXX.</returns>
        public string GenerarSiguienteIdPedido() => $"PED-{_secuenciaPedido:D4}";

        /// <summary>
        /// Genera un identificador correlativo sugerido para nuevos clientes.
        /// </summary>
        /// <returns>Identificador con formato CLI-XXXX.</returns>
        public string GenerarSiguienteIdCliente() => $"CLI-{_secuenciaPedido:D4}";

        /// <summary>
        /// Genera un número de guía correlativo sugerido para nuevos paquetes.
        /// </summary>
        /// <returns>Número de guía con formato GUIA-XXXX.</returns>
        public string GenerarSiguienteGuia() => $"GUIA-{_secuenciaPedido:D4}";

        /// <inheritdoc />
        public void RegistrarEnBuffer(Pedido pedido)
        {
            if (pedido is null)
                throw new ArgumentNullException(nameof(pedido));

            BufferRecepcion.Encolar(pedido);
            _secuenciaPedido++;
        }

        /// <inheritdoc />
        public Pedido TransferirSiguiente()
        {
            Pedido pedido = BufferRecepcion.Desencolar();
            pedido.Paquete.CambiarEstado(EstadoPedido.EnAlmacen);
            AlmacenDinamico.Agregar(pedido);
            return pedido;
        }

        /// <inheritdoc />
        public int TransferirTodo()
        {
            if (BufferRecepcion.EstaVacio)
                throw new InvalidOperationException(
                    "Subdesbordamiento: no hay pedidos en el BufferEstático para transferir.");

            int transferidos = 0;
            while (!BufferRecepcion.EstaVacio)
            {
                TransferirSiguiente();
                transferidos++;
            }

            return transferidos;
        }

        /// <inheritdoc />
        public Pedido EliminarDeAlmacen(int indice)
        {
            return AlmacenDinamico.EliminarEn(indice);
        }

        /// <inheritdoc />
        public void LimpiarBuffer() => BufferRecepcion.Limpiar();

        /// <inheritdoc />
        public void LimpiarAlmacen() => AlmacenDinamico.Limpiar();
    }
}
