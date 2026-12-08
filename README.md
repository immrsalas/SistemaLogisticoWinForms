# Sistema de Gestión Logística y Ruteo Dinámico de Envíos

Aplicación de escritorio en **C# (.NET 10 Windows Forms)** desarrollada con un doble enfoque en **Estructura de Datos** e **Ingeniería de Software**. Modela el ciclo completo de recepción de paquetería, despacho prioritario a flota vehicular, auditoría transaccional con reversión (Undo), indexación de alta velocidad por número de guía, ruteo óptimo sobre grafo ponderado dirigido y análisis empírico de algoritmos de ordenamiento.

---

## Regla Estricta de Arquitectura

- **Cero colecciones genéricas nativas de .NET**: Está prohibido el uso de `List<T>`, `Stack<T>`, `Queue<T>`, `PriorityQueue<T, P>`, `Dictionary<K, V>`, `HashSet<T>`, `LinkedList<T>`, `SortedDictionary<K, V>`, `ArrayList`, `Array.Sort` o LINQ (`OrderBy`).
- Toda estructura de datos y algoritmo está implementado **desde cero** mediante arreglos primitivos (`T[]`) con redimensionamiento manual controlado o nodos enlazados propios con liberación explícita de referencias (`default!` / `null`).
- **Principios SOLID y Encapsulamiento**:
  - **Responsabilidad Única (SRP)**: Separación en `Domain/Entities`, `Domain/Enums`, `Domain/Interfaces`, `DataStructures`, `Services` y `UI`.
  - **Inversión de Dependencias (DIP)**: `Form1` interactúa con los servicios a través de contratos (`IRecepcionService`, `IDespachoService`, `IIndexacionService`, `IRuteoService`, `IBenchmarkOrdenamientoService`).
  - **Programación Defensiva**: Validación de invariantes en constructores y métodos mediante `ArgumentNullException`, `ArgumentException`, `ArgumentOutOfRangeException`, `OverflowException`, `InvalidOperationException` y `KeyNotFoundException`.

---

## Estructura del Proyecto

```text
SistemaLogisticoWinForms/
├── DataStructures/          # TDAs y algoritmos implementados desde cero
│   ├── ArregloDinamico.cs
│   ├── BufferEstatico.cs
│   ├── ColaPrioridad.cs
│   ├── GrafoLogistico.cs
│   ├── OrdenamientoLogistico.cs
│   ├── Pila.cs
│   └── TablaHashPaquetes.cs
├── Domain/
│   ├── Entities/            # Cliente, Paquete, Pedido, Vehiculo, NodoDistribucion, AristaVial, etc.
│   ├── Enums/               # TipoPrioridad, EstadoPedido, TipoNodoLogistico, CriterioOptimizacionRuta, etc.
│   └── Interfaces/          # Contratos de servicios
├── Services/                # Lógica de aplicación, benchmarks y suite de pruebas
│   ├── RecepcionService.cs
│   ├── ServicioBenchmarkOrdenamiento.cs
│   ├── ServicioDespacho.cs
│   ├── ServicioIndexacionBusqueda.cs
│   ├── ServicioRuteoDijkstra.cs
│   └── SuitePruebasSistema.cs
├── UI/
│   └── EstilosUI.cs         # Paleta visual y estilos uniformes para WinForms
├── Form1.cs                 # Interfaz principal con 6 pestañas funcionales
└── README.md
```

---

## Estructuras de Datos y Algoritmos Implementados

