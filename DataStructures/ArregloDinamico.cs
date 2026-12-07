namespace SistemaLogisticoWinForms.DataStructures
{
    /// <summary>
    /// Arreglo dinámico implementado desde cero sobre un arreglo primitivo <typeparamref name="T"/>[]
    /// con crecimiento controlado, acceso indexado O(1) y liberación explícita de referencias.
    /// </summary>
    /// <typeparam name="T">Tipo de dato almacenado en el arreglo dinámico.</typeparam>
    public sealed class ArregloDinamico<T>
    {
        private const int CapacidadInicialPorDefecto = 4;
        private const int FactorCrecimiento = 2;

        private T[] _elementos;
        private int _cantidad;

        /// <summary>
        /// Cantidad actual de elementos almacenados.
        /// </summary>
        public int Cantidad => _cantidad;

        /// <summary>
        /// Capacidad física actual del arreglo interno antes de requerir un nuevo redimensionamiento.
        /// </summary>
        public int Capacidad => _elementos.Length;

        /// <summary>
        /// Indica si el arreglo dinámico no contiene elementos.
        /// </summary>
        public bool EstaVacio => _cantidad == 0;

        /// <summary>
        /// Número total de veces que el arreglo interno fue redimensionado.
        /// </summary>
        public int TotalRedimensionamientos { get; private set; }

        /// <summary>
        /// Porcentaje de ocupación de la capacidad física actual (0 a 100).
        /// </summary>
        public double PorcentajeOcupacion => _elementos.Length == 0 ? 0.0 : (_cantidad * 100.0) / _elementos.Length;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="ArregloDinamico{T}"/>.
        /// </summary>
        /// <param name="capacidadInicial">Capacidad inicial del arreglo interno (por defecto 4).</param>
        /// <exception cref="ArgumentOutOfRangeException">Se lanza si la capacidad inicial es menor o igual a cero.</exception>
        public ArregloDinamico(int capacidadInicial = CapacidadInicialPorDefecto)
        {
            if (capacidadInicial <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(capacidadInicial),
                    "La capacidad inicial debe ser mayor que cero.");

            _elementos = new T[capacidadInicial];
            _cantidad = 0;
            TotalRedimensionamientos = 0;
        }

        /// <summary>
        /// Obtiene o reemplaza el elemento en el índice especificado en tiempo O(1).
        /// </summary>
        /// <param name="indice">Índice base cero del elemento.</param>
        /// <returns>Elemento almacenado en la posición indicada.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Se lanza si el índice está fuera de rango.</exception>
        public T this[int indice]
        {
            get
            {
                ValidarIndice(indice);
                return _elementos[indice];
            }
            set
            {
                ValidarIndice(indice);
                if (value is null)
                    throw new ArgumentNullException(nameof(value), "No se permiten elementos nulos.");
                _elementos[indice] = value;
            }
        }

        /// <summary>
        /// Agrega un elemento al final del arreglo, redimensionando manualmente si es necesario.
        /// </summary>
        /// <param name="elemento">Elemento a agregar.</param>
        /// <exception cref="ArgumentNullException">Se lanza si el elemento es nulo.</exception>
        public void Agregar(T elemento)
        {
            if (elemento is null)
                throw new ArgumentNullException(nameof(elemento), "No se permiten elementos nulos en el arreglo.");

            AsegurarCapacidad(_cantidad + 1);
            _elementos[_cantidad] = elemento;
            _cantidad++;
        }

        /// <summary>
        /// Inserta un elemento en una posición específica desplazando los elementos posteriores hacia la derecha.
        /// </summary>
        /// <param name="indice">Índice de inserción (entre 0 y <see cref="Cantidad"/>).</param>
        /// <param name="elemento">Elemento a insertar.</param>
        /// <exception cref="ArgumentOutOfRangeException">Se lanza si el índice está fuera de rango.</exception>
        /// <exception cref="ArgumentNullException">Se lanza si el elemento es nulo.</exception>
        public void InsertarEn(int indice, T elemento)
        {
            if (indice < 0 || indice > _cantidad)
                throw new ArgumentOutOfRangeException(
                    nameof(indice),
                    $"El índice de inserción {indice} está fuera del rango [0, {_cantidad}].");

            if (elemento is null)
                throw new ArgumentNullException(nameof(elemento), "No se permiten elementos nulos.");

            AsegurarCapacidad(_cantidad + 1);

            for (int i = _cantidad; i > indice; i--)
            {
                _elementos[i] = _elementos[i - 1];
            }

            _elementos[indice] = elemento;
            _cantidad++;
        }

        /// <summary>
        /// Elimina y retorna el elemento en el índice especificado, desplazando los elementos posteriores
        /// y liberando la referencia residual.
        /// </summary>
        /// <param name="indice">Índice del elemento a eliminar.</param>
        /// <returns>Elemento eliminado.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Se lanza si el índice está fuera de rango.</exception>
        public T EliminarEn(int indice)
        {
            ValidarIndice(indice);

            T eliminado = _elementos[indice];

            for (int i = indice; i < _cantidad - 1; i++)
            {
                _elementos[i] = _elementos[i + 1];
            }

            _cantidad--;
            _elementos[_cantidad] = default!;

            return eliminado;
        }

        /// <summary>
        /// Obtiene el elemento en el índice especificado en tiempo O(1).
        /// </summary>
        /// <param name="indice">Índice base cero.</param>
        /// <returns>Elemento encontrado.</returns>
        public T Obtener(int indice) => this[indice];

        /// <summary>
        /// Busca la primera ocurrencia de un elemento mediante búsqueda secuencial.
        /// </summary>
        /// <param name="elemento">Elemento a localizar.</param>
        /// <returns>Índice del elemento o -1 si no se encuentra.</returns>
        public int BuscarIndice(T elemento)
        {
            if (elemento is null)
                return -1;

            for (int i = 0; i < _cantidad; i++)
            {
                if (Equals(_elementos[i], elemento))
                    return i;
            }

            return -1;
        }

        /// <summary>
        /// Determina si el elemento existe dentro del arreglo dinámico.
        /// </summary>
        /// <param name="elemento">Elemento a verificar.</param>
        /// <returns><c>true</c> si existe; de lo contrario, <c>false</c>.</returns>
        public bool Contiene(T elemento) => BuscarIndice(elemento) >= 0;

        /// <summary>
        /// Libera explícitamente todas las referencias del arreglo y reinicia el contador de elementos.
        /// </summary>
        public void Limpiar()
        {
            for (int i = 0; i < _cantidad; i++)
            {
                _elementos[i] = default!;
            }

            _cantidad = 0;
        }

        private void AsegurarCapacidad(int capacidadRequerida)
        {
            if (capacidadRequerida <= _elementos.Length)
                return;

            int nuevaCapacidad = _elementos.Length * FactorCrecimiento;
            if (nuevaCapacidad < capacidadRequerida)
                nuevaCapacidad = capacidadRequerida;

            T[] nuevoArreglo = new T[nuevaCapacidad];
            for (int i = 0; i < _cantidad; i++)
            {
                nuevoArreglo[i] = _elementos[i];
                _elementos[i] = default!;
            }

            _elementos = nuevoArreglo;
            TotalRedimensionamientos++;
        }

        private void ValidarIndice(int indice)
        {
            if (indice < 0 || indice >= _cantidad)
                throw new ArgumentOutOfRangeException(
                    nameof(indice),
                    $"El índice {indice} está fuera del rango [0, {_cantidad - 1}].");
        }
    }
}
