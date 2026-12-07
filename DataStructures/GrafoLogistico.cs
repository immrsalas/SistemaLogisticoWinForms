using SistemaLogisticoWinForms.Domain.Entities;

namespace SistemaLogisticoWinForms.DataStructures
{
    /// <summary>
    /// Nodo enlazado de lista de adyacencia que representa una arista vial saliente
    /// dentro de <see cref="GrafoLogistico"/>.
    /// </summary>
    public sealed class NodoArista
    {
        /// <summary>
        /// Información ponderada de la arista vial.
        /// </summary>
        public AristaVial Arista { get; internal set; }

        /// <summary>
        /// Referencia al siguiente nodo de arista en la lista de adyacencia del vértice.
        /// </summary>
        public NodoArista? Siguiente { get; internal set; }

        internal NodoArista(AristaVial arista, NodoArista? siguiente)
        {
            Arista = arista;
            Siguiente = siguiente;
        }
    }

    /// <summary>
    /// Vértice del grafo logístico que encapsula un <see cref="NodoDistribucion"/>
    /// y la cabeza de su lista enlazada de aristas salientes.
    /// </summary>
    public sealed class NodoVertice
    {
        /// <summary>
        /// Datos de dominio del nodo logístico.
        /// </summary>
        public NodoDistribucion Datos { get; }

        /// <summary>
        /// Cabeza de la lista enlazada de aristas dirigidas salientes.
        /// </summary>
        public NodoArista? PrimeraArista { get; internal set; }

        internal NodoVertice(NodoDistribucion datos)
        {
            Datos = datos;
            PrimeraArista = null;
        }
    }

    /// <summary>
    /// Grafo ponderado dirigido implementado desde cero mediante vértices indexados en un
    /// <see cref="ArregloDinamico{T}"/> y listas de adyacencia propias (<see cref="NodoArista"/>).
    /// </summary>
    public sealed class GrafoLogistico
    {
        private readonly ArregloDinamico<NodoVertice> _vertices;
        private int _cantidadAristas;

        /// <summary>
        /// Cantidad actual de nodos (vértices) en el grafo.
        /// </summary>
        public int CantidadNodos => _vertices.Cantidad;

        /// <summary>
        /// Cantidad actual de aristas viales dirigidas en el grafo.
        /// </summary>
        public int CantidadAristas => _cantidadAristas;

        /// <summary>
        /// Indica si el grafo no contiene vértices.
        /// </summary>
        public bool EstaVacio => _vertices.Cantidad == 0;

        /// <summary>
        /// Inicializa una nueva instancia vacía de <see cref="GrafoLogistico"/>.
        /// </summary>
        public GrafoLogistico()
        {
            _vertices = new ArregloDinamico<NodoVertice>(16);
            _cantidadAristas = 0;
        }

        /// <summary>
        /// Agrega un nuevo nodo de distribución al grafo.
        /// </summary>
        /// <param name="nodo">Nodo a registrar.</param>
        /// <exception cref="ArgumentNullException">Se lanza si el nodo es nulo.</exception>
        /// <exception cref="InvalidOperationException">Se lanza si ya existe un nodo con el mismo ID.</exception>
        public void AgregarNodo(NodoDistribucion nodo)
        {
            if (nodo is null)
                throw new ArgumentNullException(nameof(nodo));

            if (BuscarIndiceVertice(nodo.Id) >= 0)
                throw new InvalidOperationException($"Ya existe un nodo con el identificador '{nodo.Id}' en el grafo.");

            _vertices.Agregar(new NodoVertice(nodo));
        }

        /// <summary>
        /// Elimina un nodo del grafo junto con todas sus aristas entrantes y salientes,
        /// liberando explícitamente las referencias enlazadas.
        /// </summary>
        /// <param name="idNodo">Identificador del nodo a eliminar.</param>
        /// <returns><c>true</c> si se eliminó; <c>false</c> si no existía.</returns>
        public bool EliminarNodo(string idNodo)
        {
            if (string.IsNullOrWhiteSpace(idNodo))
                return false;

            string idNorm = idNodo.Trim().ToUpperInvariant();
            int indice = BuscarIndiceVertice(idNorm);
            if (indice < 0)
                return false;

            // 1. Liberar todas las aristas salientes del nodo a eliminar
            NodoVertice verticeEliminado = _vertices[indice];
            NodoArista? saliente = verticeEliminado.PrimeraArista;
            while (saliente is not null)
            {
                NodoArista? siguiente = saliente.Siguiente;
                saliente.Siguiente = null;
                saliente.Arista = null!;
                _cantidadAristas--;
                saliente = siguiente;
            }
            verticeEliminado.PrimeraArista = null;

            // 2. Eliminar aristas entrantes hacia idNorm desde todos los demás vértices
            for (int i = 0; i < _vertices.Cantidad; i++)
            {
                if (i == indice)
                    continue;

                EliminarAristaInterna(_vertices[i], idNorm);
            }

            // 3. Remover vértice del arreglo dinámico
            _vertices.EliminarEn(indice);
            return true;
        }

