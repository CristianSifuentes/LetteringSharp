// ============================================================================
// Fase 5 — Interfaces y herencia (orgánulos).
// Paso 5: clase abstracta (base común) y llamar a su constructor con : base(...).
// ============================================================================

// Fase 2 — Namespace file-scoped. Fase 3: la carpeta Organulos/ se refleja en el namespace.
namespace Organismo.Biologia.Organulos;

// Fase 5 · Paso 5 — CLASE ABSTRACTA: una clase "a medio hacer" que sirve de BASE para otras.
//   - 'abstract' → no se puede crear directamente:  new Organulo("x")  → error CS0144.
//                  Solo existen sus hijas (Mitocondria, Ribosoma).
//   - A diferencia de una interfaz (Pasos 1-4), SÍ puede tener estado y código:
//     aquí guarda el Nombre una sola vez, en vez de repetirlo en cada orgánulo.
//   - Cumple IOrganulo por todas sus hijas: quien hereda de Organulo ya es un IOrganulo.
// Herencia: 'class Mitocondria : Organulo' → Mitocondria ES UN Organulo y recibe su Nombre.
//
// Primary constructor (Fase 4 · Paso 9): toda hija DEBE pasarle un nombre con : base("...").
// Si una hija no lo hace → error CS7036 (falta el argumento 'nombre').
public abstract class Organulo(string nombre) : IOrganulo
{
    // Fase 5 · Paso 5 — Estado COMPARTIDO por todas las hijas, escrito una sola vez.
    // Antes, Mitocondria y Ribosoma tenían cada una su propio  Nombre => "...".
    public string Nombre { get; } = nombre;
}
