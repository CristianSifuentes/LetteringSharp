// ============================================================================
// Fase 5 — Interfaces y herencia (orgánulos).
// Paso 2: segunda implementación de IOrganulo → polimorfismo.
// Paso 4: implementa DOS interfaces (IOrganulo e IConsumidorAtp).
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
public sealed class Ribosoma : IOrganulo, IConsumidorAtp
{
    // Contrato IOrganulo (Paso 2)
    public string Nombre => "Ribosoma";

    // Contrato IConsumidorAtp (Paso 4): fabricar proteínas cuesta ATP por cada aminoácido.
    public int AtpPorAccion => Fisiologia.AtpPorAminoacido;
}
