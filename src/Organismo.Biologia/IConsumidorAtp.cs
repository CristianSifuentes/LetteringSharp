// ============================================================================
// Fase 5 — Interfaces y herencia.
// Paso 4: una segunda interfaz; una clase puede implementar varias.
// ============================================================================

// Fase 2 — Namespace file-scoped. Está en la raíz (Organismo.Biologia) y no en Organulos
// porque la implementan tipos de carpetas distintas: Ribosoma (orgánulo) y Neurona (célula).
namespace Organismo.Biologia;

// Fase 5 · Paso 4 — Una interfaz agrupa tipos por LO QUE PUEDEN HACER, no por lo que SON.
//   Ribosoma    → IOrganulo + IConsumidorAtp   (orgánulo que consume ATP)
//   Neurona     → IConsumidorAtp               (célula, NO orgánulo, pero también consume ATP)
//   Mitocondria → IOrganulo                    (orgánulo que PRODUCE ATP, no lo consume)
// Una clase puede implementar MUCHAS interfaces (separadas por coma),
// pero heredar de UNA sola clase (Paso 9).
public interface IConsumidorAtp
{
    // Cuánto ATP gasta cada vez que actúa (un impulso, un aminoácido...).
    int AtpPorAccion { get; }
}
