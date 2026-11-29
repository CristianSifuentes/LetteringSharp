"""
Genera docs/mapa/mapa-organismo.jpg: círculos (tipos) y flechas (relaciones) del proyecto.

Para actualizarlo en cada paso:
  1. Edita ACTUALIZADO, NODOS y FLECHAS (abajo).
  2. Ejecuta:  python3 docs/mapa/generar_mapa.py
Requiere Pillow (pip install pillow).
"""
from pathlib import Path

from PIL import Image, ImageDraw, ImageFont

ACTUALIZADO = "Fase 5 · Paso 8"

# --------------------------------------------------------------------------
# Datos: lo único que hay que tocar al crecer el proyecto
# --------------------------------------------------------------------------

# Regiones = namespaces: (título, x1, y1, x2, y2)
REGIONES = [
    ("Organismo.Biologia.Moleculas", 40, 130, 700, 1660),
    ("Organismo.Biologia", 760, 130, 1840, 560),
    ("Organismo.Biologia.Organulos", 760, 620, 1840, 1660),
    ("Organismo.Biologia.Celulas", 1900, 130, 2560, 1660),
]

# Nodos: id → (x, y, tipo, fase, miembros clave)
NODOS = {
    "Adn":              (400, 330,  "record",    "F3", "Secuencia · Replicar()"),
    "Bases":            (190, 640,  "file",      "F3", "Validar()"),
    "ImpulsoElectrico": (500, 860,  "record",    "F3", "Milivoltios"),
    "Hormona":          (210, 1150, "record",    "F3", "Nombre · Concentracion"),
    "Glucosa":          (480, 1430, "record",    "F3", "Moleculas"),
    "Ensamblado":       (960, 345,  "internal",  "F3", "ProporcionGc()"),
    "Fisiologia":       (1300, 345, "static",    "F2", "constantes de ATP"),
    "IConsumidorAtp":   (1660, 345, "interface", "F5", "AtpPorAccion"),
    "IOrganulo":        (950, 830,  "interface", "F5", "Nombre"),
    "Organulo":         (950, 1220, "abstract",  "F5", "Nombre · Funcionar()*\nDescribir() virtual\n# Desgaste"),
    "Mitocondria":      (1350, 1480, "class",    "F4", "Atp · Respirar · Gastar\nDescribir() override"),
    "Ribosoma":         (1560, 1000, "class",    "F5", "Aminoacidos"),
    "Neurona":          (2230, 1050, "class",    "F4", "Impulsos · Disparar()"),
}

# Flechas: (desde, hacia, relación, etiqueta)
FLECHAS = [
    ("Organulo",    "IOrganulo",      "implementa", "implementa"),
    ("Mitocondria", "Organulo",       "hereda",     "hereda"),
    ("Ribosoma",    "Organulo",       "hereda",     "hereda"),
    ("Ribosoma",    "IConsumidorAtp", "implementa", "implementa"),
    ("Neurona",     "IConsumidorAtp", "implementa", "implementa"),
    ("Neurona",     "Mitocondria",    "tiene",      "tiene (referencia)"),
    ("Mitocondria", "Glucosa",        "usa",        "respira"),
    ("Mitocondria", "Fisiologia",     "usa",        "usa constantes"),
    ("Ribosoma",    "Fisiologia",     "usa",        "usa constantes"),
    ("Neurona",     "Fisiologia",     "usa",        "usa constantes"),
    ("Adn",         "Bases",          "usa",        "valida con"),
    ("Adn",         "Ensamblado",     "usa",        "calcula GC"),
]

# --------------------------------------------------------------------------
# Estilo
# --------------------------------------------------------------------------
ANCHO, ALTO = 2600, 1880
RADIO = 125

TIPOS = {  # tipo → (relleno, borde, texto de la etiqueta, borde discontinuo)
    "static":    ("#FDEBC8", "#C77700", "static class", False),
    "record":    ("#D9F2E1", "#2E8B57", "sealed record", False),
    "interface": ("#EDE4FA", "#7B4FC9", "interface", True),
    "abstract":  ("#DCEBFB", "#2B6CB0", "abstract class", True),
    "class":     ("#DCEBFB", "#2B6CB0", "sealed class", False),
    "internal":  ("#ECECEC", "#666666", "internal static", False),
    "file":      ("#ECECEC", "#666666", "file static", False),
}

