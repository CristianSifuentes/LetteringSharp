// ============================================================================
// Fase 5 — Interfaces y herencia (orgánulos).
// Paso 1: 'interface', un contrato sin implementación.
// ============================================================================

// Fase 2 — Namespace file-scoped. Fase 3: la carpeta Organulos/ se refleja en el namespace.
namespace Organismo.Biologia.Organulos;

// Fase 5 · Paso 1 — INTERFAZ: dice QUÉ debe tener un tipo, no CÓMO lo hace.
//   - Solo declara miembros (aquí, una propiedad de lectura). No guarda estado ni tiene constructor.
//   - Quien la implementa (class Mitocondria : IOrganulo) se compromete a dar ese miembro.
//     Si falta → error CS0535 ("no implementa el miembro de interfaz").
//   - Convención de .NET: el nombre empieza por 'I' (IOrganulo, IDisposable, IEnumerable...).
//   - Los miembros de una interfaz son públicos por defecto: no se escribe 'public'.
// Para qué sirve: más adelante (Paso 2) podremos tratar a todos los orgánulos igual,
// sin saber qué clase concreta es cada uno.
public interface IOrganulo
{
    string Nombre { get; }
}
