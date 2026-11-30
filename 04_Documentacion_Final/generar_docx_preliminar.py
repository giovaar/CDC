"""
Genera CDC_DOCUMENTO_SEMESTRAL_PRELIMINAR.docx a partir del maestro Markdown.
Usa Microsoft Word COM (pywin32) para crear DOCX con estilos e índice automático.
No regenera diagramas ni capturas; inserta placeholders para los pendientes.
"""

import os
import re
import sys
import markdown
import win32com.client as win32

# Constantes de Word (evita dependencia de carga dinámica de win32com.client.constants)
WD_STORY = 6
WD_COLLAPSE_END = 0
WD_PAGE_BREAK = 7
WD_ALIGN_PARAGRAPH_LEFT = 0
WD_ALIGN_PARAGRAPH_CENTER = 1
WD_ALIGN_PARAGRAPH_RIGHT = 2
WD_STYLE_TITLE = -63
WD_STYLE_SUBTITLE = -75
WD_STYLE_HEADING1 = -2
WD_STYLE_HEADING2 = -3
WD_STYLE_HEADING3 = -4
WD_WRAP_INLINE = 7
WD_FORMAT_XML_DOCUMENT = 16
MSO_SHAPE_RECTANGLE = 1

# Rutas
BASE = os.path.dirname(os.path.abspath(__file__))
MD_PATH = os.path.join(BASE, '16_DOCUMENTO_SEMESTRAL_FINAL.md')
OUT_PATH = os.path.join(BASE, 'CDC_DOCUMENTO_SEMESTRAL_PRELIMINAR.docx')
CAPTURAS_DIR = os.path.join(os.path.dirname(BASE), '08_Sustentacion', 'capturas')
DIAGRAMAS_DIR = os.path.join(os.path.dirname(BASE), '05_Diagramas_UML', 'png')
TEMP_HTML = os.path.join(os.environ['TEMP'], 'opencode', 'cdc_preliminar.html')

# Colores Word (RGB como entero)
COLOR_VERDE_FISC = 0x123D2B
COLOR_GRIS = 0x808080


def leer_maestro():
    with open(MD_PATH, 'r', encoding='utf-8') as f:
        return f.read()


def extraer_portada(texto):
    """Extrae los metadatos de la portada del maestro."""
    lineas = texto.splitlines()
    portada = {
        'universidad': 'Universidad Tecnológica de Panamá',
        'facultad': 'Facultad de Ingeniería de Sistemas Computacionales (FISC)',
        'titulo': 'Campus Digital Companion (CDC)',
        'subtitulo': 'Documento semestral final',
        'metadatos': [],
        'version': '',
        'estado': '',
    }
    en_tabla = False
    for linea in lineas[:40]:
        if linea.startswith('| **Asignatura**'):
            en_tabla = True
        if en_tabla and linea.startswith('|'):
            celdas = [c.strip().strip('*` ') for c in linea.split('|')[1:-1]]
            if len(celdas) == 2 and celdas[0] and celdas[0] not in ('', '---'):
                portada['metadatos'].append((celdas[0], celdas[1]))
        if linea.startswith('**Versión:**'):
            portada['version'] = linea.replace('**Versión:**', '').strip()
        if linea.startswith('**Estado:**'):
            portada['estado'] = linea.replace('**Estado:**', '').strip()
    return portada