RELACIONES = {  # relación → (color, discontinua, punta)
    "implementa": ("#7B4FC9", True, "triangulo"),
    "hereda":     ("#2B6CB0", False, "triangulo"),
    "tiene":      ("#333333", False, "rombo"),
    "usa":        ("#8A8A8A", True, "abierta"),
}

FONDO = "#FFFFFF"
TEXTO = "#1F2328"
REGION_FONDO = "#F6F8FA"
REGION_BORDE = "#D0D7DE"

DIR_FUENTES = Path("/System/Library/Fonts/Supplemental")


def fuente(tamano, negrita=False):
    nombre = "Arial Bold.ttf" if negrita else "Arial.ttf"
    try:
        return ImageFont.truetype(str(DIR_FUENTES / nombre), tamano)
    except OSError:
        return ImageFont.load_default(tamano)


F_TITULO = fuente(44, True)
F_SUB = fuente(24)
F_REGION = fuente(24, True)
F_NOMBRE = fuente(25, True)
F_TIPO = fuente(19)
F_MIEMBROS = fuente(17)
F_FLECHA = fuente(18)
F_LEYENDA = fuente(21)


# --------------------------------------------------------------------------
# Dibujo
# --------------------------------------------------------------------------
def unitario(x1, y1, x2, y2):
    dx, dy = x2 - x1, y2 - y1
    largo = (dx * dx + dy * dy) ** 0.5 or 1
    return dx / largo, dy / largo


def linea(d, p1, p2, color, discontinua, grosor=3):
    if not discontinua:
        d.line([p1, p2], fill=color, width=grosor)
        return
    ux, uy = unitario(*p1, *p2)
    total = ((p2[0] - p1[0]) ** 2 + (p2[1] - p1[1]) ** 2) ** 0.5
    trazo, hueco, t = 16, 10, 0.0
    while t < total:
        fin = min(t + trazo, total)
        d.line([(p1[0] + ux * t, p1[1] + uy * t), (p1[0] + ux * fin, p1[1] + uy * fin)],
               fill=color, width=grosor)
        t += trazo + hueco


def punta(d, punto, ux, uy, estilo, color):
    px, py = -uy, ux  # perpendicular
    largo, ancho = 26, 15
    base = (punto[0] - ux * largo, punto[1] - uy * largo)
    izq = (base[0] + px * ancho, base[1] + py * ancho)
    der = (base[0] - px * ancho, base[1] - py * ancho)
    if estilo == "triangulo":
        d.polygon([punto, izq, der], fill=FONDO, outline=color, width=3)
    elif estilo == "abierta":
        d.line([izq, punto, der], fill=color, width=3, joint="curve")
    else:  # flecha rellena (para 'tiene')
        d.polygon([punto, izq, der], fill=color)


def rombo(d, punto, ux, uy, color):
    px, py = -uy, ux
    largo, ancho = 30, 12
    medio = (punto[0] + ux * largo / 2, punto[1] + uy * largo / 2)
    lejos = (punto[0] + ux * largo, punto[1] + uy * largo)
    d.polygon([punto,
               (medio[0] + px * ancho, medio[1] + py * ancho),
               lejos,
               (medio[0] - px * ancho, medio[1] - py * ancho)], fill=color)


def texto_centrado(d, x, y, texto, f, color=TEXTO):
    caja = d.textbbox((0, 0), texto, font=f)
    d.text((x - (caja[2] - caja[0]) / 2, y - (caja[3] - caja[1]) / 2 - caja[1]), texto, font=f, fill=color)


def etiqueta(d, x, y, texto, color):
    caja = d.textbbox((0, 0), texto, font=F_FLECHA)
    w, h = caja[2] - caja[0], caja[3] - caja[1]
    d.rounded_rectangle([x - w / 2 - 8, y - h / 2 - 6, x + w / 2 + 8, y + h / 2 + 6],
                        radius=8, fill=FONDO, outline=color, width=1)
    texto_centrado(d, x, y, texto, F_FLECHA, color)


