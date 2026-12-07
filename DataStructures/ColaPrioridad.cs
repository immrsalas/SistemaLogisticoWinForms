namespace SistemaLogisticoWinForms.DataStructures
{
    /// <summary>
    /// Cola de prioridad implementada desde cero mediante un Montículo Binario (Min-Heap)
    /// sobre un arreglo dinámico manual, garantizando orden FIFO ante igual prioridad.
    /// </summary>
    /// <typeparam name="T">Tipo de dato almacenado en la cola.</typeparam>
    public sealed class ColaPrioridad<T>
    {
        private struct EntradaHeap
        {
            public T Valor;
            public int Prioridad;
            public long Secuencia;
        }

        private const int CapacidadInicialPorDefecto = 8;
        private const int FactorCrecimiento = 2;

        private EntradaHeap[] _heap;
        private int _cantidad;
        private long _secuenciaGlobal;

        /// <summary>
        /// Cantidad actual de elementos en la cola de prioridad.
        /// </summary>
        public int Cantidad => _cantidad;

        /// <summary>
        /// Capacidad física actual del arreglo interno del montículo.
        /// </summary>
        public int Capacidad => _heap.Length;

        /// <summary>
        /// Indica si la cola de prioridad no contiene elementos.
        /// </summary>
        public bool EstaVacia => _cantidad == 0;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="ColaPrioridad{T}"/>.
        /// </summary>
        /// <param name="capacidadInicial">Capacidad inicial del arreglo interno (por defecto 8).</param>
        /// <exception cref="ArgumentOutOfRangeException">Se lanza si la capacidad inicial es menor o igual a cero.</exception>
        public ColaPrioridad(int capacidadInicial = CapacidadInicialPorDefecto)
        {
            if (capacidadInicial <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(capacidadInicial),
                    "La capacidad inicial debe ser mayor que cero.");

            _heap = new EntradaHeap[capacidadInicial];
            _cantidad = 0;
            _secuenciaGlobal = 0;
        }

        /// <summary>
        /// Inserta un elemento con una prioridad entera (menor valor = mayor prioridad) en tiempo O(log n).
        /// Ante igual prioridad, respeta el orden de llegada (FIFO).
        /// </summary>
        /// <param name="elemento">Elemento a encolar.</param>
        /// <param name="prioridad">Prioridad numérica (por ejemplo, 1 = Express, 2 = Estándar).</param>
        /// <exception cref="ArgumentNullException">Se lanza si el elemento es nulo.</exception>
        public void Encolar(T elemento, int prioridad)
        {
            if (elemento is null)
                throw new ArgumentNullException(nameof(elemento), "No se permiten elementos nulos en la cola de prioridad.");

            AsegurarCapacidad(_cantidad + 1);

            _heap[_cantidad] = new EntradaHeap
            {
                Valor = elemento,
                Prioridad = prioridad,
                Secuencia = _secuenciaGlobal++
            };

            Flotar(_cantidad);
            _cantidad++;
        }

        /// <summary>
        /// Extrae y devuelve el elemento de mayor prioridad (menor clave numérica) en tiempo O(log n).
        /// </summary>
        /// <returns>El elemento prioritario al frente de la cola.</returns>
        /// <exception cref="InvalidOperationException">Se lanza cuando la cola está vacía.</exception>
        public T Desencolar()
        {
            if (EstaVacia)
                throw new InvalidOperationException("La ColaPrioridad está vacía; no hay elementos para desencolar.");

            T raiz = _heap[0].Valor;
            _cantidad--;

            if (_cantidad > 0)
            {
                _heap[0] = _heap[_cantidad];
                _heap[_cantidad] = default;
                Hundir(0);
            }
            else
            {
                _heap[0] = default;
            }

            return raiz;
        }

        /// <summary>
        /// Consulta el elemento de mayor prioridad sin extraerlo, en tiempo O(1).
        /// </summary>
        /// <returns>Elemento ubicado en la raíz del montículo.</returns>
        /// <exception cref="InvalidOperationException">Se lanza cuando la cola está vacía.</exception>
        public T VerFrente()
        {
            if (EstaVacia)
                throw new InvalidOperationException("La ColaPrioridad está vacía.");

            return _heap[0].Valor;
        }

        /// <summary>
        /// Devuelve un arreglo con todos los elementos ordenados según su orden real de despacho
        /// (prioridad + FIFO) sin modificar ni destruir el montículo original.
        /// </summary>
        /// <returns>Arreglo de elementos en orden de salida.</returns>
        public T[] ObtenerElementosOrdenados()
        {
            if (_cantidad == 0)
                return [];

            // Clonamos manualmente el arreglo interno en un montículo temporal
            EntradaHeap[] copia = new EntradaHeap[_cantidad];
            for (int i = 0; i < _cantidad; i++)
            {
                copia[i] = _heap[i];
            }

            T[] resultado = new T[_cantidad];
            int restante = _cantidad;

            for (int i = 0; i < resultado.Length; i++)
            {
                resultado[i] = copia[0].Valor;
                restante--;
                if (restante > 0)
                {
                    copia[0] = copia[restante];
                    copia[restante] = default;
                    HundirEnArreglo(copia, restante, 0);
                }
            }

            return resultado;
        }

        /// <summary>
        /// Libera explícitamente todas las referencias del montículo y reinicia la cola.
        /// </summary>
        public void Limpiar()
        {
            for (int i = 0; i < _cantidad; i++)
            {
                _heap[i] = default;
            }

            _cantidad = 0;
            _secuenciaGlobal = 0;
        }

        private void AsegurarCapacidad(int capacidadRequerida)
        {
            if (capacidadRequerida <= _heap.Length)
                return;

            int nuevaCapacidad = _heap.Length * FactorCrecimiento;
            if (nuevaCapacidad < capacidadRequerida)
                nuevaCapacidad = capacidadRequerida;

            EntradaHeap[] nuevoHeap = new EntradaHeap[nuevaCapacidad];
            for (int i = 0; i < _cantidad; i++)
            {
                nuevoHeap[i] = _heap[i];
                _heap[i] = default;
            }

            _heap = nuevoHeap;
        }

        private void Flotar(int indice)
        {
            while (indice > 0)
            {
                int padre = (indice - 1) / 2;
                if (EsMenor(_heap[indice], _heap[padre]))
                {
                    EntradaHeap temp = _heap[indice];
                    _heap[indice] = _heap[padre];
                    _heap[padre] = temp;
                    indice = padre;
                }
                else
                {
                    break;
                }
            }
        }

        private void Hundir(int indice)
        {
            HundirEnArreglo(_heap, _cantidad, indice);
        }

        private static void HundirEnArreglo(EntradaHeap[] arreglo, int limite, int indice)
        {
            while (true)
            {
                int hijoIzq = 2 * indice + 1;
                int hijoDer = 2 * indice + 2;
                int menor = indice;

                if (hijoIzq < limite && EsMenor(arreglo[hijoIzq], arreglo[menor]))
                    menor = hijoIzq;

                if (hijoDer < limite && EsMenor(arreglo[hijoDer], arreglo[menor]))
                    menor = hijoDer;

                if (menor == indice)
                    break;

                EntradaHeap temp = arreglo[indice];
                arreglo[indice] = arreglo[menor];
                arreglo[menor] = temp;
                indice = menor;
            }
        }

        private static bool EsMenor(in EntradaHeap a, in EntradaHeap b)
        {
            if (a.Prioridad != b.Prioridad)
                return a.Prioridad < b.Prioridad;

            return a.Secuencia < b.Secuencia;
        }
    }
}