def preparar_html(texto):
    """Preprocesa el Markdown: conserva la portada, elimina el índice manual y deja un marcador para el TOC automático de Word."""
    lineas = texto.splitlines()

    # Eliminar la sección de índice general del maestro; se reemplazará por TOC automático de Word
    resultado = []
    i = 0
    while i < len(lineas):
        linea = lineas[i]
        if linea.strip() == '## Índice general':
            # Saltar hasta el siguiente separador '---'
            i += 1
            while i < len(lineas):
                if lineas[i].strip() == '---':
                    break
                i += 1
            i += 1
            continue
        resultado.append(linea)
        i += 1

    md = '\n'.join(resultado)

    # Insertar marcadores de figuras en el Markdown (texto plano que luego reemplazaremos)
    marcadores = [
        ('### 7.1.4 Relaciones UML', '\n\n[[FIGURA_1:Casos de uso general]]\n'),
        ('**Postcondiciones:** Aviso disponible para los destinatarios y asociado al emisor autenticado.',
         '\n\n[[FIGURA_2:Secuencia de CU-02.1 · Enviar un aviso académico]]\n\n[[FIGURA_3:Comunicación de CU-02.1 · Procesos de envío y consulta]]\n'),
        ('### 10.2 Componentes de la solución', '\n\n[[FIGURA_6:Diagrama de componentes (vista de desarrollo)]]\n'),
        ('### 10.3 Despliegue', '\n\n[[FIGURA_7:Diagrama de despliegue · Demostración LocalDB]]\n\n[[FIGURA_8:Diagrama de despliegue · Objetivo Azure SQL]]\n'),
        ('### 11.3 Flujo general', '\n\n[[FIGURA_4:Diagrama de paquetes (vista lógica)]]\n\n[[FIGURA_5:Diagrama de clases (vista lógica)]]\n'),
        ('### 14.6 Espacios reservados para capturas de pantalla',
         '\n\n[[CAPTURAS_INTERFAZ]]\n'),
    ]

    for buscar, insertar in marcadores:
        if buscar in md:
            md = md.replace(buscar, buscar + insertar, 1)
        else:
            print(f'Advertencia: no se encontró marcador para {insertar.strip()}', file=sys.stderr)

    # Convertir a HTML
    html_body = markdown.markdown(md, extensions=['tables', 'fenced_code'])

    # Reemplazar el primer separador horizontal (ubicado tras la portada) por el marcador del TOC
    placeholder_html = '<div style="page-break-before: always;"></div>\n<p>[TOC_PLACEHOLDER]</p>\n<div style="page-break-after: always;"></div>'
    html_body = html_body.replace('<hr />', placeholder_html, 1)

    # Envolver en HTML completo con estilos para Word
    html = f'''<!DOCTYPE html>
<html>
<head>
<meta charset="utf-8">
<style>
body {{ font-family: "Times New Roman", Times, serif; font-size: 12pt; line-height: 1.5; color: #000000; }}
h1 {{ font-size: 18pt; color: #123D2B; font-weight: bold; margin-top: 18pt; margin-bottom: 6pt; }}
h2 {{ font-size: 16pt; color: #123D2B; font-weight: bold; margin-top: 16pt; margin-bottom: 6pt; }}
h3 {{ font-size: 14pt; color: #123D2B; font-weight: bold; margin-top: 14pt; margin-bottom: 6pt; }}
h4 {{ font-size: 12pt; color: #123D2B; font-weight: bold; margin-top: 12pt; margin-bottom: 4pt; }}
th, td {{ border: 1px solid #666666; padding: 4px; vertical-align: top; }}
table {{ border-collapse: collapse; width: 100%; margin-bottom: 10pt; }}
code {{ font-family: Consolas, "Courier New", monospace; background: #f2f2f2; padding: 1px 3px; }}
pre {{ background: #f2f2f2; padding: 8px; font-family: Consolas, "Courier New", monospace; }}
li {{ margin-bottom: 3pt; }}
a {{ color: #123D2B; text-decoration: underline; }}
</style>
</head>
<body>
{html_body}
</body>
</html>'''

    os.makedirs(os.path.dirname(TEMP_HTML), exist_ok=True)
    with open(TEMP_HTML, 'w', encoding='utf-8') as f:
        f.write(html)
    return TEMP_HTML


