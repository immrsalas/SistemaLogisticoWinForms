namespace SistemaLogisticoWinForms.DataStructures
{
    /// <summary>
    /// Buffer circular estático de capacidad fija implementado desde cero sobre un arreglo primitivo <typeparamref name="T"/>[].
    /// Garantiza operaciones O(1) con control explícito de desbordamiento y subdesbordamiento.
    /// </summary>
    /// <typeparam name="T">Tipo de dato almacenado en el buffer.</typeparam>
    public sealed class BufferEstatico<T>
    {
        private readonly T[] _elementos;
        private int _cabeza;
        private int _cola;
        private int _cantidad;

        /// <summary>
        /// Capacidad máxima fija del buffer.
        /// </summary>
        public int Capacidad => _elementos.Length;

        /// <summary>
        /// Cantidad actual de elementos almacenados en el buffer.
        /// </summary>
        public int Cantidad => _cantidad;

        /// <summary>
        /// Cantidad de espacios libres disponibles antes de alcanzar la capacidad máxima.
        /// </summary>
        public int EspacioDisponible => _elementos.Length - _cantidad;

        /// <summary>
        /// Indica si el buffer no contiene elementos.
        /// </summary>
        public bool EstaVacio => _cantidad == 0;

        /// <summary>
        /// Indica si el buffer alcanzó su capacidad máxima.
        /// </summary>
        public bool EstaLleno => _cantidad == _elementos.Length;

        /// <summary>
        /// Índice físico actual del frente (cabeza) en el arreglo circular.
        /// </summary>
        public int IndiceCabeza => _cabeza;

        /// <summary>
        /// Índice físico actual de inserción (cola) en el arreglo circular.
        /// </summary>
        public int IndiceCola => _cola;

        /// <summary>
        /// Porcentaje de ocupación actual del buffer (0 a 100).
        /// </summary>
        public double PorcentajeUso => _elementos.Length == 0 ? 0.0 : (_cantidad * 100.0) / _elementos.Length;

        /// <summary>
        /// Total histórico de elementos ingresados correctamente al buffer.
        /// </summary>
        public long TotalEncolados { get; private set; }

        /// <summary>
        /// Total histórico de elementos extraídos del buffer.
        /// </summary>
        public long TotalDesencolados { get; private set; }

        /// <summary>
        /// Cantidad de intentos fallidos de inserción por desbordamiento.
        /// </summary>
        public long DesbordamientosDetectados { get; private set; }

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="BufferEstatico{T}"/> con capacidad fija.
        /// </summary>
        /// <param name="capacidad">Capacidad máxima del buffer (debe ser mayor a 0).</param>
        /// <exception cref="ArgumentOutOfRangeException">Se lanza si la capacidad es menor o igual a cero.</exception>
        public BufferEstatico(int capacidad)
        {
            if (capacidad <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacidad), "La capacidad del buffer debe ser mayor que cero.");

            _elementos = new T[capacidad];
            _cabeza = 0;
            _cola = 0;
            _cantidad = 0;
        }

        /// <summary>
        /// Inserta un elemento al final del buffer circular en tiempo O(1).
        /// </summary>
        /// <param name="elemento">Elemento a insertar.</param>
        /// <exception cref="ArgumentNullException">Se lanza si el elemento es nulo.</exception>
        /// <exception cref="OverflowException">Se lanza cuando el buffer está lleno.</exception>
        public void Encolar(T elemento)
        {
            if (elemento is null)
                throw new ArgumentNullException(nameof(elemento), "No se permiten elementos nulos en el buffer.");

            if (EstaLleno)
            {
                DesbordamientosDetectados++;
                throw new OverflowException(
                    $"Desbordamiento de BufferEstático: capacidad máxima ({Capacidad}) alcanzada.");
            }

            _elementos[_cola] = elemento;
            _cola = (_cola + 1) % _elementos.Length;
            _cantidad++;
            TotalEncolados++;
        }

        /// <summary>
        /// Extrae y devuelve el elemento ubicado al frente del buffer circular en tiempo O(1),
        /// liberando explícitamente su referencia interna.
        /// </summary>
        /// <returns>El elemento más antiguo del buffer.</returns>
        /// <exception cref="InvalidOperationException">Se lanza cuando el buffer está vacío (subdesbordamiento).</exception>
        public T Desencolar()
        {
            if (EstaVacio)
                throw new InvalidOperationException(
                    "Subdesbordamiento de BufferEstático: no existen elementos para extraer.");

            T elemento = _elementos[_cabeza];
            _elementos[_cabeza] = default!;
            _cabeza = (_cabeza + 1) % _elementos.Length;
            _cantidad--;
            TotalDesencolados++;

            return elemento;
        }

        /// <summary>
        /// Consulta el elemento ubicado al frente del buffer sin extraerlo, en tiempo O(1).
        /// </summary>
        /// <returns>Elemento al frente del buffer.</returns>
        /// <exception cref="InvalidOperationException">Se lanza cuando el buffer está vacío.</exception>
        public T VerFrente()
        {
            if (EstaVacio)
                throw new InvalidOperationException("El BufferEstático está vacío.");

            return _elementos[_cabeza];
        }

        /// <summary>
        /// Obtiene el elemento ubicado en una posición lógica relativa al frente del buffer en tiempo O(1).
        /// </summary>
        /// <param name="indiceLogico">Índice lógico entre 0 y <see cref="Cantidad"/> - 1.</param>
        /// <returns>Elemento en la posición solicitada.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Se lanza si el índice está fuera de rango.</exception>
        public T ObtenerEn(int indiceLogico)
        {
            if (indiceLogico < 0 || indiceLogico >= _cantidad)
                throw new ArgumentOutOfRangeException(
                    nameof(indiceLogico),
                    $"El índice lógico {indiceLogico} está fuera del rango [0, {_cantidad - 1}].");

            int indiceFisico = (_cabeza + indiceLogico) % _elementos.Length;
            return _elementos[indiceFisico];
        }

        /// <summary>
        /// Libera explícitamente todas las referencias almacenadas y reinicia los punteros del buffer.
        /// </summary>
        public void Limpiar()
        {
            for (int i = 0; i < _elementos.Length; i++)
            {
                _elementos[i] = default!;
            }

            _cabeza = 0;
            _cola = 0;
            _cantidad = 0;
        }
    }
}
