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

    // Fase 5 · Paso 3 — 'is' con patrón de declaración (C# 7): comprueba el tipo REAL del objeto
    // y, si coincide, lo deja en una variable nueva ya con ese tipo.
    //   organulo is Mitocondria m  → true si detrás hay una Mitocondria; 'm' es de tipo Mitocondria,
    //                                así que ya se ve todo lo suyo (Respirar, Atp...).
    // Recuerda: a través de IOrganulo solo se ve Nombre. 'is' es la forma segura de "bajar"
    // al tipo concreto cuando hace falta algo que la interfaz no ofrece.
    [Fact]
    public void SoloLaMitocondriaRespira()
    {
        // Arrange
        var mitocondria = new Mitocondria();
        IOrganulo[] organulos = new IOrganulo[] { mitocondria, new Ribosoma() };
        var respiraron = 0;

        // Act
        foreach (var organulo in organulos)
        {
            if (organulo is Mitocondria m)   // el Ribosoma no entra aquí
            {
                m.Respirar(1);
                respiraron++;
            }
        }

        // Assert: solo uno respiró, y es la MISMA mitocondria del arreglo (referencia, Fase 4)
        Assert.Equal(1, respiraron);
        Assert.Equal(30, mitocondria.Atp);
    }

    // Fase 5 · Paso 3 — Frente a 'is', el CAST directo (Mitocondria)x no pregunta:
    // si el objeto real no es de ese tipo, lanza InvalidCastException al ejecutar.
    // Por eso se prefiere 'is' cuando no estás seguro del tipo.
    [Fact]
    public void ElCastAlTipoEquivocadoLanza()
    {
        // Arrange
        IOrganulo organulo = new Ribosoma();

        // Act
        var accion = () => (Mitocondria)organulo;

        // Assert
        Assert.False(organulo is Mitocondria);
        Assert.Throws<InvalidCastException>(accion);
    }
}