def agregar_portada(word, doc, portada):
    sel = word.Selection
    sel.HomeKey(WD_STORY)

    def escribir_linea(texto, estilo=None, negrita=False, tamano=12, color=None, alinear=None):
        sel.TypeText(texto)
        rng = sel.Paragraphs(sel.Paragraphs.Count).Range
        if estilo:
            rng.Style = estilo
        rng.Font.Bold = negrita
        rng.Font.Size = tamano
        if color:
            rng.Font.Color = color
        if alinear:
            rng.ParagraphFormat.Alignment = alinear
        sel.TypeParagraph()

    # Limpiar párrafo inicial vacío del documento nuevo
    if doc.Paragraphs.Count == 1 and not doc.Paragraphs(1).Range.Text.strip():
        doc.Paragraphs(1).Range.Text = ''
        sel.HomeKey(WD_STORY)

    escribir_linea(portada['universidad'], estilo=WD_STYLE_TITLE, negrita=True, tamano=24,
                   color=COLOR_VERDE_FISC, alinear=WD_ALIGN_PARAGRAPH_CENTER)
    escribir_linea(portada['facultad'], estilo=WD_STYLE_SUBTITLE, negrita=True, tamano=16,
                   alinear=WD_ALIGN_PARAGRAPH_CENTER)
    escribir_linea('', tamano=12)
    escribir_linea('', tamano=12)
    escribir_linea(portada['titulo'], estilo=WD_STYLE_TITLE, negrita=True, tamano=28,
                   color=COLOR_VERDE_FISC, alinear=WD_ALIGN_PARAGRAPH_CENTER)
    escribir_linea(portada['subtitulo'], estilo=WD_STYLE_SUBTITLE, tamano=18,
                   alinear=WD_ALIGN_PARAGRAPH_CENTER)
    escribir_linea('', tamano=12)

    # Tabla de metadatos
    rng = sel.Range
    filas = len(portada['metadatos']) + 1
    tabla = doc.Tables.Add(rng, filas, 2)
    tabla.Range.Font.Size = 12
    tabla.Range.ParagraphFormat.Alignment = WD_ALIGN_PARAGRAPH_LEFT
    tabla.Borders.Enable = True
    tabla.Cell(1, 1).Range.Text = 'Campo'
    tabla.Cell(1, 2).Range.Text = 'Valor'
    for i, (campo, valor) in enumerate(portada['metadatos'], start=2):
        tabla.Cell(i, 1).Range.Text = campo
        tabla.Cell(i, 2).Range.Text = valor
    # Posicionar el cursor al final del documento, fuera de la tabla recién creada
    rng = doc.Content
    rng.Collapse(Direction=WD_COLLAPSE_END)
    rng.InsertParagraphAfter()
    rng.Collapse(Direction=WD_COLLAPSE_END)
    sel.Range = rng

    # Versión y estado
    if portada['version']:
        escribir_linea(portada['version'], tamano=11)
        sel.Paragraphs(sel.Paragraphs.Count).Range.Font.Italic = True
    if portada['estado']:
        escribir_linea(portada['estado'], tamano=11)
        sel.Paragraphs(sel.Paragraphs.Count).Range.Font.Italic = True



def insertar_indice_general(doc, word):
    sel = word.Selection

    # Título "Índice general"
    p = sel.Paragraphs.Add()
    p.Range.Text = 'Índice general\n'
    p.Range.Style = WD_STYLE_HEADING1
    p.Range.Font.Color = COLOR_VERDE_FISC
    sel.Collapse(WD_COLLAPSE_END)

    # Insertar TOC
    rng = sel.Range
    doc.TablesOfContents.Add(
        Range=rng,
        UseHeadingStyles=True,
        UpperHeadingLevel=1,
        LowerHeadingLevel=3,
        IncludePageNumbers=True,
        RightAlignPageNumbers=True,
        UseHyperlinks=True,
        HidePageNumbersInWeb=False,
    )
    sel.Collapse(WD_COLLAPSE_END)



def insertar_placeholder_figura(doc, num, titulo):
    """Inserta un recuadro de placeholder para una figura."""
    txt = f'Figura {num} · {titulo}\n'
    for para in doc.Paragraphs:
        if f'[[FIGURA_{num}:{titulo}]]' in para.Range.Text:
            rng = para.Range
            rng.Text = ''
            # Insertar cuadro de texto descriptivo
            shape = doc.Shapes.AddShape(
                MSO_SHAPE_RECTANGLE,
                Left=72,
                Top=72,
                Width=doc.PageSetup.TextColumns.Width - 72,
                Height=60,
                Anchor=rng,
            )
            shape.TextFrame.TextRange.Text = f'Espacio reservado para Figura {num}: {titulo}.\nNo insertar versión obsoleta; esperar entrega definitiva de StarUML.'
            shape.TextFrame.TextRange.Font.Italic = True
            shape.TextFrame.TextRange.Font.Color = COLOR_GRIS
            shape.TextFrame.TextRange.ParagraphFormat.Alignment = WD_ALIGN_PARAGRAPH_CENTER
            shape.Fill.ForeColor.RGB = 0xF2F2F2
            shape.Line.ForeColor.RGB = COLOR_GRIS
            shape.WrapFormat.Type = WD_WRAP_INLINE
            # Pie de figura
            p = doc.Content.Paragraphs.Add(rng)
            p.Range.Text = f'Figura {num}. {titulo} (pendiente de validación con diagrama definitivo de StarUML).\n'
            p.Range.Font.Size = 10
            p.Range.Font.Italic = True
            p.Range.ParagraphFormat.Alignment = WD_ALIGN_PARAGRAPH_CENTER
            return True
    return False


