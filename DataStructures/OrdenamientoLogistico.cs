using SistemaLogisticoWinForms.Domain.Entities;
using SistemaLogisticoWinForms.Domain.Enums;

namespace SistemaLogisticoWinForms.DataStructures
{
    /// <summary>
    /// Contiene las métricas de ejecución recolectadas durante un algoritmo de ordenamiento.
    /// </summary>
    public struct EstadisticasOrdenamiento
    {
        /// <summary>
        /// Total de comparaciones realizadas entre elementos.
        /// </summary>
        public long Comparaciones;

        /// <summary>
        /// Total de intercambios o desplazamientos realizados.
        /// </summary>
        public long Intercambios;
    }

    /// <summary>
    /// Implementación desde cero de algoritmos de ordenamiento sobre arreglos primitivos
    /// (<see cref="Pedido"/>[]), incluyendo QuickSort seguro con mediana de tres y optimización
    /// de llamada de cola, e InsertionSort O(n²) para contraste empírico.
    /// </summary>
    public static class OrdenamientoLogistico
    {
        /// <summary>
        /// Ordena un arreglo de pedidos utilizando QuickSort con pivote Mediana de Tres,
        /// partición Lomuto y recursión acotada a la partición menor para evitar desbordamiento de pila.
        /// </summary>
        /// <param name="arreglo">Arreglo de pedidos a ordenar in-situ.</param>
        /// <param name="criterio">Criterio de comparación.</param>
        /// <returns>Estadísticas de comparaciones e intercambios realizados.</returns>
        public static EstadisticasOrdenamiento QuickSort(Pedido[] arreglo, CriterioOrdenamiento criterio)
        {
            if (arreglo is null)
                throw new ArgumentNullException(nameof(arreglo));

            EstadisticasOrdenamiento stats = default;
            if (arreglo.Length <= 1)
                return stats;

            QuickSortSeguro(arreglo, 0, arreglo.Length - 1, criterio, ref stats);
            return stats;
        }

        /// <summary>
        /// Ordena un arreglo de pedidos utilizando InsertionSort clásico O(n²) desde cero.
        /// </summary>
        /// <param name="arreglo">Arreglo de pedidos a ordenar in-situ.</param>
        /// <param name="criterio">Criterio de comparación.</param>
        /// <returns>Estadísticas de comparaciones e intercambios/desplazamientos realizados.</returns>
        public static EstadisticasOrdenamiento InsertionSort(Pedido[] arreglo, CriterioOrdenamiento criterio)
        {
            if (arreglo is null)
                throw new ArgumentNullException(nameof(arreglo));

            EstadisticasOrdenamiento stats = default;
            for (int i = 1; i < arreglo.Length; i++)
            {
                Pedido clave = arreglo[i];
                int j = i - 1;

                while (j >= 0)
                {
                    stats.Comparaciones++;
                    if (CompararPedidos(arreglo[j], clave, criterio) > 0)
                    {
                        arreglo[j + 1] = arreglo[j];
                        stats.Intercambios++;
                        j--;
                    }
                    else
                    {
                        break;
                    }
                }

                arreglo[j + 1] = clave;
            }

            return stats;
        }

