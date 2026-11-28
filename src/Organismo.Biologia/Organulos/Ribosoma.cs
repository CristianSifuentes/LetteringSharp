// ============================================================================
// Fase 5 — Interfaces y herencia (orgánulos).
// Paso 2: segunda implementación de IOrganulo → polimorfismo.
// ============================================================================

// Fase 2 — Namespace file-scoped. Fase 3: la carpeta Organulos/ se refleja en el namespace.
namespace Organismo.Biologia.Organulos;

// Fase 5 · Paso 2 — Otra clase que cumple el MISMO contrato que Mitocondria.
// No se parecen en nada por dentro (el Ribosoma fabrica proteínas, no ATP),
// pero las dos tienen Nombre, así que las dos se pueden tratar como IOrganulo.
// Eso es el POLIMORFISMO: la misma llamada (organulo.Nombre) da un resultado
// distinto según el objeto real que haya detrás.
public sealed class Ribosoma : IOrganulo
{
    public string Nombre => "Ribosoma";
}
