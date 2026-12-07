using SistemaLogisticoWinForms.Domain.Entities;

namespace SistemaLogisticoWinForms.DataStructures
{
    /// <summary>
    /// Nodo enlazado utilizado para resolución de colisiones por encadenamiento
    /// dentro de <see cref="TablaHashPaquetes"/>.
    /// </summary>
    public sealed class NodoHash
    {
        /// <summary>
        /// Clave normalizada (número de guía en mayúsculas y sin espacios).
        /// </summary>
        public string Clave { get; internal set; }

        /// <summary>
        /// Pedido indexado asociado a la clave.
        /// </summary>
        public Pedido Valor { get; internal set; }

        /// <summary>
        /// Referencia al siguiente nodo en la misma cubeta.
        /// </summary>
        public NodoHash? Siguiente { get; internal set; }

        internal NodoHash(string clave, Pedido valor, NodoHash? siguiente)
        {
            Clave = clave;
            Valor = valor;
            Siguiente = siguiente;
        }
    }

    /// <summary>
    /// Tabla Hash implementada desde cero para indexar pedidos por <see cref="Paquete.NumeroGuia"/>,
    /// con función hash FNV-1a, encadenamiento mediante <see cref="NodoHash"/> y redimensionamiento automático.
    /// </summary>
    public sealed class TablaHashPaquetes
    {
        private const int CapacidadInicialPorDefecto = 17;
        private const double UmbralFactorCargaPorDefecto = 0.75;

        private NodoHash?[] _cubetas;
        private int _cantidad;

        /// <summary>
        /// Cantidad actual de pedidos indexados en la tabla hash.
        /// </summary>
        public int Cantidad => _cantidad;

        /// <summary>
        /// Cantidad actual de cubetas (buckets) en el arreglo interno.
        /// </summary>
        public int CapacidadCubetas => _cubetas.Length;

        /// <summary>
        /// Umbral máximo de factor de carga antes de ejecutar un redimensionamiento (rehash).
        /// </summary>
        public double UmbralFactorCarga { get; }

        /// <summary>
        /// Factor de carga actual (<see cref="Cantidad"/> / <see cref="CapacidadCubetas"/>).
        /// </summary>
        public double FactorDeCarga => _cubetas.Length == 0 ? 0.0 : (double)_cantidad / _cubetas.Length;

        /// <summary>
        /// Cantidad de colisiones registradas en las inserciones de la tabla actual.
        /// </summary>
        public int ColisionesTotales { get; private set; }

        /// <summary>
        /// Cantidad de veces que la tabla ha sido redimensionada (rehash).
        /// </summary>
        public int TotalRedimensionamientos { get; private set; }

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="TablaHashPaquetes"/>.
        /// </summary>
        /// <param name="capacidadInicial">Cantidad inicial de cubetas (se recomienda un número primo).</param>
        /// <param name="umbralFactorCarga">Umbral de factor de carga (entre 0.2 y 0.95).</param>
        public TablaHashPaquetes(
            int capacidadInicial = CapacidadInicialPorDefecto,
            double umbralFactorCarga = UmbralFactorCargaPorDefecto)
        {
            if (capacidadInicial <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacidadInicial), "La capacidad inicial debe ser mayor que cero.");
            if (umbralFactorCarga <= 0.1 || umbralFactorCarga > 0.95)
                throw new ArgumentOutOfRangeException(nameof(umbralFactorCarga), "El umbral de carga debe estar entre 0.1 y 0.95.");

            _cubetas = new NodoHash?[capacidadInicial];
            UmbralFactorCarga = umbralFactorCarga;
            _cantidad = 0;
            ColisionesTotales = 0;
            TotalRedimensionamientos = 0;
        }

