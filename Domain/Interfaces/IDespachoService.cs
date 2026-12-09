using SistemaLogisticoWinForms.DataStructures;
using SistemaLogisticoWinForms.Domain.Entities;
using SistemaLogisticoWinForms.Domain.Enums;

namespace SistemaLogisticoWinForms.Domain.Interfaces
{
    /// <summary>
    /// Define el contrato del servicio de despacho prioritario, asignación de flota
    /// y auditoría transaccional con capacidad de reversión.
    /// </summary>
    public interface IDespachoService
    {
        /// <summary>
        /// Cola de prioridad de pedidos listos para despacho.
        /// </summary>
        ColaPrioridad<Pedido> ColaDespacho { get; }

        /// <summary>
        /// Pila LIFO de registros transaccionales para auditoría y reversión.
        /// </summary>
        Pila<RegistroAuditoria> PilaAuditoria { get; }

        /// <summary>
        /// Flota de vehículos disponibles para asignación de carga.
        /// </summary>
        ArregloDinamico<Vehiculo> Flota { get; }

        /// <summary>
        /// Importa desde el almacén dinámico los pedidos en estado <see cref="EstadoPedido.EnAlmacen"/>
        /// hacia la cola de prioridad.
        /// </summary>
        /// <param name="almacen">Almacén dinámico de origen.</param>
        /// <returns>Cantidad de pedidos nuevos importados.</returns>
        int ImportarDesdeAlmacen(ArregloDinamico<Pedido> almacen);

        /// <summary>
        /// Despacha el siguiente pedido prioritario de la cola hacia el vehículo indicado.
        /// </summary>
        /// <param name="idVehiculo">Identificador del vehículo destino.</param>
        /// <returns>El pedido despachado.</returns>
        Pedido DespacharSiguienteAVehiculo(string idVehiculo);

        /// <summary>
        /// Cambia manualmente el estado de un pedido y registra la operación en la pila de auditoría.
        /// </summary>
        /// <param name="idPedido">Identificador del pedido.</param>
        /// <param name="nuevoEstado">Nuevo estado a asignar.</param>
        /// <param name="almacen">Almacén dinámico donde buscar el pedido si aún no ha sido despachado.</param>
        /// <returns>El registro de auditoría generado.</returns>
        RegistroAuditoria CambiarEstadoManual(string idPedido, EstadoPedido nuevoEstado, ArregloDinamico<Pedido> almacen);

        /// <summary>
        /// Revierte la última operación registrada en la pila de auditoría (Undo).
        /// </summary>
        /// <param name="almacen">Almacén dinámico para localizar pedidos en almacén.</param>
        /// <returns>El registro de auditoría que fue revertido.</returns>
        RegistroAuditoria RevertirUltimaAccion(ArregloDinamico<Pedido> almacen);

        /// <summary>
        /// Obtiene la cantidad de pedidos actualmente asignados a un vehículo.
        /// </summary>
        /// <param name="idVehiculo">Identificador del vehículo.</param>
        /// <returns>Número de pedidos asignados.</returns>
        int ContarPedidosAsignados(string idVehiculo);

        /// <summary>
        /// Cierra la carga del vehículo seleccionado y lo envía a ruta, cambiando sus pedidos
        /// asignados al estado <see cref="EstadoPedido.EnRuta"/>.
        /// </summary>
        /// <param name="idVehiculo">Identificador del vehículo.</param>
        /// <returns>Cantidad de pedidos que pasaron a ruta.</returns>
        int CerrarCargaYSalirARuta(string idVehiculo);

        /// <summary>
        /// Descarga todos los vehículos de la flota, dejándolos en 0 kg y disponibles en patio.
        /// </summary>
        void ReiniciarFlota();
    }
}
