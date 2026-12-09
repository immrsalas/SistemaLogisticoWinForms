using SistemaLogisticoWinForms.DataStructures;
using SistemaLogisticoWinForms.Domain.Entities;
using SistemaLogisticoWinForms.Domain.Enums;
using SistemaLogisticoWinForms.Domain.Interfaces;

namespace SistemaLogisticoWinForms.Services
{
    /// <summary>
    /// Servicio encargado de gestionar la cola de prioridad de despacho, la asignación de carga
    /// a la flota vehicular y la pila de auditoría transaccional con reversión (Undo).
    /// </summary>
    public sealed class ServicioDespacho : IDespachoService
    {
        private readonly ArregloDinamico<Pedido>[] _pedidosPorVehiculo;
        private int _secuenciaAuditoria = 1;

        /// <inheritdoc />
        public ColaPrioridad<Pedido> ColaDespacho { get; }

        /// <inheritdoc />
        public Pila<RegistroAuditoria> PilaAuditoria { get; }

        /// <inheritdoc />
        public ArregloDinamico<Vehiculo> Flota { get; }

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="ServicioDespacho"/> con una flota base de 3 vehículos.
        /// </summary>
        public ServicioDespacho()
        {
            ColaDespacho = new ColaPrioridad<Pedido>();
            PilaAuditoria = new Pila<RegistroAuditoria>();
            Flota = new ArregloDinamico<Vehiculo>(4);

            Flota.Agregar(new Vehiculo("VEH-01", "ABC-101", 25.0));
            Flota.Agregar(new Vehiculo("VEH-02", "DEF-202", 100.0));
            Flota.Agregar(new Vehiculo("VEH-03", "GHI-303", 500.0));

            _pedidosPorVehiculo = new ArregloDinamico<Pedido>[Flota.Cantidad];
            for (int i = 0; i < _pedidosPorVehiculo.Length; i++)
            {
                _pedidosPorVehiculo[i] = new ArregloDinamico<Pedido>(4);
            }
        }

        /// <inheritdoc />
        public int ImportarDesdeAlmacen(ArregloDinamico<Pedido> almacen)
        {
            if (almacen is null)
                throw new ArgumentNullException(nameof(almacen));

            Pedido[] enColaActual = ColaDespacho.ObtenerElementosOrdenados();
            int importados = 0;

            for (int i = 0; i < almacen.Cantidad; i++)
            {
                Pedido candidato = almacen[i];
                if (candidato.Paquete.Estado != EstadoPedido.EnAlmacen)
                    continue;

                if (ExistePedidoEnArreglo(enColaActual, candidato.IdPedido))
                    continue;

                int prioridadNumerica = ObtenerClavePrioridad(candidato.Paquete.Prioridad);
                ColaDespacho.Encolar(candidato, prioridadNumerica);
                importados++;
            }

            return importados;
        }

        /// <inheritdoc />
        public Pedido DespacharSiguienteAVehiculo(string idVehiculo)
        {
            if (string.IsNullOrWhiteSpace(idVehiculo))
                throw new ArgumentException("Debe seleccionar un vehículo válido.", nameof(idVehiculo));

            int indiceVehiculo = BuscarIndiceVehiculo(idVehiculo);
            if (indiceVehiculo < 0)
                throw new ArgumentException($"No se encontró el vehículo '{idVehiculo}' en la flota.", nameof(idVehiculo));

            if (ColaDespacho.EstaVacia)
                throw new InvalidOperationException("No hay pedidos en la ColaPrioridad para despachar.");

            Vehiculo vehiculo = Flota[indiceVehiculo];
            if (!vehiculo.Disponible)
                throw new InvalidOperationException(
                    $"El vehículo {vehiculo.IdVehiculo} ya cerró carga y salió a ruta; no admite nuevos pedidos.");

            Pedido siguiente = ColaDespacho.VerFrente();

            double cargaProyectada = vehiculo.CargaActualKg + siguiente.Paquete.PesoKg;
            if (cargaProyectada > vehiculo.CapacidadKg)
            {
                throw new InvalidOperationException(
                    $"Capacidad excedida en {vehiculo.IdVehiculo}: el pedido {siguiente.IdPedido} ({siguiente.Paquete.PesoKg:F2} kg) " +
                    $"supera la capacidad disponible ({vehiculo.CapacidadKg - vehiculo.CargaActualKg:F2} kg libres de {vehiculo.CapacidadKg:F2} kg).");
            }

            // Extraer solo después de validar capacidad para no perder el pedido ante error
            Pedido despachado = ColaDespacho.Desencolar();
            EstadoPedido estadoAnterior = despachado.Paquete.Estado;

            vehiculo.Cargar(despachado.Paquete.PesoKg);
            despachado.Paquete.CambiarEstado(EstadoPedido.Cargado);
            _pedidosPorVehiculo[indiceVehiculo].Agregar(despachado);

            RegistroAuditoria registro = new(
                GenerarSiguienteIdOperacion(),
                despachado.IdPedido,
                despachado.Paquete.NumeroGuia,
                estadoAnterior,
                EstadoPedido.Cargado,
                $"Carga en patio a {vehiculo.IdVehiculo} (+{despachado.Paquete.PesoKg:F2} kg)",
                vehiculo.IdVehiculo);

            PilaAuditoria.Push(registro);
            return despachado;
        }