        /// <summary>
        /// Verifica linealmente en O(n) si un arreglo de pedidos cumple el orden especificado.
        /// </summary>
        /// <param name="arreglo">Arreglo a verificar.</param>
        /// <param name="criterio">Criterio esperado.</param>
        /// <returns><c>true</c> si está ordenado; de lo contrario, <c>false</c>.</returns>
        public static bool EstaOrdenado(Pedido[] arreglo, CriterioOrdenamiento criterio)
        {
            if (arreglo is null || arreglo.Length <= 1)
                return true;

            for (int i = 0; i < arreglo.Length - 1; i++)
            {
                if (CompararPedidos(arreglo[i], arreglo[i + 1], criterio) > 0)
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Compara dos pedidos según el criterio de ordenamiento seleccionado.
        /// </summary>
        public static int CompararPedidos(Pedido a, Pedido b, CriterioOrdenamiento criterio)
        {
            switch (criterio)
            {
                case CriterioOrdenamiento.PesoAscendente:
                    int cmpPesoAsc = a.Paquete.PesoKg.CompareTo(b.Paquete.PesoKg);
                    return cmpPesoAsc != 0 ? cmpPesoAsc : string.CompareOrdinal(a.IdPedido, b.IdPedido);

                case CriterioOrdenamiento.PesoDescendente:
                    int cmpPesoDesc = b.Paquete.PesoKg.CompareTo(a.Paquete.PesoKg);
                    return cmpPesoDesc != 0 ? cmpPesoDesc : string.CompareOrdinal(a.IdPedido, b.IdPedido);

                case CriterioOrdenamiento.PrioridadExpressPrimero:
                    // Express = 1, Estandar = 0 -> Express debe ir primero (descendente en valor enum)
                    int cmpPrio = ((int)b.Paquete.Prioridad).CompareTo((int)a.Paquete.Prioridad);
                    if (cmpPrio != 0)
                        return cmpPrio;
                    int cmpFecha = a.Paquete.FechaRegistro.CompareTo(b.Paquete.FechaRegistro);
                    return cmpFecha != 0 ? cmpFecha : string.CompareOrdinal(a.IdPedido, b.IdPedido);

                case CriterioOrdenamiento.NumeroGuia:
                    return string.CompareOrdinal(a.Paquete.NumeroGuia, b.Paquete.NumeroGuia);

                case CriterioOrdenamiento.CodigoPostalDestino:
                    int cmpCp = string.CompareOrdinal(a.Paquete.CodigoPostalDestino, b.Paquete.CodigoPostalDestino);
                    return cmpCp != 0 ? cmpCp : string.CompareOrdinal(a.IdPedido, b.IdPedido);

                default:
                    return string.CompareOrdinal(a.IdPedido, b.IdPedido);
            }
        }

        private static void QuickSortSeguro(
            Pedido[] arr,
            int izquierda,
            int derecha,
            CriterioOrdenamiento criterio,
            ref EstadisticasOrdenamiento stats)
        {
            while (izquierda < derecha)
            {
                int indicePivote = ParticionarMedianaDeTres(arr, izquierda, derecha, criterio, ref stats);

                int tamIzquierda = indicePivote - izquierda;
                int tamDerecha = derecha - indicePivote;

                // Recursión únicamente en la partición más pequeña -> profundidad máxima O(log n)
                if (tamIzquierda < tamDerecha)
                {
                    if (izquierda < indicePivote - 1)
                        QuickSortSeguro(arr, izquierda, indicePivote - 1, criterio, ref stats);

                    izquierda = indicePivote + 1;
                }
                else
                {
                    if (indicePivote + 1 < derecha)
                        QuickSortSeguro(arr, indicePivote + 1, derecha, criterio, ref stats);

                    derecha = indicePivote - 1;
                }
            }
        }

        private static int ParticionarMedianaDeTres(
            Pedido[] arr,
            int izquierda,
            int derecha,
            CriterioOrdenamiento criterio,
            ref EstadisticasOrdenamiento stats)
        {
            int medio = izquierda + (derecha - izquierda) / 2;

            stats.Comparaciones++;
            if (CompararPedidos(arr[medio], arr[izquierda], criterio) < 0)
                Intercambiar(arr, medio, izquierda, ref stats);

            stats.Comparaciones++;
            if (CompararPedidos(arr[derecha], arr[izquierda], criterio) < 0)
                Intercambiar(arr, derecha, izquierda, ref stats);

            stats.Comparaciones++;
            if (CompararPedidos(arr[derecha], arr[medio], criterio) < 0)
                Intercambiar(arr, derecha, medio, ref stats);

            // Colocar la mediana al final como pivote para partición Lomuto
            Intercambiar(arr, medio, derecha, ref stats);
            Pedido pivote = arr[derecha];

            int i = izquierda - 1;
            for (int j = izquierda; j < derecha; j++)
            {
                stats.Comparaciones++;
                if (CompararPedidos(arr[j], pivote, criterio) <= 0)
                {
                    i++;
                    if (i != j)
                        Intercambiar(arr, i, j, ref stats);
                }
            }

            if (i + 1 != derecha)
                Intercambiar(arr, i + 1, derecha, ref stats);

            return i + 1;
        }

        private static void Intercambiar(Pedido[] arr, int i, int j, ref EstadisticasOrdenamiento stats)
        {
            Pedido temp = arr[i];
            arr[i] = arr[j];
            arr[j] = temp;
            stats.Intercambios++;
        }
    }
}
