// ============================================================================
// Fase 5 — Interfaces y herencia (orgánulos).
// Paso 2: segunda implementación de IOrganulo → polimorfismo.
// Paso 4: implementa DOS interfaces (IOrganulo e IConsumidorAtp).
// Paso 5: hereda de Organulo (clase base) y además implementa IConsumidorAtp.
// Paso 6: implementa el método abstracto Funcionar() con override.
// Paso 7: NO reemplaza Describir() (virtual): usa la versión de Organulo tal cual.
// Paso 8: usa el miembro protected Desgastar() de la base.
// Paso 9: 1 clase base + N interfaces, y sealed.
// ============================================================================

// Fase 2 — Namespace file-scoped. Fase 3: la carpeta Organulos/ se refleja en el namespace.
namespace Organismo.Biologia.Organulos;

// Fase 5 · Paso 2 — Otra clase que cumple el MISMO contrato que Mitocondria.
// No se parecen en nada por dentro (el Ribosoma fabrica proteínas, no ATP),
// pero las dos tienen Nombre, así que las dos se pueden tratar como IOrganulo.
// Eso es el POLIMORFISMO: la misma llamada (organulo.Nombre) da un resultado
// distinto según el objeto real que haya detrás.
// Fase 5 · Paso 4 — Varias interfaces: se separan por coma. El Ribosoma cumple los dos contratos.
// Si falta un miembro de cualquiera de ellas → CS0535 (como en el Paso 1).
// Fase 5 · Paso 9 — Resumen de la herencia en C#:
//   UNA clase base (Organulo)  +  CUANTAS interfaces haga falta (IConsumidorAtp, ...).
//   sealed: nadie puede heredar de Ribosoma (CS0509).
// Fase 5 · Paso 5 — Primero la CLASE base y después las interfaces, separadas por coma.
// Al revés ( : IConsumidorAtp, Organulo ) → error CS1722 (la clase base debe ir primero).
public sealed class Ribosoma : Organulo, IConsumidorAtp
{
    // Fase 5 · Paso 5 — Constructor que pasa el nombre a la base. Nombre (contrato IOrganulo)
    // ya no se declara aquí: viene de Organulo.
    public Ribosoma() : base("Ribosoma")
    {
    }

    // Contrato IConsumidorAtp (Paso 4): fabricar proteínas cuesta ATP por cada aminoácido.
    public int AtpPorAccion => Fisiologia.AtpPorAminoacido;

    // Fase 5 · Paso 6 — Estado propio del Ribosoma (Fase 4 · Paso 2: get público, set privado).
    public int Aminoacidos { get; private set; }

    // Fase 5 · Paso 6 — 'override': la forma del Ribosoma de "funcionar" es enlazar
    // un aminoácido más a la proteína que fabrica. Nada que ver con la Mitocondria,
    // pero los dos responden a la misma llamada: organulo.Funcionar().
    // Fase 5 · Paso 8 — También se desgasta al funcionar (Desgastar es protected en Organulo).
    public override void Funcionar()
    {
        Aminoacidos++;
        Desgastar();
    }

    // Fase 5 · Paso 7 — Aquí NO hay 'override string Describir()': como es virtual (no abstract),
    // no es obligatorio. ribosoma.Describir() ejecuta la versión de Organulo → "Ribosoma".
}
