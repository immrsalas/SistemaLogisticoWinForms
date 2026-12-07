using SistemaLogisticoWinForms.DataStructures;
using SistemaLogisticoWinForms.Domain.Entities;
using SistemaLogisticoWinForms.Domain.Enums;
using SistemaLogisticoWinForms.Domain.Interfaces;

namespace SistemaLogisticoWinForms.Services
{
    /// <summary>
    /// Servicio de ruteo óptimo basado en el algoritmo de Dijkstra sobre un <see cref="GrafoLogistico"/>,
    /// con montículo mínimo propio y reconstrucción recursiva explícita de rutas.
    /// </summary>
    public sealed class ServicioRuteoDijkstra : IRuteoService
    {
        private struct EntradaDijkstra
        {
            public int IndiceVertice;
            public double CostoAcumulado;
        }

        /// <summary>
        /// Montículo binario mínimo interno para selección O(log V) del siguiente vértice en Dijkstra.
        /// </summary>
        private sealed class MinHeapDijkstra
        {
            private EntradaDijkstra[] _datos;
            private int _cantidad;

            public bool EstaVacio => _cantidad == 0;

            public MinHeapDijkstra(int capacidadInicial = 16)
            {
                _datos = new EntradaDijkstra[capacidadInicial];
                _cantidad = 0;
            }

            public void Encolar(int indiceVertice, double costoAcumulado)
            {
                if (_cantidad == _datos.Length)
                {
                    EntradaDijkstra[] nuevo = new EntradaDijkstra[_datos.Length * 2];
                    for (int i = 0; i < _cantidad; i++)
                        nuevo[i] = _datos[i];
                    _datos = nuevo;
                }

                _datos[_cantidad] = new EntradaDijkstra
                {
                    IndiceVertice = indiceVertice,
                    CostoAcumulado = costoAcumulado
                };
                Flotar(_cantidad);
                _cantidad++;
            }

            public EntradaDijkstra Desencolar()
            {
                EntradaDijkstra raiz = _datos[0];
                _cantidad--;
                if (_cantidad > 0)
                {
                    _datos[0] = _datos[_cantidad];
                    Hundir(0);
                }

                return raiz;
            }

            private void Flotar(int i)
            {
                while (i > 0)
                {
                    int padre = (i - 1) / 2;
                    if (_datos[i].CostoAcumulado < _datos[padre].CostoAcumulado)
                    {
                        (_datos[i], _datos[padre]) = (_datos[padre], _datos[i]);
                        i = padre;
                    }
                    else
                    {
                        break;
                    }
                }
            }

            private void Hundir(int i)
            {
                while (true)
                {
                    int izq = 2 * i + 1;
                    int der = 2 * i + 2;
                    int menor = i;

                    if (izq < _cantidad && _datos[izq].CostoAcumulado < _datos[menor].CostoAcumulado)
                        menor = izq;
                    if (der < _cantidad && _datos[der].CostoAcumulado < _datos[menor].CostoAcumulado)
                        menor = der;

                    if (menor == i)
                        break;

                    (_datos[i], _datos[menor]) = (_datos[menor], _datos[i]);
                    i = menor;
                }
            }
        }

        /// <inheritdoc />
        public GrafoLogistico Grafo { get; }

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="ServicioRuteoDijkstra"/> con la red inicial precargada.
        /// </summary>
        public ServicioRuteoDijkstra()
        {
            Grafo = new GrafoLogistico();
            CargarRedInicial();
        }

