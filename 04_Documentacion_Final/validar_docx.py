from docx import Document
from docx.enum.shape import WD_INLINE_SHAPE
import os

path = r'04_Documentacion_Final/CDC_DOCUMENTO_SEMESTRAL_PRELIMINAR.docx'
doc = Document(path)

parrafos = len(doc.paragraphs)
tablas = len(doc.tables)
inline_shapes = len(doc.inline_shapes)

encabezados = {}
for p in doc.paragraphs:
    estilo = p.style.name
    if estilo.startswith('Heading') or estilo.startswith('Título'):
        encabezados[estilo] = encabezados.get(estilo, 0) + 1

print(f'Archivo: {path}')
print(f'Tamaño: {os.path.getsize(path)} bytes')
print(f'Párrafos: {parrafos}')
print(f'Tablas: {tablas}')
print(f'Imágenes inline: {inline_shapes}')
print('Encabezados por estilo:')
for estilo, cuenta in sorted(encabezados.items()):
    print(f'  {estilo}: {cuenta}')

# Verificar primeros y últimos párrafos
print('\nPrimeros 5 párrafos:')
for i, p in enumerate(doc.paragraphs[:5]):
    texto = p.text.strip().replace('\n', ' ')[:80]
    print(f'  {i+1}. [{p.style.name}] {texto}')

print('\nÚltimos 5 párrafos:')
for i, p in enumerate(doc.paragraphs[-5:]):
    texto = p.text.strip().replace('\n', ' ')[:80]
    print(f'  {i+1}. [{p.style.name}] {texto}')