        /// <summary>
        /// Normaliza un número de guía eliminando espacios y convirtiéndolo a mayúsculas.
        /// </summary>
        /// <param name="numeroGuia">Número de guía de entrada.</param>
        /// <returns>Clave normalizada.</returns>
        public static string NormalizarGuia(string numeroGuia)
        {
            if (string.IsNullOrWhiteSpace(numeroGuia))
                throw new ArgumentException("El número de guía no puede estar vacío.", nameof(numeroGuia));

            return numeroGuia.Replace(" ", string.Empty).Trim().ToUpperInvariant();
        }

        /// <summary>
        /// Inserta un pedido en la tabla hash indexado por su <see cref="Paquete.NumeroGuia"/>.
        /// </summary>
        /// <param name="pedido">Pedido a indexar.</param>
        /// <exception cref="ArgumentNullException">Se lanza si el pedido es nulo.</exception>
        /// <exception cref="InvalidOperationException">Se lanza si la guía ya existe en el índice.</exception>
        public void Insertar(Pedido pedido)
        {
            if (pedido is null)
                throw new ArgumentNullException(nameof(pedido));

            string clave = NormalizarGuia(pedido.Paquete.NumeroGuia);

            if ((double)(_cantidad + 1) / _cubetas.Length > UmbralFactorCarga)
            {
                Redimensionar();
            }

            int indice = CalcularIndiceCubeta(clave, _cubetas.Length);
            NodoHash? actual = _cubetas[indice];

            while (actual is not null)
            {
                if (string.Equals(actual.Clave, clave, StringComparison.Ordinal))
                    throw new InvalidOperationException($"La guía '{clave}' ya se encuentra indexada en la TablaHash.");

                actual = actual.Siguiente;
            }

            if (_cubetas[indice] is not null)
            {
                ColisionesTotales++;
            }

            _cubetas[indice] = new NodoHash(clave, pedido, _cubetas[indice]);
            _cantidad++;
        }

        /// <summary>
        /// Busca un pedido por su número de guía en tiempo promedio O(1), reportando el número de comparaciones.
        /// </summary>
        /// <param name="numeroGuia">Número de guía a localizar.</param>
        /// <param name="comparaciones">Cantidad de comparaciones de clave realizadas.</param>
        /// <returns>El pedido encontrado o <c>null</c> si no existe.</returns>
        public Pedido? Buscar(string numeroGuia, out int comparaciones)
        {
            comparaciones = 0;
            if (string.IsNullOrWhiteSpace(numeroGuia))
                return null;

            string clave = NormalizarGuia(numeroGuia);
            int indice = CalcularIndiceCubeta(clave, _cubetas.Length);
            NodoHash? actual = _cubetas[indice];

            while (actual is not null)
            {
                comparaciones++;
                if (string.Equals(actual.Clave, clave, StringComparison.Ordinal))
                    return actual.Valor;

                actual = actual.Siguiente;
            }

            return null;
        }

        /// <summary>
        /// Busca un pedido por su número de guía en tiempo promedio O(1).
        /// </summary>
        /// <param name="numeroGuia">Número de guía a localizar.</param>
        /// <returns>El pedido encontrado o <c>null</c> si no existe.</returns>
        public Pedido? Buscar(string numeroGuia) => Buscar(numeroGuia, out _);

        /// <summary>
        /// Determina si una guía ya está indexada en la tabla hash.
        /// </summary>
        /// <param name="numeroGuia">Número de guía a verificar.</param>
        /// <returns><c>true</c> si existe; de lo contrario, <c>false</c>.</returns>
        public bool Contiene(string numeroGuia) => Buscar(numeroGuia, out _) is not null;

        /// <summary>
        /// Elimina un pedido del índice por su número de guía, liberando explícitamente el nodo enlazado.
        /// </summary>
        /// <param name="numeroGuia">Número de guía a eliminar.</param>
        /// <returns><c>true</c> si se eliminó; <c>false</c> si no existía.</returns>
        public bool Eliminar(string numeroGuia)
        {
            if (string.IsNullOrWhiteSpace(numeroGuia))
                return false;

            string clave = NormalizarGuia(numeroGuia);
            int indice = CalcularIndiceCubeta(clave, _cubetas.Length);

            NodoHash? actual = _cubetas[indice];
            NodoHash? previo = null;

            while (actual is not null)
            {
                if (string.Equals(actual.Clave, clave, StringComparison.Ordinal))
                {
                    if (previo is null)
                        _cubetas[indice] = actual.Siguiente;
                    else
                        previo.Siguiente = actual.Siguiente;

                    actual.Siguiente = null;
                    actual.Valor = null!;
                    _cantidad--;
                    return true;
                }

                previo = actual;
                actual = actual.Siguiente;
            }

            return false;
        }