        /// <inheritdoc />
        public void CargarRedInicial()
        {
            Grafo.Limpiar();

            // Nodos de la red logística inicial
            Grafo.AgregarNodo(new NodoDistribucion("ALM-CENTRAL", "Almacén Central Metropolitano", TipoNodoLogistico.AlmacenCentral, "Av. Industrial 100"));
            Grafo.AgregarNodo(new NodoDistribucion("ACO-NORTE", "Centro de Acopio Norte", TipoNodoLogistico.CentroAcopio, "Blvd. Norte 240"));
            Grafo.AgregarNodo(new NodoDistribucion("ACO-ESTE", "Centro de Acopio Este (Autopista)", TipoNodoLogistico.CentroAcopio, "Carretera Este km 8"));
            Grafo.AgregarNodo(new NodoDistribucion("ACO-SUR", "Centro de Acopio Sur", TipoNodoLogistico.CentroAcopio, "Av. Sur 510"));
            Grafo.AgregarNodo(new NodoDistribucion("DOM-001", "Domicilio Zona Residencial 1", TipoNodoLogistico.DomicilioEntrega, "Calle Roble 45"));
            Grafo.AgregarNodo(new NodoDistribucion("DOM-002", "Domicilio Parque Tecnológico", TipoNodoLogistico.DomicilioEntrega, "Av. Innovación 300"));
            Grafo.AgregarNodo(new NodoDistribucion("DOM-003", "Domicilio Zona Sur", TipoNodoLogistico.DomicilioEntrega, "Paseo del Valle 88"));
            Grafo.AgregarNodo(new NodoDistribucion("DOM-AISLADO", "Domicilio Remoto (Sin Conexión)", TipoNodoLogistico.DomicilioEntrega, "Camino Rural s/n"));

            // Aristas viales diseñadas para evidenciar distintos caminos óptimos según criterio:
            // Ruta vía ACO-NORTE -> menor DistanciaKm
            Grafo.AgregarOActualizarArista(new AristaVial("ALM-CENTRAL", "ACO-NORTE", 10.0, 40.0, 85.00m));
            Grafo.AgregarOActualizarArista(new AristaVial("ACO-NORTE", "DOM-001", 14.0, 45.0, 75.00m));
            Grafo.AgregarOActualizarArista(new AristaVial("ACO-NORTE", "DOM-002", 16.0, 35.0, 90.00m));

            // Ruta vía ACO-ESTE -> menor TiempoMinutos (autopista rápida con peaje)
            Grafo.AgregarOActualizarArista(new AristaVial("ALM-CENTRAL", "ACO-ESTE", 18.0, 14.0, 180.00m));
            Grafo.AgregarOActualizarArista(new AristaVial("ACO-ESTE", "DOM-001", 14.0, 12.0, 160.00m));
            Grafo.AgregarOActualizarArista(new AristaVial("ACO-ESTE", "DOM-002", 15.0, 13.0, 175.00m));

            // Ruta vía ACO-SUR -> menor Costo ($)
            Grafo.AgregarOActualizarArista(new AristaVial("ALM-CENTRAL", "ACO-SUR", 19.0, 38.0, 40.00m));
            Grafo.AgregarOActualizarArista(new AristaVial("ACO-SUR", "DOM-001", 20.0, 36.0, 45.00m));
            Grafo.AgregarOActualizarArista(new AristaVial("ACO-SUR", "DOM-003", 12.0, 22.0, 35.00m));

            // Conexiones transversales entre centros y destinos
            Grafo.AgregarOActualizarArista(new AristaVial("ACO-NORTE", "ACO-ESTE", 11.0, 18.0, 65.00m));
            Grafo.AgregarOActualizarArista(new AristaVial("ACO-SUR", "ACO-ESTE", 21.0, 28.0, 70.00m));
            Grafo.AgregarOActualizarArista(new AristaVial("DOM-001", "DOM-002", 9.0, 16.0, 30.00m));
            Grafo.AgregarOActualizarArista(new AristaVial("DOM-003", "DOM-002", 24.0, 34.0, 55.00m));
        }

