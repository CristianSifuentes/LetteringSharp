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

    // Fase 5 · Paso 2 — Polimorfismo: un arreglo de la INTERFAZ guarda objetos de clases distintas,
    // y 'foreach' los recorre uno a uno sin saber qué clase concreta es cada uno.
    [Fact]
    public void CadaOrganuloDiceSuPropioNombre()
    {
        // Arrange: arreglo del tipo de la interfaz con dos clases distintas dentro
        IOrganulo[] organulos = new IOrganulo[] { new Mitocondria(), new Ribosoma() };
        IOrganulo organulo1 = organulos[0];   // Mitocondria
        IOrganulo organulo2 = organulos[1];   // Ribosoma
        IOrganulo organulo3 = organulos[0];   // Mitocondria (otra referencia al mismo objeto que organulo1)
        var nombres = "";

        // Act: foreach → "para cada organulo en organulos, haz esto"
        //      La misma línea (organulo.Nombre) ejecuta el código de Mitocondria o de Ribosoma.
        foreach (var organulo in organulos)
        {
            nombres += organulo.Nombre + ";";
        }

        // Assert
        Assert.Equal("Mitocondria;Ribosoma;", nombres);
    }
}
