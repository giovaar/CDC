import win32com.client as win32
import os

# Constantes
WD_FORMAT_PDF = 17
WD_STORY = 6

path_docx = r'04_Documentacion_Final/CDC_DOCUMENTO_SEMESTRAL_PRELIMINAR.docx'
path_pdf = r'04_Documentacion_Final/CDC_DOCUMENTO_SEMESTRAL_PRELIMINAR.pdf'

word = win32.Dispatch("Word.Application")
word.Visible = False
word.DisplayAlerts = False

try:
    doc = word.Documents.Open(os.path.abspath(path_docx))
    doc.SaveAs2(os.path.abspath(path_pdf), FileFormat=WD_FORMAT_PDF)
    doc.Close()
    print(f'PDF exportado: {path_pdf}')
    print(f'Tamaño: {os.path.getsize(path_pdf)} bytes')
finally:
    word.Quit()
