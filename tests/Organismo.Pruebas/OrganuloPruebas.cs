// ============================================================================
// Fase 5 — Pruebas de interfaces y herencia.
// Patrón AAA: Arrange (preparar), Act (actuar), Assert (comprobar).
// ============================================================================
using Organismo.Biologia.Organulos;

namespace Organismo.Pruebas;

public class OrganuloPruebas
{
    // Fase 5 · Paso 1 — Una Mitocondria cumple el contrato IOrganulo:
    // se puede guardar en una variable del tipo de la interfaz.
    [Fact]
    public void UnaMitocondriaEsUnOrganulo()
    {
        // Arrange
        IOrganulo organulo = new Mitocondria();

        // Act
        var nombre = organulo.Nombre;   // a través de la interfaz solo se ve lo que ella declara

        // Assert
        Assert.Equal("Mitocondria", nombre);
    }
}
