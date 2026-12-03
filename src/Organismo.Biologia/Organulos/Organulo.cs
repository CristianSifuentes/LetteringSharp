// ============================================================================
// Fase 5 — Interfaces y herencia (orgánulos).
// Paso 5: clase abstracta (base común) y llamar a su constructor con : base(...).
// Paso 6: método abstracto que cada hija está obligada a implementar (override).
// Paso 7: método virtual que la hija PUEDE reemplazar (override) y ampliar con base.
// Paso 8: protected, lo que ven la base y sus hijas, pero nadie de fuera.
// Paso 9: herencia SIMPLE: una sola clase base (las interfaces sí pueden ser varias).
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
// Fase 5 · Paso 9 — En C# una clase hereda de UNA sola clase (herencia simple):
//   class Hibrido : Organulo, Neurona { }  → error CS1721 (no puede tener varias clases base).
// Lo que sí puede tener son VARIAS interfaces (Paso 4): Ribosoma : Organulo, IConsumidorAtp.
// Y aunque no se escriba, Organulo hereda de 'object', la raíz de TODOS los tipos de .NET:
// de ahí vienen ToString(), Equals() y GetHashCode().
//
// Primary constructor (Fase 4 · Paso 9): toda hija DEBE pasarle un nombre con : base("...").
// Si una hija no lo hace → error CS7036 (falta el argumento 'nombre').
public abstract class Organulo(string nombre) : IOrganulo
{
    // Fase 5 · Paso 5 — Estado COMPARTIDO por todas las hijas, escrito una sola vez.
    // Antes, Mitocondria y Ribosoma tenían cada una su propio  Nombre => "...".
    public string Nombre { get; } = nombre;

    // Fase 5 · Paso 8 — PROTECTED: el nivel de visibilidad que faltaba en la tabla de la Fase 3.
    //   public    → todo el mundo
    //   protected → esta clase Y SUS HIJAS (Mitocondria, Ribosoma), estén donde estén
    //   private   → solo esta clase (ni siquiera las hijas)
    // Desde fuera,  mitocondria.Desgaste  o  mitocondria.Desgastar()  → error CS0122.
    private const int DesgasteMaximo = 100;

    // Las hijas pueden LEER Desgaste (get protected), pero solo Organulo lo ESCRIBE (private set):
    // así ninguna hija puede "reparar" el contador por su cuenta.
    protected int Desgaste { get; private set; }

    // Las hijas avisan de que han trabajado; la base decide cómo cuenta el desgaste.
    protected void Desgastar() => Desgaste++;

    // Lo que el mundo exterior SÍ puede saber: una conclusión, no el contador interno.
    public bool NecesitaReparacion => Desgaste >= DesgasteMaximo;

    // Fase 5 · Paso 6 — Método ABSTRACTO: solo la firma, sin cuerpo { } (termina en ';').
    // Dice "todo orgánulo funciona", pero no CÓMO: eso lo decide cada hija con 'override'.
    //   - Solo puede existir en una clase abstracta (una clase normal no puede tener huecos).
    //   - Una hija que no lo implemente → error CS0534.
    // Frente a la interfaz: aquí la obligación viene de la BASE, junto con el estado
    // compartido (Nombre) que la interfaz no podía dar.
    public abstract void Funcionar();

    // Fase 5 · Paso 7 — Método VIRTUAL: SÍ tiene cuerpo (una versión por defecto).
    // Cada hija decide:
    //   - no hacer nada  → usa esta versión tal cual (Ribosoma).
    //   - 'override'     → la reemplaza; puede llamar a esta con base.Describir() (Mitocondria).
    // abstract frente a virtual:
    //   abstract → sin cuerpo, la hija ESTÁ OBLIGADA a implementarlo (Paso 6).
    //   virtual  → con cuerpo, la hija PUEDE reemplazarlo si quiere.
    // Sin 'virtual' no se puede hacer override: un override de un método normal → error CS0506.
    public virtual string Describir() => Nombre;
}