        /// <inheritdoc />
        public RegistroAuditoria CambiarEstadoManual(string idPedido, EstadoPedido nuevoEstado, ArregloDinamico<Pedido> almacen)
        {
            if (string.IsNullOrWhiteSpace(idPedido))
                throw new ArgumentException("Debe indicar un ID de pedido válido.", nameof(idPedido));
            if (almacen is null)
                throw new ArgumentNullException(nameof(almacen));

            Pedido pedido = BuscarPedidoEnSistema(idPedido, almacen)
                ?? throw new ArgumentException($"No se encontró el pedido '{idPedido}' en el sistema.", nameof(idPedido));

            EstadoPedido estadoAnterior = pedido.Paquete.Estado;
            if (estadoAnterior == nuevoEstado)
                throw new InvalidOperationException($"El pedido {pedido.IdPedido} ya se encuentra en estado {nuevoEstado}.");

            pedido.Paquete.CambiarEstado(nuevoEstado);

            RegistroAuditoria registro = new(
                GenerarSiguienteIdOperacion(),
                pedido.IdPedido,
                pedido.Paquete.NumeroGuia,
                estadoAnterior,
                nuevoEstado,
                $"Cambio manual de estado ({estadoAnterior} -> {nuevoEstado})");

            PilaAuditoria.Push(registro);
            return registro;
        }

        /// <inheritdoc />
        public RegistroAuditoria RevertirUltimaAccion(ArregloDinamico<Pedido> almacen)
        {
            if (almacen is null)
                throw new ArgumentNullException(nameof(almacen));

            if (PilaAuditoria.EstaVacia)
                throw new InvalidOperationException("La Pila de Auditoría está vacía; no hay operaciones para revertir.");

            RegistroAuditoria ultima = PilaAuditoria.Pop();
            Pedido pedido = BuscarPedidoEnSistema(ultima.IdPedido, almacen)
                ?? throw new InvalidOperationException($"No se localizó el pedido {ultima.IdPedido} para revertir.");

            pedido.Paquete.RevertirEstado(ultima.EstadoAnterior);

            if (!string.IsNullOrWhiteSpace(ultima.IdVehiculoAsignado))
            {
                int indiceVehiculo = BuscarIndiceVehiculo(ultima.IdVehiculoAsignado);
                if (ultima.EstadoNuevo == EstadoPedido.Cargado)
                {
                    if (indiceVehiculo >= 0)
                    {
                        Vehiculo vehiculo = Flota[indiceVehiculo];
                        if (vehiculo.CargaActualKg >= pedido.Paquete.PesoKg)
                            vehiculo.Descargar(pedido.Paquete.PesoKg);
                        vehiculo.EstablecerDisponibilidad(true);

                        ArregloDinamico<Pedido> asignados = _pedidosPorVehiculo[indiceVehiculo];
                        for (int i = 0; i < asignados.Cantidad; i++)
                        {
                            if (string.Equals(asignados[i].IdPedido, pedido.IdPedido, StringComparison.OrdinalIgnoreCase))
                            {
                                asignados.EliminarEn(i);
                                break;
                            }
                        }
                    }

                    if (ultima.EstadoAnterior == EstadoPedido.EnAlmacen)
                    {
                        Pedido[] enCola = ColaDespacho.ObtenerElementosOrdenados();
                        if (!ExistePedidoEnArreglo(enCola, pedido.IdPedido))
                        {
                            ColaDespacho.Encolar(pedido, ObtenerClavePrioridad(pedido.Paquete.Prioridad));
                        }
                    }
                }
                else if (ultima.EstadoNuevo == EstadoPedido.EnRuta && ultima.EstadoAnterior == EstadoPedido.Cargado)
                {
                    if (indiceVehiculo >= 0)
                        Flota[indiceVehiculo].EstablecerDisponibilidad(true);
                }
            }

            return ultima;
        }

