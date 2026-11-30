from docx import Document

path = r'04_Documentacion_Final/CDC_DOCUMENTO_SEMESTRAL_PRELIMINAR.docx'
doc = Document(path)

print('Primeros 40 párrafos:')
for i, p in enumerate(doc.paragraphs[:40]):
    texto = p.text.strip().replace('\n', ' ')[:100]
    print(f'{i+1:3}. [{p.style.name:25}] {texto}')

print('\nTablas:')
for i, t in enumerate(doc.tables[:5]):
    print(f'Tabla {i+1}: {len(t.rows)} filas x {len(t.columns)} columnas')
    if i == 0:
        for row in t.rows[:3]:
            print('  | '.join([c.text.strip()[:30] for c in row.cells]))

print('\nImágenes inline:', len(doc.inline_shapes))
print('Formas flotantes:', len(doc.shapes))
