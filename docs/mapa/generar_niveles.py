"""
Genera docs/mapa/niveles-organizacion.jpg: los 14 niveles de organización biológica,
de lo más simple (abajo) a lo más complejo (arriba), y qué parte del proyecto modela cada uno.

Para actualizarlo: edita ACTUALIZADO y la columna 'proyecto' de NIVELES, y ejecuta
  python3 docs/mapa/generar_niveles.py
Requiere Pillow (pip install pillow).
"""
from pathlib import Path

from PIL import Image, ImageDraw, ImageFont

ACTUALIZADO = "Fase 5 · Paso 7"

# --------------------------------------------------------------------------
# Datos
# --------------------------------------------------------------------------
# (número, nombre, descripción, grupo, estado en el proyecto, texto en el proyecto)
#   estado: "hecho" (ya hay código), "parcial" (solo una pista) o "pendiente"
NIVELES = [
    (1, "Partículas subatómicas", "Protones, neutrones y electrones.",
     "quimico", "pendiente", "Fuera del alcance: por debajo de las moléculas"),
    (2, "Átomos", "Unidades básicas de los elementos (C, H, O, N...).",
     "quimico", "parcial", "Solo como letras: las bases A, C, G, T (Bases · F3)"),
    (3, "Moléculas y macromoléculas", "Biomoléculas: agua, proteínas, lípidos, glúcidos, ADN, ARN.",
     "quimico", "hecho", "Moleculas: Adn, Glucosa, ImpulsoElectrico, Hormona (F3)"),
    (4, "Organelos celulares", "Estructuras especializadas dentro de la célula (mitocondria, núcleo).",
     "celular", "hecho", "Organulos: Organulo, IOrganulo, Mitocondria, Ribosoma (F4-F5)"),
    (5, "Célula", "Primera unidad con vida propia (procariota o eucariota).",
     "celular", "hecho", "Celulas: Neurona (F4) · IConsumidorAtp (F5)"),
    (6, "Tejido", "Conjunto de células similares con una función específica.",
     "organismo", "pendiente", "Pendiente (p. ej. TejidoNervioso con varias Neuronas)"),
    (7, "Órgano", "Uno o varios tejidos que cumplen una función concreta.",
     "organismo", "pendiente", "Pendiente"),
    (8, "Sistemas y aparatos", "Órganos coordinados para una función vital (digestivo, circulatorio).",
     "organismo", "pendiente", "Pendiente"),
    (9, "Organismo", "Un ser vivo individual (unicelular o pluricelular).",
     "organismo", "parcial", "La solución se llama Organismo · Fisiologia (F2) · App 'cuerpo'"),
    (10, "Población", "Organismos de la misma especie en un mismo espacio y tiempo.",
     "ecologico", "pendiente", "Fuera del alcance (por ahora)"),
    (11, "Comunidad (biocenosis)", "Poblaciones de distintas especies que interactúan.",
     "ecologico", "pendiente", "Fuera del alcance (por ahora)"),
    (12, "Ecosistema", "Comunidad (biocenosis) + entorno físico (biotopo).",
     "ecologico", "pendiente", "Fuera del alcance (por ahora)"),
    (13, "Bioma", "Ecosistemas con clima y geografía similares a gran escala.",
     "ecologico", "pendiente", "Fuera del alcance (por ahora)"),
    (14, "Biósfera", "Todos los ecosistemas y espacios de la Tierra con vida.",
     "ecologico", "pendiente", "Fuera del alcance (por ahora)"),
]

GRUPOS = {  # grupo → (título, color fuerte, color suave)
    "quimico":   ("Nivel químico (abiótico)", "#C77700", "#FDEBC8"),
    "celular":   ("Nivel celular", "#2E8B57", "#D9F2E1"),
    "organismo": ("Nivel pluricelular", "#2B6CB0", "#DCEBFB"),
    "ecologico": ("Nivel ecológico", "#7B4FC9", "#EDE4FA"),
}

ESTADOS = {  # estado → (texto de la insignia, relleno, borde/texto)
    "hecho":     ("EN EL CÓDIGO", "#D9F2E1", "#1A7F37"),
    "parcial":   ("PARCIAL", "#FFF4D6", "#9A6700"),
    "pendiente": ("PENDIENTE", "#F0F0F0", "#6E7781"),
}

# --------------------------------------------------------------------------
# Estilo
# --------------------------------------------------------------------------
ANCHO = 2500
ARRIBA = 190          # espacio del título
FILA = 128            # alto de cada nivel
ABAJO = 120           # espacio de la leyenda
ALTO = ARRIBA + FILA * len(NIVELES) + ABAJO

X_GRUPO = 40          # franja vertical del grupo
X_CIRCULO = 250       # centro de los círculos
X_TEXTO = 340
X_PROYECTO = 1480     # columna "en el proyecto"

FONDO = "#FFFFFF"
TEXTO = "#1F2328"
SUAVE = "#57606A"
DIR_FUENTES = Path("/System/Library/Fonts/Supplemental")


def fuente(tamano, negrita=False):
    nombre = "Arial Bold.ttf" if negrita else "Arial.ttf"
    try:
        return ImageFont.truetype(str(DIR_FUENTES / nombre), tamano)
    except OSError:
        return ImageFont.load_default(tamano)


F_TITULO = fuente(46, True)
F_SUB = fuente(25)
F_COLUMNA = fuente(24, True)
F_NUM = fuente(26, True)
F_NOMBRE = fuente(30, True)
F_DESC = fuente(22)
F_PROYECTO = fuente(22)
F_INSIGNIA = fuente(17, True)
F_GRUPO = fuente(24, True)


