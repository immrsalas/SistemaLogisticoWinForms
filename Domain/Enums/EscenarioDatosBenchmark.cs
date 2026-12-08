namespace SistemaLogisticoWinForms.Domain.Enums
{
    /// <summary>
    /// Define la distribución inicial de los datos de entrada para las pruebas empíricas de ordenamiento.
    /// </summary>
    public enum EscenarioDatosBenchmark
    {
        /// <summary>
        /// Datos generados en orden pseudoaleatorio.
        /// </summary>
        Aleatorio = 0,

        /// <summary>
        /// Datos previamente ordenados según el criterio evaluado.
        /// </summary>
        YaOrdenado = 1,

        /// <summary>
        /// Datos ordenados de forma estrictamente inversa al criterio evaluado.
        /// </summary>
        Inverso = 2
    }
}