def insertar_capturas(doc):
    """Inserta capturas disponibles en la sección de interfaz."""
    capturas = [
        ('Estudiante_inicio.png', 'Menú principal del estudiante'),
        ('Docente_inicio.png', 'Menú principal del docente'),
        ('Dialogo_NuevoAviso.png', 'Envío de aviso (FrmNuevoAviso)'),
        ('Estudiante_notificaciones.png', 'Bandeja de notificaciones del estudiante'),
        ('Docente_validacion.png', 'Validación de respuestas'),
        ('Estudiante_habitos.png', 'Registro de hábitos'),
    ]

    # Buscar el marcador [[CAPTURAS_INTERFAZ]]
    insert_point = None
    for para in doc.Paragraphs:
        if '[[CAPTURAS_INTERFAZ]]' in para.Range.Text:
            rng = para.Range
            rng.Text = ''
            insert_point = rng
            break

    if insert_point is None:
        print('No se encontró marcador de capturas', file=sys.stderr)
        return

    # Insertar nota
    p = doc.Content.Paragraphs.Add(insert_point)
    p.Range.Text = 'Las siguientes capturas provienen de la carpeta histórica de sustentación. Las capturas de los formularios de acceso (FrmInicioSesion) y registro (FrmRegistroEstudiante) deben regenerarse tras la apertura visual en el Diseñador.\n'
    p.Range.Font.Italic = True
    p.Range.Font.Size = 11

    fig_num = 9  # continuamos numeración de figuras
    for archivo, titulo in capturas:
        ruta = os.path.join(CAPTURAS_DIR, archivo)
        if not os.path.exists(ruta):
            # Placeholder
            p = doc.Content.Paragraphs.Add(insert_point)
            p.Range.Text = f'Figura {fig_num}. {titulo} — captura no disponible ({archivo}).\n'
            p.Range.Font.Italic = True
            p.Range.Font.Size = 10
            p.Range.ParagraphFormat.Alignment = WD_ALIGN_PARAGRAPH_CENTER
            fig_num += 1
            continue

        # Insertar imagen
        p = doc.Content.Paragraphs.Add(insert_point)
        p.Range.Text = f'{titulo}\n'
        p.Range.Font.Bold = True
        p.Range.Font.Size = 11
        try:
            shape = doc.InlineShapes.AddPicture(ruta, False, True, insert_point)
            # Ajustar ancho máximo a 15 cm (aprox 425 puntos)
            max_width = 425
            if shape.Width > max_width:
                scale = max_width / shape.Width
                shape.Width = max_width
                shape.Height = int(shape.Height * scale)
        except Exception as e:
            print(f'Error insertando {archivo}: {e}', file=sys.stderr)

        p = doc.Content.Paragraphs.Add(insert_point)
        p.Range.Text = f'Figura {fig_num}. {titulo}.\n'
        p.Range.Font.Size = 10
        p.Range.Font.Italic = True
        p.Range.ParagraphFormat.Alignment = WD_ALIGN_PARAGRAPH_CENTER
        fig_num += 1


def ajustar_estilos_encabezados(doc):
    """El maestro usa ## para secciones principales. Subimos un nivel para que Word las trate como Heading 1."""
    mapeo = {
        'Heading 2': 'Heading 1',
        'Heading 3': 'Heading 2',
        'Heading 4': 'Heading 3',
        'Título 2': 'Título 1',
        'Título 3': 'Título 2',
        'Título 4': 'Título 3',
    }
    for para in doc.Paragraphs:
        estilo = para.Style.NameLocal
        if estilo in mapeo:
            # No tocar la portada ni el índice general ya insertado manualmente como Heading 1
            texto = para.Range.Text.strip()
            if texto and texto != 'Índice general':
                para.Style = mapeo[estilo]
        if estilo == 'Normal (Web)':
            para.Style = 'Normal'

    # No eliminar párrafos vacíos iniciales para no afectar la portada