        /// <inheritdoc />
        public int ContarPedidosAsignados(string idVehiculo)
        {
            int indice = BuscarIndiceVehiculo(idVehiculo);
            return indice >= 0 ? _pedidosPorVehiculo[indice].Cantidad : 0;
        }

        /// <inheritdoc />
        public int CerrarCargaYSalirARuta(string idVehiculo)
        {
            if (string.IsNullOrWhiteSpace(idVehiculo))
                throw new ArgumentException("Debe seleccionar un vehículo válido.", nameof(idVehiculo));

            int indiceVehiculo = BuscarIndiceVehiculo(idVehiculo);
            if (indiceVehiculo < 0)
                throw new ArgumentException($"No se encontró el vehículo '{idVehiculo}' en la flota.", nameof(idVehiculo));

            Vehiculo vehiculo = Flota[indiceVehiculo];
            if (!vehiculo.Disponible)
                throw new InvalidOperationException($"El vehículo {vehiculo.IdVehiculo} ya se encuentra en ruta.");

            ArregloDinamico<Pedido> asignados = _pedidosPorVehiculo[indiceVehiculo];
            if (asignados.Cantidad == 0)
                throw new InvalidOperationException(
                    $"El vehículo {vehiculo.IdVehiculo} no tiene pedidos cargados para salir a ruta.");

            vehiculo.EstablecerDisponibilidad(false);
            int enviados = 0;

            for (int i = 0; i < asignados.Cantidad; i++)
            {
                Pedido p = asignados[i];
                EstadoPedido estadoAnterior = p.Paquete.Estado;
                if (estadoAnterior != EstadoPedido.EnRuta)
                {
                    p.Paquete.CambiarEstado(EstadoPedido.EnRuta);
                    PilaAuditoria.Push(new RegistroAuditoria(
                        GenerarSiguienteIdOperacion(),
                        p.IdPedido,
                        p.Paquete.NumeroGuia,
                        estadoAnterior,
                        EstadoPedido.EnRuta,
                        $"Salida a ruta en {vehiculo.IdVehiculo}",
                        vehiculo.IdVehiculo));
                    enviados++;
                }
            }

            return enviados;
        }

        /// <inheritdoc />
        public void ReiniciarFlota()
        {
            for (int i = 0; i < Flota.Cantidad; i++)
            {
                Vehiculo v = Flota[i];
                if (v.CargaActualKg > 0)
                    v.Descargar(v.CargaActualKg);

                v.EstablecerDisponibilidad(true);
                _pedidosPorVehiculo[i].Limpiar();
            }
        }

        private string GenerarSiguienteIdOperacion() => $"AUD-{_secuenciaAuditoria++:D4}";

        private static int ObtenerClavePrioridad(TipoPrioridad prioridad) =>
            prioridad == TipoPrioridad.Express ? 1 : 2;

        private int BuscarIndiceVehiculo(string idVehiculo)
        {
            for (int i = 0; i < Flota.Cantidad; i++)
            {
                if (string.Equals(Flota[i].IdVehiculo, idVehiculo.Trim(), StringComparison.OrdinalIgnoreCase))
                    return i;
            }

            return -1;
        }

        private static bool ExistePedidoEnArreglo(Pedido[] arreglo, string idPedido)
        {
            for (int i = 0; i < arreglo.Length; i++)
            {
                if (string.Equals(arreglo[i].IdPedido, idPedido, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        private Pedido? BuscarPedidoEnSistema(string idPedido, ArregloDinamico<Pedido> almacen)
        {
            string buscado = idPedido.Trim();

            for (int i = 0; i < almacen.Cantidad; i++)
            {
                if (string.Equals(almacen[i].IdPedido, buscado, StringComparison.OrdinalIgnoreCase))
                    return almacen[i];
            }

            for (int v = 0; v < _pedidosPorVehiculo.Length; v++)
            {
                ArregloDinamico<Pedido> asignados = _pedidosPorVehiculo[v];
                for (int i = 0; i < asignados.Cantidad; i++)
                {
                    if (string.Equals(asignados[i].IdPedido, buscado, StringComparison.OrdinalIgnoreCase))
                        return asignados[i];
                }
            }

            Pedido[] enCola = ColaDespacho.ObtenerElementosOrdenados();
            for (int i = 0; i < enCola.Length; i++)
            {
                if (string.Equals(enCola[i].IdPedido, buscado, StringComparison.OrdinalIgnoreCase))
                    return enCola[i];
            }

            return null;
        }
    }
}
