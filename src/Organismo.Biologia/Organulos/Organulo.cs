// ============================================================================
// Fase 5 — Interfaces y herencia (orgánulos).
// Paso 5: clase abstracta (base común) y llamar a su constructor con : base(...).
// Paso 6: método abstracto que cada hija está obligada a implementar (override).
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

    // Fase 5 · Paso 6 — Método ABSTRACTO: solo la firma, sin cuerpo { } (termina en ';').
    // Dice "todo orgánulo funciona", pero no CÓMO: eso lo decide cada hija con 'override'.
    //   - Solo puede existir en una clase abstracta (una clase normal no puede tener huecos).
    //   - Una hija que no lo implemente → error CS0534.
    // Frente a la interfaz: aquí la obligación viene de la BASE, junto con el estado
    // compartido (Nombre) que la interfaz no podía dar.
    public abstract void Funcionar();
}