def y_de(numero):
    """Centro vertical de un nivel: el 14 arriba, el 1 abajo."""
    fila = len(NIVELES) - numero
    return ARRIBA + fila * FILA + FILA // 2


def texto_centrado(d, x, y, texto, f, color=TEXTO):
    caja = d.textbbox((0, 0), texto, font=f)
    d.text((x - (caja[2] - caja[0]) / 2, y - (caja[3] - caja[1]) / 2 - caja[1]), texto, font=f, fill=color)


def texto_vertical(img, x, y_centro, texto, f, color):
    caja = ImageDraw.Draw(img).textbbox((0, 0), texto, font=f)
    w, h = caja[2] - caja[0] + 10, caja[3] - caja[1] + 10
    capa = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    ImageDraw.Draw(capa).text((5 - caja[0], 5 - caja[1]), texto, font=f, fill=color)
    capa = capa.rotate(90, expand=True)
    img.paste(capa, (int(x - capa.width / 2), int(y_centro - capa.height / 2)), capa)


def main():
    img = Image.new("RGB", (ANCHO, ALTO), FONDO)
    d = ImageDraw.Draw(img)

    d.text((40, 30), "Niveles de organización biológica", font=F_TITULO, fill=TEXTO)
    d.text((40, 90), f"De lo más simple (abajo) a lo más complejo (arriba), y qué modela ya el proyecto. "
                     f"Actualizado: {ACTUALIZADO}", font=F_SUB, fill=SUAVE)
    d.text((X_TEXTO, 145), "NIVEL", font=F_COLUMNA, fill=SUAVE)
    d.text((X_PROYECTO, 145), "EN EL PROYECTO EukaryoticCell", font=F_COLUMNA, fill=SUAVE)

    # Franjas de grupo (fondo suave de las filas + barra vertical con el título)
    for grupo, (titulo, fuerte, suave) in GRUPOS.items():
        numeros = [n for n, _, _, g, _, _ in NIVELES if g == grupo]
        y1 = y_de(max(numeros)) - FILA // 2 + 4
        y2 = y_de(min(numeros)) + FILA // 2 - 4
        d.rounded_rectangle([X_GRUPO + 70, y1, ANCHO - 40, y2], radius=18, fill=suave)
        d.rounded_rectangle([X_GRUPO, y1, X_GRUPO + 56, y2], radius=14, fill=fuerte)
        texto_vertical(img, X_GRUPO + 28, (y1 + y2) / 2, titulo, F_GRUPO, "#FFFFFF")

    # Línea vertical que une los niveles + flecha "más complejo"
    y_arriba, y_abajo = y_de(14), y_de(1)
    d.line([(X_CIRCULO, y_abajo), (X_CIRCULO, y_arriba - 40)], fill="#8C959F", width=4)
    d.polygon([(X_CIRCULO, y_arriba - 70), (X_CIRCULO - 14, y_arriba - 40), (X_CIRCULO + 14, y_arriba - 40)],
              fill="#8C959F")

    for numero, nombre, desc, grupo, estado, proyecto in NIVELES:
        y = y_de(numero)
        _, fuerte, suave = GRUPOS[grupo]
        radio = 22 + numero * 2          # el círculo crece con la complejidad
        relleno = fuerte if estado == "hecho" else FONDO
        color_num = "#FFFFFF" if estado == "hecho" else fuerte
        d.ellipse([X_CIRCULO - radio, y - radio, X_CIRCULO + radio, y + radio],
                  fill=relleno, outline=fuerte, width=5)
        texto_centrado(d, X_CIRCULO, y, str(numero), F_NUM, color_num)

        d.text((X_TEXTO, y - 36), nombre, font=F_NOMBRE, fill=TEXTO)
        d.text((X_TEXTO, y + 6), desc, font=F_DESC, fill=SUAVE)

        insignia, fondo_ins, color_ins = ESTADOS[estado]
        caja = d.textbbox((0, 0), insignia, font=F_INSIGNIA)
        w = caja[2] - caja[0] + 28
        d.rounded_rectangle([X_PROYECTO, y - 40, X_PROYECTO + w, y - 8], radius=16,
                            fill=fondo_ins, outline=color_ins, width=2)
        texto_centrado(d, X_PROYECTO + w / 2, y - 24, insignia, F_INSIGNIA, color_ins)
        d.text((X_PROYECTO, y + 4), proyecto, font=F_PROYECTO,
               fill=TEXTO if estado != "pendiente" else SUAVE)

    # Leyenda
    y = ALTO - 70
    d.ellipse([60, y - 18, 96, y + 18], fill="#2E8B57", outline="#2E8B57", width=4)
    d.text((110, y - 13), "nivel con código en el proyecto", font=F_DESC, fill=TEXTO)
    d.ellipse([520, y - 18, 556, y + 18], fill=FONDO, outline="#2E8B57", width=4)
    d.text((570, y - 13), "nivel sin código todavía", font=F_DESC, fill=TEXTO)
    d.text((900, y - 13), "El tamaño del círculo crece con la complejidad · "
                          "Cada nivel está formado por elementos del nivel de abajo",
           font=F_DESC, fill=SUAVE)

    salida = Path(__file__).with_name("niveles-organizacion.jpg")
    img.save(salida, "JPEG", quality=92)
    print(f"Generado: {salida}")


if __name__ == "__main__":
    main()