        /// <inheritdoc />
        public ResultadoRutaOptima CalcularRutaOptima(
            string origenId,
            string destinoId,
            CriterioOptimizacionRuta criterio)
        {
            if (Grafo.EstaVacio)
                throw new InvalidOperationException("El grafo logístico está vacío; agregue nodos antes de calcular rutas.");

            if (string.IsNullOrWhiteSpace(origenId))
                throw new ArgumentException("Debe seleccionar un nodo de origen.", nameof(origenId));
            if (string.IsNullOrWhiteSpace(destinoId))
                throw new ArgumentException("Debe seleccionar un nodo de destino.", nameof(destinoId));

            int n = Grafo.CantidadNodos;
            int idxOrigen = Grafo.BuscarIndiceVertice(origenId);
            if (idxOrigen < 0)
                throw new KeyNotFoundException($"El nodo origen '{origenId}' no existe en la red logística.");

            int idxDestino = Grafo.BuscarIndiceVertice(destinoId);
            if (idxDestino < 0)
                throw new KeyNotFoundException($"El nodo destino '{destinoId}' no existe en la red logística.");

            NodoDistribucion nodoOrigen = Grafo.ObtenerVerticeEn(idxOrigen).Datos;
            NodoDistribucion nodoDestino = Grafo.ObtenerVerticeEn(idxDestino).Datos;

            // Caso borde: origen igual a destino
            if (idxOrigen == idxDestino)
            {
                return new ResultadoRutaOptima(
                    nodoOrigen.Id,
                    nodoDestino.Id,
                    criterio,
                    true,
                    0.0,
                    0.0,
                    0.0m,
                    [nodoOrigen],
                    [],
                    "El nodo origen coincide con el destino (0 tramos requeridos).");
            }

            // Caso borde: grafo sin aristas
            if (Grafo.CantidadAristas == 0)
            {
                return new ResultadoRutaOptima(
                    nodoOrigen.Id,
                    nodoDestino.Id,
                    criterio,
                    false,
                    0.0,
                    0.0,
                    0.0m,
                    [],
                    [],
                    "La red logística no contiene aristas viales; no existe camino disponible.");
            }

            double[] distancias = new double[n];
            int[] predecesores = new int[n];
            bool[] visitados = new bool[n];
            AristaVial?[] aristaPrevia = new AristaVial?[n];

            for (int i = 0; i < n; i++)
            {
                distancias[i] = double.PositiveInfinity;
                predecesores[i] = -1;
                visitados[i] = false;
                aristaPrevia[i] = null;
            }

            distancias[idxOrigen] = 0.0;
            MinHeapDijkstra cola = new(n);
            cola.Encolar(idxOrigen, 0.0);

            while (!cola.EstaVacio)
            {
                EntradaDijkstra actual = cola.Desencolar();
                int u = actual.IndiceVertice;

                if (visitados[u])
                    continue;

                visitados[u] = true;

                if (u == idxDestino)
                    break;

                NodoArista? nodoArista = Grafo.ObtenerVerticeEn(u).PrimeraArista;
                while (nodoArista is not null)
                {
                    AristaVial arista = nodoArista.Arista;
                    int v = Grafo.BuscarIndiceVertice(arista.DestinoId);

                    if (v >= 0 && !visitados[v])
                    {
                        double peso = ObtenerPeso(arista, criterio);
                        double nuevaDistancia = distancias[u] + peso;

                        if (nuevaDistancia < distancias[v])
                        {
                            distancias[v] = nuevaDistancia;
                            predecesores[v] = u;
                            aristaPrevia[v] = arista;
                            cola.Encolar(v, nuevaDistancia);
                        }
                    }

                    nodoArista = nodoArista.Siguiente;
                }
            }

            // Caso borde: destino inalcanzable / grafo desconectado
            if (double.IsPositiveInfinity(distancias[idxDestino]))
            {
                return new ResultadoRutaOptima(
                    nodoOrigen.Id,
                    nodoDestino.Id,
                    criterio,
                    false,
                    0.0,
                    0.0,
                    0.0m,
                    [],
                    [],
                    $"Destino inalcanzable: no existe ruta dirigida desde '{nodoOrigen.Id}' hasta '{nodoDestino.Id}'.");
            }

            // Reconstrucción recursiva explícita de la secuencia de vértices
            ArregloDinamico<int> indicesRuta = new(n);
            ReconstruirRutaRecursiva(predecesores, idxDestino, indicesRuta);

            NodoDistribucion[] secuenciaNodos = new NodoDistribucion[indicesRuta.Cantidad];
            AristaVial[] tramos = new AristaVial[indicesRuta.Cantidad - 1];

            double distanciaTotal = 0.0;
            double tiempoTotal = 0.0;
            decimal costoTotal = 0.0m;

            for (int i = 0; i < indicesRuta.Cantidad; i++)
            {
                int idxVertice = indicesRuta[i];
                secuenciaNodos[i] = Grafo.ObtenerVerticeEn(idxVertice).Datos;

                if (i > 0)
                {
                    AristaVial tramo = aristaPrevia[idxVertice]!;
                    tramos[i - 1] = tramo;
                    distanciaTotal += tramo.DistanciaKm;
                    tiempoTotal += tramo.TiempoMinutos;
                    costoTotal += tramo.Costo;
                }
            }

            return new ResultadoRutaOptima(
                nodoOrigen.Id,
                nodoDestino.Id,
                criterio,
                true,
                distanciaTotal,
                tiempoTotal,
                costoTotal,
                secuenciaNodos,
                tramos,
                $"Ruta óptima calculada exitosamente ({tramos.Length} tramo(s)).");
        }

        /// <summary>
        /// Reconstruye recursivamente la ruta más corta desde el nodo origen hasta <paramref name="indiceActual"/>
        /// siguiendo el arreglo de predecesores.
        /// </summary>
        private static void ReconstruirRutaRecursiva(
            int[] predecesores,
            int indiceActual,
            ArregloDinamico<int> rutaIndices)
        {
            if (indiceActual < 0)
                return;

            ReconstruirRutaRecursiva(predecesores, predecesores[indiceActual], rutaIndices);
            rutaIndices.Agregar(indiceActual);
        }

        private static double ObtenerPeso(AristaVial arista, CriterioOptimizacionRuta criterio) =>
            criterio switch
            {
                CriterioOptimizacionRuta.DistanciaKm => arista.DistanciaKm,
                CriterioOptimizacionRuta.TiempoMinutos => arista.TiempoMinutos,
                CriterioOptimizacionRuta.Costo => (double)arista.Costo,
                _ => arista.DistanciaKm
            };
    }
}
