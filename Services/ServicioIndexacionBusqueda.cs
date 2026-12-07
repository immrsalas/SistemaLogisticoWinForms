using System.Diagnostics;
using SistemaLogisticoWinForms.DataStructures;
using SistemaLogisticoWinForms.Domain.Entities;
using SistemaLogisticoWinForms.Domain.Enums;
using SistemaLogisticoWinForms.Domain.Interfaces;

namespace SistemaLogisticoWinForms.Services
{
    /// <summary>
    /// Servicio de indexación de paquetería que administra una <see cref="TablaHashPaquetes"/> O(1)
    /// y un <see cref="ArregloDinamico{T}"/> para contrastar el rendimiento frente a una búsqueda secuencial O(n).
    /// </summary>
    public sealed class ServicioIndexacionBusqueda : IIndexacionService
    {
        private int _secuenciaLote = 1;

        /// <inheritdoc />
        public TablaHashPaquetes TablaHash { get; }

        /// <inheritdoc />
        public ArregloDinamico<Pedido> CatalogoSecuencial { get; }

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="ServicioIndexacionBusqueda"/>.
        /// </summary>
        public ServicioIndexacionBusqueda()
        {
            TablaHash = new TablaHashPaquetes();
            CatalogoSecuencial = new ArregloDinamico<Pedido>(16);
        }

        /// <inheritdoc />
        public int ImportarDesdeAlmacen(ArregloDinamico<Pedido> almacen)
        {
            if (almacen is null)
                throw new ArgumentNullException(nameof(almacen));

            int importados = 0;
            for (int i = 0; i < almacen.Cantidad; i++)
            {
                Pedido pedido = almacen[i];
                if (!TablaHash.Contiene(pedido.Paquete.NumeroGuia))
                {
                    TablaHash.Insertar(pedido);
                    CatalogoSecuencial.Agregar(pedido);
                    importados++;
                }
            }

            return importados;
        }

        /// <inheritdoc />
        public void RegistrarYIndexar(Pedido pedido)
        {
            if (pedido is null)
                throw new ArgumentNullException(nameof(pedido));

            TablaHash.Insertar(pedido);
            CatalogoSecuencial.Agregar(pedido);
        }

        /// <inheritdoc />
        public int GenerarLotePrueba(int cantidad)
        {
            if (cantidad <= 0 || cantidad > 50000)
                throw new ArgumentOutOfRangeException(
                    nameof(cantidad),
                    "La cantidad del lote debe estar entre 1 y 50,000 registros.");

            int generados = 0;
            for (int i = 0; i < cantidad; i++)
            {
                int seq = _secuenciaLote++;
                string idCli = $"CLI-L{seq:D5}";
                string idPed = $"PED-L{seq:D5}";
                string guia = $"GUIA-LOT-{seq:D5}";

                Cliente cliente = new(
                    idCli,
                    $"Cliente Lote {seq}",
                    $"Calle Distribución #{seq}",
                    $"555-{seq % 10000:D4}",
                    $"{44000 + (seq % 999):D5}");

                TipoPrioridad prioridad = seq % 3 == 0 ? TipoPrioridad.Express : TipoPrioridad.Estandar;
                double peso = 1.0 + (seq % 20) * 0.75;

                Paquete paquete = new(
                    guia,
                    $"Paquete Lote #{seq}",
                    peso,
                    cliente.CodigoPostal,
                    prioridad);

                Pedido pedido = new(idPed, cliente, paquete, "ALM-CENTRAL", $"DOM-{seq:D5}");

                if (!TablaHash.Contiene(guia))
                {
                    TablaHash.Insertar(pedido);
                    CatalogoSecuencial.Agregar(pedido);
                    generados++;
                }
            }

            return generados;
        }

        /// <inheritdoc />
        public Pedido? BusquedaSecuencial(string numeroGuia, out int comparaciones)
        {
            comparaciones = 0;
            if (string.IsNullOrWhiteSpace(numeroGuia))
                return null;

            string clave = TablaHashPaquetes.NormalizarGuia(numeroGuia);

            for (int i = 0; i < CatalogoSecuencial.Cantidad; i++)
            {
                comparaciones++;
                Pedido actual = CatalogoSecuencial[i];
                string guiaActual = TablaHashPaquetes.NormalizarGuia(actual.Paquete.NumeroGuia);
                if (string.Equals(guiaActual, clave, StringComparison.Ordinal))
                {
                    return actual;
                }
            }

            return null;
        }

        /// <inheritdoc />
        public ResultadoBusquedaComparativa CompararBusquedas(string numeroGuia)
        {
            string clave = TablaHashPaquetes.NormalizarGuia(numeroGuia);

            // Medición Tabla Hash O(1)
            Stopwatch swHash = Stopwatch.StartNew();
            Pedido? resultadoHash = TablaHash.Buscar(clave, out int compHash);
            swHash.Stop();

            // Medición Búsqueda Secuencial O(n)
            Stopwatch swSec = Stopwatch.StartNew();
            Pedido? resultadoSec = BusquedaSecuencial(clave, out int compSec);
            swSec.Stop();

            double ticksPorMicrosegundo = Stopwatch.Frequency / 1_000_000.0;
            double ticksPorMilisegundo = Stopwatch.Frequency / 1_000.0;

            double usHash = swHash.ElapsedTicks / ticksPorMicrosegundo;
            double msHash = swHash.ElapsedTicks / ticksPorMilisegundo;

            double usSec = swSec.ElapsedTicks / ticksPorMicrosegundo;
            double msSec = swSec.ElapsedTicks / ticksPorMilisegundo;

            return new ResultadoBusquedaComparativa(
                clave,
                resultadoHash ?? resultadoSec,
                usHash,
                msHash,
                compHash,
                usSec,
                msSec,
                compSec);
        }

        /// <inheritdoc />
        public bool EliminarGuia(string numeroGuia)
        {
            if (string.IsNullOrWhiteSpace(numeroGuia))
                return false;

            string clave = TablaHashPaquetes.NormalizarGuia(numeroGuia);
            bool eliminadoHash = TablaHash.Eliminar(clave);

            if (!eliminadoHash)
                return false;

            for (int i = 0; i < CatalogoSecuencial.Cantidad; i++)
            {
                string guiaActual = TablaHashPaquetes.NormalizarGuia(CatalogoSecuencial[i].Paquete.NumeroGuia);
                if (string.Equals(guiaActual, clave, StringComparison.Ordinal))
                {
                    CatalogoSecuencial.EliminarEn(i);
                    break;
                }
            }

            return true;
        }

        /// <inheritdoc />
        public void LimpiarIndice()
        {
            TablaHash.Limpiar();
            CatalogoSecuencial.Limpiar();
        }
    }
}