def circulo(d, nombre, x, y, tipo, fase, miembros):
    relleno, borde, etiqueta_tipo, discontinuo = TIPOS[tipo]
    caja = [x - RADIO, y - RADIO, x + RADIO, y + RADIO]
    d.ellipse(caja, fill=relleno)
    if discontinuo:  # borde discontinuo: arcos alternos
        for inicio in range(0, 360, 20):
            d.arc(caja, inicio, inicio + 12, fill=borde, width=5)
    else:
        d.ellipse(caja, outline=borde, width=5)
    texto_centrado(d, x, y - 38, nombre, F_NOMBRE)
    texto_centrado(d, x, y - 4, f"{etiqueta_tipo} · {fase}", F_TIPO, borde)
    for i, renglon in enumerate(miembros.split("\n")):   # varias líneas con \n
        texto_centrado(d, x, y + 34 + i * 24, renglon, F_MIEMBROS, "#57606A")


def leyenda(d, y):
    x = 60
    texto_centrado(d, x + 40, y, "Leyenda", F_REGION)
    x = 180
    for tipo in ["static", "record", "interface", "abstract", "class", "internal"]:
        relleno, borde, nombre, discontinuo = TIPOS[tipo]
        caja = [x, y - 18, x + 36, y + 18]
        d.ellipse(caja, fill=relleno)
        if discontinuo:
            for inicio in range(0, 360, 45):
                d.arc(caja, inicio, inicio + 25, fill=borde, width=4)
        else:
            d.ellipse(caja, outline=borde, width=4)
        d.text((x + 46, y - 13), nombre if tipo != "internal" else "internal / file",
               font=F_LEYENDA, fill=TEXTO)
        x += 260
    y2 = y + 60
    x = 180
    for rel, (color, discontinua, estilo) in RELACIONES.items():
        inicio, fin = (x, y2), (x + 110, y2)
        if estilo == "rombo":
            rombo(d, inicio, 1, 0, color)
            linea(d, (x + 30, y2), fin, color, discontinua)
            punta(d, fin, 1, 0, "rellena", color)
        else:
            linea(d, inicio, fin, color, discontinua)
            punta(d, fin, 1, 0, estilo, color)
        d.text((x + 125, y2 - 13), rel, font=F_LEYENDA, fill=TEXTO)
        x += 330
    d.text((x, y2 - 13), "F2…F5 = fase   ·   * = abstracto   ·   # = protected",
           font=F_LEYENDA, fill="#57606A")


def main():
    img = Image.new("RGB", (ANCHO, ALTO), FONDO)
    d = ImageDraw.Draw(img)

    d.text((40, 30), "Mapa del organismo — EukaryoticCell", font=F_TITULO, fill=TEXTO)
    d.text((40, 88), f"Tipos (círculos) y relaciones (flechas). Actualizado: {ACTUALIZADO}",
           font=F_SUB, fill="#57606A")

    for titulo, x1, y1, x2, y2 in REGIONES:
        d.rounded_rectangle([x1, y1, x2, y2], radius=24, fill=REGION_FONDO, outline=REGION_BORDE, width=2)
        d.text((x1 + 20, y1 + 14), titulo, font=F_REGION, fill="#57606A")

    # Flechas primero (debajo de los círculos); las etiquetas al final (encima de todo)
    etiquetas = []
    for desde, hacia, rel, texto in FLECHAS:
        x1, y1 = NODOS[desde][:2]
        x2, y2 = NODOS[hacia][:2]
        ux, uy = unitario(x1, y1, x2, y2)
        a = (x1 + ux * RADIO, y1 + uy * RADIO)
        b = (x2 - ux * RADIO, y2 - uy * RADIO)
        color, discontinua, estilo = RELACIONES[rel]
        if estilo == "rombo":
            rombo(d, a, ux, uy, color)
            linea(d, (a[0] + ux * 30, a[1] + uy * 30), b, color, discontinua)
            punta(d, b, ux, uy, "rellena", color)
        else:
            linea(d, a, b, color, discontinua)
            punta(d, b, ux, uy, estilo, color)
        etiquetas.append(((a[0] + b[0]) / 2, (a[1] + b[1]) / 2, texto, color))

    for nombre, (x, y, tipo, fase, miembros) in NODOS.items():
        circulo(d, nombre, x, y, tipo, fase, miembros)

    for x, y, texto, color in etiquetas:
        etiqueta(d, x, y, texto, color)

    leyenda(d, 1745)

    salida = Path(__file__).with_name("mapa-organismo.jpg")
    img.save(salida, "JPEG", quality=92)
    print(f"Generado: {salida}")


if __name__ == "__main__":
    main()