def aplicar_estilos_adicionales(doc):
    """Ajustes finales de formato."""
    # Asegurar que los encabezados tengan color verde FISC
    for para in doc.Paragraphs:
        estilo = para.Style.NameLocal
        if estilo in ('Heading 1', 'Heading 2', 'Heading 3', 'Título 1', 'Título 2', 'Título 3'):
            para.Range.Font.Color = COLOR_VERDE_FISC


def aplicar_estilos_portada(doc):
    """Convierte los encabezados de la portada importada en estilos Título/Subtítulo para que no aparezcan en el TOC."""
    targets = [
        ('Universidad Tecnológica de Panamá', WD_STYLE_TITLE),
        ('Facultad de Ingeniería de Sistemas Computacionales (FISC)', WD_STYLE_SUBTITLE),
        ('Campus Digital Companion (CDC)', WD_STYLE_TITLE),
        ('Documento semestral final', WD_STYLE_SUBTITLE),
    ]
    for para in doc.Paragraphs:
        texto = para.Range.Text.strip()
        for phrase, style in targets:
            if phrase in texto:
                try:
                    para.Style = style
                except Exception:
                    pass
                break


def insertar_toc_en_placeholder(doc, word):
    """Busca el marcador [TOC_PLACEHOLDER], lo reemplaza por el título y el TOC automático."""
    for para in doc.Paragraphs:
        if '[TOC_PLACEHOLDER]' in para.Range.Text:
            rng = para.Range
            rng.Text = 'Índice general\n'
            try:
                rng.Style = 'Normal'
            except Exception:
                pass
            rng.Font.Name = 'Times New Roman'
            rng.Font.Size = 18
            rng.Font.Bold = True
            rng.Font.Color = COLOR_VERDE_FISC

            # Crear un párrafo nuevo inmediatamente después del título para el TOC
            rng.Collapse(Direction=WD_COLLAPSE_END)
            rng.InsertParagraphAfter()
            rng.Collapse(Direction=WD_COLLAPSE_END)

            doc.TablesOfContents.Add(
                Range=rng,
                UseHeadingStyles=True,
                UpperHeadingLevel=1,
                LowerHeadingLevel=3,
                IncludePageNumbers=True,
                RightAlignPageNumbers=True,
                UseHyperlinks=True,
                HidePageNumbersInWeb=False,
            )
            return True
    return False


def generar():
    texto = leer_maestro()
    html_path = preparar_html(texto)

    word = win32.Dispatch("Word.Application")
    word.Visible = False
    word.DisplayAlerts = False

    try:
        # Crear documento vacío e importar el maestro (portada + contenido)
        doc = word.Documents.Add()
        sel = word.Selection
        sel.InsertFile(html_path)

        # 1. Estilos de portada
        aplicar_estilos_portada(doc)

        # 2. Subir un nivel los encabezados del contenido (## -> Heading 1)
        ajustar_estilos_encabezados(doc)

        # 3. Insertar índice general automático en el marcador reservado
        if not insertar_toc_en_placeholder(doc, word):
            print('Advertencia: no se encontró el marcador [TOC_PLACEHOLDER]', file=sys.stderr)

        # 4. Insertar placeholders de figuras y capturas
        figuras = [
            (1, 'Casos de uso general'),
            (2, 'Secuencia de CU-02.1 · Enviar un aviso académico'),
            (3, 'Comunicación de CU-02.1 · Procesos de envío y consulta'),
            (4, 'Diagrama de paquetes (vista lógica)'),
            (5, 'Diagrama de clases (vista lógica)'),
            (6, 'Diagrama de componentes (vista de desarrollo)'),
            (7, 'Diagrama de despliegue · Demostración LocalDB'),
            (8, 'Diagrama de despliegue · Objetivo Azure SQL'),
        ]
        for num, titulo in figuras:
            insertar_placeholder_figura(doc, num, titulo)

        insertar_capturas(doc)

        aplicar_estilos_adicionales(doc)

        # Actualizar TOC con los estilos de encabezado ya ajustados
        try:
            doc.TablesOfContents(1).Update()
        except Exception as e:
            print(f'No se pudo actualizar el TOC: {e}', file=sys.stderr)

        # Guardar DOCX
        if os.path.exists(OUT_PATH):
            os.remove(OUT_PATH)
        doc.SaveAs2(OUT_PATH, FileFormat=WD_FORMAT_XML_DOCUMENT)
        doc.Close()
        print(f'DOCX generado: {OUT_PATH}')
    finally:
        word.Quit()


if __name__ == '__main__':
    generar()
