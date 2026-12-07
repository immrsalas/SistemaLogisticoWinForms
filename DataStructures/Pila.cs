namespace SistemaLogisticoWinForms.DataStructures
{
    /// <summary>
    /// Nodo enlazado simple utilizado internamente por <see cref="Pila{T}"/>.
    /// </summary>
    /// <typeparam name="T">Tipo de dato almacenado en el nodo.</typeparam>
    public sealed class NodoPila<T>
    {
        /// <summary>
        /// Valor almacenado en el nodo.
        /// </summary>
        public T Valor { get; internal set; }

        /// <summary>
        /// Referencia al nodo inmediatamente inferior en la pila.
        /// </summary>
        public NodoPila<T>? Siguiente { get; internal set; }

        /// <summary>
        /// Inicializa un nuevo nodo de pila.
        /// </summary>
        /// <param name="valor">Dato a almacenar.</param>
        /// <param name="siguiente">Referencia al nodo siguiente.</param>
        internal NodoPila(T valor, NodoPila<T>? siguiente)
        {
            Valor = valor;
            Siguiente = siguiente;
        }
    }

    /// <summary>
    /// Pila LIFO (Last-In, First-Out) implementada desde cero mediante nodos enlazados propios
    /// con gestión explícita de la referencia <see cref="Top"/>.
    /// </summary>
    /// <typeparam name="T">Tipo de dato almacenado en la pila.</typeparam>
    public sealed class Pila<T>
    {
        private NodoPila<T>? _top;
        private int _cantidad;

        /// <summary>
        /// Referencia explícita al nodo en la cima de la pila (o <c>null</c> si está vacía).
        /// </summary>
        public NodoPila<T>? Top => _top;

        /// <summary>
        /// Cantidad actual de elementos almacenados en la pila.
        /// </summary>
        public int Cantidad => _cantidad;

        /// <summary>
        /// Indica si la pila no contiene elementos.
        /// </summary>
        public bool EstaVacia => _top is null;

        /// <summary>
        /// Inserta un elemento en la cima de la pila en tiempo O(1).
        /// </summary>
        /// <param name="elemento">Elemento a apilar.</param>
        /// <exception cref="ArgumentNullException">Se lanza si el elemento es nulo.</exception>
        public void Push(T elemento)
        {
            if (elemento is null)
                throw new ArgumentNullException(nameof(elemento), "No se permiten elementos nulos en la pila.");

            _top = new NodoPila<T>(elemento, _top);
            _cantidad++;
        }

        /// <summary>
        /// Extrae y devuelve el elemento en la cima de la pila en tiempo O(1),
        /// desvinculando explícitamente el nodo extraído.
        /// </summary>
        /// <returns>Elemento ubicado en la cima.</returns>
        /// <exception cref="InvalidOperationException">Se lanza cuando la pila está vacía.</exception>
        public T Pop()
        {
            if (_top is null)
                throw new InvalidOperationException("Subdesbordamiento de Pila: no existen elementos para desapilar.");

            NodoPila<T> nodoExtraido = _top;
            T valor = nodoExtraido.Valor;

            _top = nodoExtraido.Siguiente;
            nodoExtraido.Siguiente = null;
            nodoExtraido.Valor = default!;
            _cantidad--;

            return valor;
        }

        /// <summary>
        /// Consulta el elemento en la cima de la pila sin extraerlo, en tiempo O(1).
        /// </summary>
        /// <returns>Elemento en la cima.</returns>
        /// <exception cref="InvalidOperationException">Se lanza cuando la pila está vacía.</exception>
        public T Peek()
        {
            if (_top is null)
                throw new InvalidOperationException("La Pila está vacía.");

            return _top.Valor;
        }

        /// <summary>
        /// Devuelve el historial completo de la pila en orden LIFO (de la cima hacia la base)
        /// sin modificar la estructura.
        /// </summary>
        /// <returns>Arreglo de elementos ordenados del más reciente al más antiguo.</returns>
        public T[] ObtenerHistorial()
        {
            if (_cantidad == 0)
                return [];

            T[] historial = new T[_cantidad];
            NodoPila<T>? actual = _top;
            int indice = 0;

            while (actual is not null)
            {
                historial[indice++] = actual.Valor;
                actual = actual.Siguiente;
            }

            return historial;
        }

        /// <summary>
        /// Libera explícitamente todos los nodos enlazados y reinicia la pila.
        /// </summary>
        public void Limpiar()
        {
            NodoPila<T>? actual = _top;
            while (actual is not null)
            {
                NodoPila<T>? siguiente = actual.Siguiente;
                actual.Siguiente = null;
                actual.Valor = default!;
                actual = siguiente;
            }

            _top = null;
            _cantidad = 0;
        }
    }
}