| TDA / Algoritmo | Implementación Propia | Complejidad | Aplicación en el Sistema |
| :--- | :--- | :--- | :--- |
| **`BufferEstatico<T>`** | Buffer circular de capacidad fija sobre `T[]` con punteros `_cabeza` y `_cola` | $O(1)$ encolar/desencolar | Recepción inicial con control de `OverflowException` y subdesbordamiento (`InvalidOperationException`). |
| **`ArregloDinamico<T>`** | Arreglo sobre `T[]` con crecimiento manual $2\times$ y limpieza de referencias | $O(1)$ acceso indexado | Almacenamiento dinámico de pedidos transferidos desde el buffer. |
| **`ColaPrioridad<T>`** | Montículo Binario (Min-Heap) sobre `EntradaHeap[]` con secuencia FIFO | $O(\log n)$ insertar/extraer | Despacho de pedidos: `Express` (1) antes que `Estandar` (2), respetando orden de llegada. |
| **`Pila<T>`** | Nodos enlazados propios (`NodoPila<T>`) con referencia `Top` | $O(1)$ Push/Pop/Peek | Bitácora transaccional LIFO (`RegistroAuditoria`) y reversión **Undo** (estado + descarga de vehículo). |
| **`TablaHashPaquetes`** | Arreglo de cubetas con hash **FNV-1a**, encadenamiento (`NodoHash`) y rehash primo al superar factor de carga `0.75` | $O(1)$ promedio | Indexación por `NumeroGuia` normalizado, contrastada con búsqueda secuencial $O(n)$ mediante `Stopwatch`. |
| **`GrafoLogistico` + Dijkstra** | Vértices indexados + listas de adyacencia (`NodoVertice` / `NodoArista`), Min-Heap propio y **reconstrucción recursiva** | $O((V + E)\log V)$ | Red vial dirigida ponderada con optimización por `DistanciaKm`, `TiempoMinutos` o `Costo` y visualización gráfica GDI+. |
| **`OrdenamientoLogistico`** | **QuickSort** con pivote Mediana de Tres y recursión en la partición menor + **InsertionSort** | $O(n \log n)$ vs $O(n^2)$ | Ordenamiento multi-criterio (`PesoKg`, `Prioridad`, `NumeroGuia`, `CodigoPostalDestino`) y benchmarks empíricos en 10k, 50k y 100k registros (`Aleatorio`, `YaOrdenado`, `Inverso`). |

---

## Compilación y Ejecución

### Requisitos
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (Target: `net10.0-windows`)
- Windows (Windows Forms) o Visual Studio 2022 / 2026.

### Desde la terminal (CLI)
```powershell
dotnet build
dotnet run
```

### Desde Visual Studio
1. Abrir `SistemaLogisticoWinForms.slnx`.
2. Establecer `SistemaLogisticoWinForms` como proyecto de inicio.
3. Presionar `F5` (Depurar) o `Ctrl+F5` (Iniciar sin depurar).

---

## Suite de Pruebas y Casos Borde (Pestaña 6)

La clase `SuitePruebasSistema` ejecuta pruebas unitarias y de integración verificables directamente desde la pestaña **`6. Pruebas y Casos Borde`**, validando:
1. **Entidades de Dominio**: rechazo de cadenas vacías, pesos $\le 0$ y aristas con distancia o costo negativo.
2. **`BufferEstatico<T>`**: `OverflowException` al exceder capacidad, `InvalidOperationException` al extraer en vacío y comportamiento circular (*wrap-around*).
3. **`ArregloDinamico<T>`**: crecimiento manual $2\times$, desplazamiento en `EliminarEn` y `ArgumentOutOfRangeException` en índices inválidos.
4. **`ColaPrioridad<T>` y `Pila<T>`**: prioridad `Express` sobre `Estandar` con desempate FIFO, orden LIFO y excepciones en `Pop`/`Peek`/`Desencolar` cuando están vacíos.
5. **Flota y Auditoría (`ServicioDespacho`)**: rechazo por sobrepeso en `Vehiculo` sin perder el pedido de la cola y reversión completa con `Pila.Pop()`.
6. **`TablaHashPaquetes`**: normalización de guías, rechazo de duplicados y manejo de guías inexistentes.
7. **`GrafoLogistico` y Dijkstra**: detección de nodo aislado inalcanzable (`DOM-AISLADO`), ruta reflexiva ($0$ tramos), nodo inexistente (`KeyNotFoundException`) y grafo vacío.
8. **`OrdenamientoLogistico` (`QuickSort`)**: arreglo nulo (`ArgumentNullException`), arreglo vacío, arreglo de 1 elemento y verificación post-condición de ordenamiento.