        /// <summary>
        /// Devuelve todos los pedidos actualmente indexados en un arreglo primitivo.
        /// </summary>
        /// <returns>Arreglo de pedidos indexados.</returns>
        public Pedido[] ObtenerTodos()
        {
            if (_cantidad == 0)
                return [];

            Pedido[] resultado = new Pedido[_cantidad];
            int pos = 0;

            for (int i = 0; i < _cubetas.Length; i++)
            {
                NodoHash? actual = _cubetas[i];
                while (actual is not null)
                {
                    resultado[pos++] = actual.Valor;
                    actual = actual.Siguiente;
                }
            }

            return resultado;
        }

        /// <summary>
        /// Libera explícitamente todos los nodos de todas las cubetas y reinicia la tabla.
        /// </summary>
        public void Limpiar()
        {
            for (int i = 0; i < _cubetas.Length; i++)
            {
                NodoHash? actual = _cubetas[i];
                while (actual is not null)
                {
                    NodoHash? siguiente = actual.Siguiente;
                    actual.Siguiente = null;
                    actual.Valor = null!;
                    actual = siguiente;
                }

                _cubetas[i] = null;
            }

            _cantidad = 0;
            ColisionesTotales = 0;
        }

        private void Redimensionar()
        {
            int nuevaCapacidad = ObtenerSiguientePrimo(_cubetas.Length * 2);
            NodoHash?[] nuevasCubetas = new NodoHash?[nuevaCapacidad];
            int nuevasColisiones = 0;

            for (int i = 0; i < _cubetas.Length; i++)
            {
                NodoHash? actual = _cubetas[i];
                while (actual is not null)
                {
                    NodoHash? siguiente = actual.Siguiente;
                    int nuevoIndice = CalcularIndiceCubeta(actual.Clave, nuevaCapacidad);

                    if (nuevasCubetas[nuevoIndice] is not null)
                        nuevasColisiones++;

                    actual.Siguiente = nuevasCubetas[nuevoIndice];
                    nuevasCubetas[nuevoIndice] = actual;
                    actual = siguiente;
                }

                _cubetas[i] = null;
            }

            _cubetas = nuevasCubetas;
            ColisionesTotales = nuevasColisiones;
            TotalRedimensionamientos++;
        }

        /// <summary>
        /// Función hash FNV-1a de 32 bits implementada manualmente sobre los caracteres de la clave.
        /// </summary>
        private static int CalcularIndiceCubeta(string clave, int totalCubetas)
        {
            const uint fnvOffsetBasis = 2166136261u;
            const uint fnvPrime = 16777619u;

            uint hash = fnvOffsetBasis;
            for (int i = 0; i < clave.Length; i++)
            {
                hash ^= clave[i];
                hash *= fnvPrime;
            }

            return (int)(hash % (uint)totalCubetas);
        }

        private static int ObtenerSiguientePrimo(int minimo)
        {
            int candidato = minimo % 2 == 0 ? minimo + 1 : minimo;
            while (!EsPrimo(candidato))
            {
                candidato += 2;
            }

            return candidato;
        }

        private static bool EsPrimo(int numero)
        {
            if (numero < 2)
                return false;
            if (numero == 2)
                return true;
            if (numero % 2 == 0)
                return false;

            int limite = (int)Math.Sqrt(numero);
            for (int i = 3; i <= limite; i += 2)
            {
                if (numero % i == 0)
                    return false;
            }

            return true;
        }
    }
}
