// ============================================================================
// Fase 5 — Pruebas de interfaces y herencia.
// Patrón AAA: Arrange (preparar), Act (actuar), Assert (comprobar).
// ============================================================================
using Organismo.Biologia;
using Organismo.Biologia.Celulas;
using Organismo.Biologia.Organulos;
using Organismo.Biologia.Moleculas;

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

    // Fase 5 · Paso 4 — Un Ribosoma cumple DOS contratos a la vez.
    [Fact]
    public void UnRibosomaEsOrganuloYConsumidorDeAtp()
    {
        // Arrange
        var ribosoma = new Ribosoma();

        // Act + Assert: se puede tratar como cualquiera de las dos interfaces
        Assert.IsAssignableFrom<IOrganulo>(ribosoma);
        Assert.IsAssignableFrom<IConsumidorAtp>(ribosoma);
    }

    // Fase 5 · Paso 4 — Polimorfismo con la segunda interfaz: Neurona y Ribosoma no se parecen
    // en nada, pero los dos consumen ATP, así que caben en el mismo arreglo.
    [Fact]
    public void LosConsumidoresSumanSuCostePorAccion()
    {
        // Arrange
        IConsumidorAtp[] consumidores = new IConsumidorAtp[]
        {
            new Neurona(new Mitocondria()),   // célula
            new Ribosoma(),                   // orgánulo
        };
        var total = 0;

        // Act
        foreach (var consumidor in consumidores)
        {
            total += consumidor.AtpPorAccion;
        }

        // Assert: 3 (impulso) + 4 (aminoácido)
        Assert.Equal(Fisiologia.AtpPorImpulso + Fisiologia.AtpPorAminoacido, total);
        Assert.Equal(7, total);
    }

    // Fase 5 · Paso 4 — Cada tipo implementa SOLO los contratos que declara.
    [Fact]
    public void CadaTipoCumpleSoloSusContratos()
    {
        // Arrange
        object mitocondria = new Mitocondria();
        object neurona = new Neurona(new Mitocondria());

        // Assert
        Assert.False(mitocondria is IConsumidorAtp);   // produce ATP, no lo consume
        Assert.False(neurona is IOrganulo);            // es una célula, no un orgánulo
    }

    // Fase 5 · Paso 5 — Las hijas SON Organulo (herencia) y, a través de la base, IOrganulo.
    [Fact]
    public void MitocondriaYRibosomaHeredanDeOrganulo()
    {
        // Arrange
        Organulo[] organulos = new Organulo[] { new Mitocondria(), new Ribosoma() };

        // Act + Assert
        foreach (var organulo in organulos)
        {
            Assert.IsAssignableFrom<IOrganulo>(organulo);   // la base cumple la interfaz por ellas
        }
    }

    // Fase 5 · Paso 5 — El Nombre vive en la base; cada hija lo fija con : base("...").
    [Fact]
    public void ElNombreLlegaDesdeElConstructorDeLaBase()
    {
        // Arrange + Act
        Organulo mitocondria = new Mitocondria(atpInicial: 10);   // pasa por : this(...) y : base(...)
        Organulo ribosoma = new Ribosoma();

        // Assert
        Assert.Equal("Mitocondria", mitocondria.Nombre);
        Assert.Equal("Ribosoma", ribosoma.Nombre);
    }

    // Fase 5 · Paso 5 — Organulo es abstracta: no se puede instanciar.
    // new Organulo("x") ni siquiera compila (CS0144); aquí se comprueba con reflexión.
    [Fact]
    public void OrganuloEsAbstracta()
    {
        Assert.True(typeof(Organulo).IsAbstract);
    }

    // Fase 5 · Paso 6 — La misma llamada (Funcionar) ejecuta el override de cada hija.
    [Fact]
    public void CadaOrganuloFuncionaASuManera()
    {
        // Arrange
        var mitocondria = new Mitocondria();
        var ribosoma = new Ribosoma();
        Organulo[] organulos = new Organulo[] { mitocondria, ribosoma };

        // Act: el bucle no sabe ni le importa qué hace cada uno
        foreach (var organulo in organulos)
        {
            organulo.Funcionar();
        }

        // Assert: cada uno cambió SU estado a su manera
        Assert.Equal(Fisiologia.AtpRespiracionAerobica, mitocondria.Atp);   // respiró 1 glucosa → 30
        Assert.Equal(1, ribosoma.Aminoacidos);                              // enlazó 1 aminoácido
    }

    // Fase 5 · Paso 6 — Funcionar varias veces acumula (estado de la Fase 4).
    [Fact]
    public void FuncionarVariasVecesAcumula()
    {
        // Arrange
        Organulo ribosoma = new Ribosoma();

        // Act
        ribosoma.Funcionar();
        ribosoma.Funcionar();
        ribosoma.Funcionar();

        // Assert: para leer Aminoacidos hay que bajar al tipo concreto (Paso 3)
        Assert.True(ribosoma is Ribosoma r && r.Aminoacidos == 3);
    }

    // Fase 5 · Paso 7 — Ribosoma no reemplaza Describir(): usa la versión virtual de la base.
    [Fact]
    public void ElRibosomaUsaElDescribirDeLaBase()
    {
        // Arrange
        var ribosoma = new Ribosoma();

        // Act
        var descripcion = ribosoma.Describir();

        // Assert
        Assert.Equal("Ribosoma", descripcion);
    }

    // Fase 5 · Paso 7 — Mitocondria reemplaza Describir() y amplía la de la base con base.Describir().
    [Fact]
    public void LaMitocondriaAmpliaElDescribirDeLaBase()
    {
        // Arrange
        var mitocondria = new Mitocondria(atpInicial: 30);

        // Act
        var descripcion = mitocondria.Describir();

        // Assert: "Mitocondria" viene de base.Describir(); el resto lo añade el override
        Assert.Equal("Mitocondria: 30/1000 ATP", descripcion);
    }

    // Fase 5 · Paso 7 — Aunque la variable sea de tipo Organulo, se ejecuta el override
    // del objeto REAL (despacho virtual). Por eso un foreach sobre Organulo[] da textos distintos.
    [Fact]
    public void DescribirSeResuelveSegunElObjetoReal()
    {
        // Arrange
        Organulo[] organulos = new Organulo[] { new Mitocondria(), new Ribosoma() };
        var descripciones = "";

        // Act
        foreach (var organulo in organulos)
        {
            descripciones += organulo.Describir() + " | ";
        }

        // Assert
        Assert.Equal("Mitocondria: 0/1000 ATP | Ribosoma | ", descripciones);
    }

    // Fase 5 · Paso 8 — Un orgánulo nuevo no necesita reparación.
    // Desgaste es protected: desde aquí (fuera de la jerarquía) no se puede leer → CS0122.
    // Solo vemos la conclusión pública: NecesitaReparacion.
    [Fact]
    public void UnOrganuloNuevoNoNecesitaReparacion()
    {
        // Arrange + Act
        Organulo ribosoma = new Ribosoma();

        // Assert
        Assert.False(ribosoma.NecesitaReparacion);
    }

    // Fase 5 · Paso 8 — Al funcionar 100 veces, el desgaste protected llega al máximo.
    // 'for' (nuevo): repite un bloque un número conocido de veces.
    [Theory]
    [InlineData(99, false)]
    [InlineData(100, true)]
    public void FuncionarDesgastaHastaNecesitarReparacion(int veces, bool esperado)
    {
        // Arrange
        Organulo[] organulos = new Organulo[] { new Mitocondria(), new Ribosoma() };

        // Act + Assert: las dos hijas usan el mismo Desgastar() protected de la base
        foreach (var organulo in organulos)
        {
            for (var i = 0; i < veces; i++)
            {
                organulo.Funcionar();
            }

            Assert.Equal(esperado, organulo.NecesitaReparacion);
        }
    }

    // Fase 5 · Paso 9 — Cadena de herencia: object → Organulo → Mitocondria.
    // Reflexión: typeof(T).BaseType dice de qué clase hereda T (siempre UNA).
    [Fact]
    public void LaCadenaDeHerenciaTieneUnaSolaBasePorNivel()
    {
        Assert.Equal(typeof(Organulo), typeof(Mitocondria).BaseType);
        Assert.Equal(typeof(Organulo), typeof(Ribosoma).BaseType);
        Assert.Equal(typeof(object), typeof(Organulo).BaseType);   // la raíz de todo
    }

    // Fase 5 · Paso 9 — Una sola clase base, pero varias interfaces.
    [Fact]
    public void ElRibosomaTieneUnaBaseYVariasInterfaces()
    {
        // Act
        var interfaces = typeof(Ribosoma).GetInterfaces();

        // Assert: IOrganulo (heredada a través de Organulo) + IConsumidorAtp (propia)
        Assert.Contains(typeof(IOrganulo), interfaces);
        Assert.Contains(typeof(IConsumidorAtp), interfaces);
        Assert.Equal(2, interfaces.Length);
    }

    // Fase 5 · Paso 9 — sealed cierra la cadena: las hojas no se pueden heredar, la base sí.
    // class X : Mitocondria { }  ni siquiera compila (CS0509).
    [Fact]
    public void LasHojasEstanSelladasYLaBaseNo()
    {
        Assert.True(typeof(Mitocondria).IsSealed);
        Assert.True(typeof(Ribosoma).IsSealed);
        Assert.False(typeof(Organulo).IsSealed);   // abstract: existe PARA que hereden de ella
    }

    // Fase 5 · Paso 9 — Lo que viene de 'object' está en cualquier tipo, aunque no lo escribas.
    [Fact]
    public void TodoHeredaDeObject()
    {
        // Arrange
        object[] cosas = new object[] { new Mitocondria(), new Ribosoma(), new Glucosa(1), 42, "ATP" };

        // Act + Assert: ToString() existe en todos porque lo declara object
        foreach (var cosa in cosas)
        {
            Assert.False(string.IsNullOrEmpty(cosa.ToString()));
        }
    }
}