        /// <summary>
        /// Agrega una arista vial dirigida o actualiza sus pesos si la conexión origen -> destino ya existe.
        /// </summary>
        /// <param name="arista">Arista vial ponderada.</param>
        /// <returns><c>true</c> si se creó una arista nueva; <c>false</c> si se actualizó una existente.</returns>
        public bool AgregarOActualizarArista(AristaVial arista)
        {
            if (arista is null)
                throw new ArgumentNullException(nameof(arista));

            if (string.Equals(arista.OrigenId, arista.DestinoId, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("El nodo de origen y el de destino no pueden ser el mismo en una arista vial.");

            int idxOrigen = BuscarIndiceVertice(arista.OrigenId);
            if (idxOrigen < 0)
                throw new KeyNotFoundException($"El nodo origen '{arista.OrigenId}' no existe en la red logística.");

            int idxDestino = BuscarIndiceVertice(arista.DestinoId);
            if (idxDestino < 0)
                throw new KeyNotFoundException($"El nodo destino '{arista.DestinoId}' no existe en la red logística.");

            NodoVertice origen = _vertices[idxOrigen];
            NodoArista? actual = origen.PrimeraArista;

            while (actual is not null)
            {
                if (string.Equals(actual.Arista.DestinoId, arista.DestinoId, StringComparison.OrdinalIgnoreCase))
                {
                    actual.Arista = arista;
                    return false;
                }

                actual = actual.Siguiente;
            }

            origen.PrimeraArista = new NodoArista(arista, origen.PrimeraArista);
            _cantidadAristas++;
            return true;
        }

        /// <summary>
        /// Indica si existe un nodo con el identificador especificado.
        /// </summary>
        public bool ExisteNodo(string idNodo) => BuscarIndiceVertice(idNodo) >= 0;

        /// <summary>
        /// Obtiene el índice interno (0 .. CantidadNodos - 1) de un nodo por su identificador.
        /// </summary>
        public int BuscarIndiceVertice(string idNodo)
        {
            if (string.IsNullOrWhiteSpace(idNodo))
                return -1;

            string buscado = idNodo.Trim();
            for (int i = 0; i < _vertices.Cantidad; i++)
            {
                if (string.Equals(_vertices[i].Datos.Id, buscado, StringComparison.OrdinalIgnoreCase))
                    return i;
            }

            return -1;
        }

        /// <summary>
        /// Obtiene los datos del vértice en el índice interno especificado.
        /// </summary>
        internal NodoVertice ObtenerVerticeEn(int indice) => _vertices[indice];

        /// <summary>
        /// Devuelve todas las aristas salientes (vecinos directos) de un nodo.
        /// </summary>
        /// <param name="idNodo">Identificador del nodo origen.</param>
        /// <returns>Arreglo de aristas salientes.</returns>
        public AristaVial[] ObtenerVecinos(string idNodo)
        {
            int indice = BuscarIndiceVertice(idNodo);
            if (indice < 0)
                throw new KeyNotFoundException($"El nodo '{idNodo}' no existe en la red logística.");

            NodoVertice vertice = _vertices[indice];
            int conteo = 0;
            NodoArista? actual = vertice.PrimeraArista;
            while (actual is not null)
            {
                conteo++;
                actual = actual.Siguiente;
            }

            if (conteo == 0)
                return [];

            AristaVial[] vecinos = new AristaVial[conteo];
            actual = vertice.PrimeraArista;
            int pos = 0;
            while (actual is not null)
            {
                vecinos[pos++] = actual.Arista;
                actual = actual.Siguiente;
            }

            return vecinos;
        }

        /// <summary>
        /// Devuelve todos los nodos registrados en el grafo.
        /// </summary>
        public NodoDistribucion[] ObtenerNodos()
        {
            if (_vertices.Cantidad == 0)
                return [];

            NodoDistribucion[] nodos = new NodoDistribucion[_vertices.Cantidad];
            for (int i = 0; i < _vertices.Cantidad; i++)
            {
                nodos[i] = _vertices[i].Datos;
            }

            return nodos;
        }

        /// <summary>
        /// Devuelve todas las aristas viales dirigidas del grafo.
        /// </summary>
        public AristaVial[] ObtenerAristas()
        {
            if (_cantidadAristas == 0)
                return [];

            AristaVial[] aristas = new AristaVial[_cantidadAristas];
            int pos = 0;

            for (int i = 0; i < _vertices.Cantidad; i++)
            {
                NodoArista? actual = _vertices[i].PrimeraArista;
                while (actual is not null)
                {
                    aristas[pos++] = actual.Arista;
                    actual = actual.Siguiente;
                }
            }

            return aristas;
        }

        /// <summary>
        /// Libera explícitamente todos los vértices y nodos de adyacencia del grafo.
        /// </summary>
        public void Limpiar()
        {
            for (int i = 0; i < _vertices.Cantidad; i++)
            {
                NodoArista? actual = _vertices[i].PrimeraArista;
                while (actual is not null)
                {
                    NodoArista? siguiente = actual.Siguiente;
                    actual.Siguiente = null;
                    actual.Arista = null!;
                    actual = siguiente;
                }

                _vertices[i].PrimeraArista = null;
            }

            _vertices.Limpiar();
            _cantidadAristas = 0;
        }

        private void EliminarAristaInterna(NodoVertice origen, string destinoId)
        {
            NodoArista? actual = origen.PrimeraArista;
            NodoArista? previo = null;

            while (actual is not null)
            {
                if (string.Equals(actual.Arista.DestinoId, destinoId, StringComparison.OrdinalIgnoreCase))
                {
                    if (previo is null)
                        origen.PrimeraArista = actual.Siguiente;
                    else
                        previo.Siguiente = actual.Siguiente;

                    NodoArista? siguiente = actual.Siguiente;
                    actual.Siguiente = null;
                    actual.Arista = null!;
                    _cantidadAristas--;
                    actual = siguiente;
                    continue;
                }

                previo = actual;
                actual = actual.Siguiente;
            }
        }
    }
}
