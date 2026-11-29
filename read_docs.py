import os
try:
    import docx
    doc = docx.Document(r'C:\Users\Vadim\Desktop\kurs\02-логическая схема БД (издательская компани) (1).docx')
    print('=== DOCX: 02-логическая схема БД ===')
    print('\n'.join([p.text for p in doc.paragraphs if p.text.strip()]))
except Exception as e:
    print('DOCX Error:', e)

try:
    from pypdf import PdfReader
    reader = PdfReader(r'C:\Users\Vadim\Desktop\kurs\Пигаль П.Б. ПСП. Методические рекомендации и требования. Курсовой проект.pdf')
    print('\n=== PDF: Методичка (первые 3 стр.) ===')
    for i in range(min(3, len(reader.pages))):
        print(reader.pages[i].extract_text()[:1500])
except Exception as e:
    print('PDF Error:', e)

try:
    # For .doc we might need a different approach, let's just try docx first or skip if it's old format
    print('\n=== DOC: Бланк задания ===')
    print('(Если это старый .doc, python-docx может не открыть. Попробуем.)')
    doc = docx.Document(r'C:\Users\Vadim\Desktop\kurs\Бланк задания для выполнения курсового проекта.doc')
    print('\n'.join([p.text for p in doc.paragraphs if p.text.strip()]))
except Exception as e:
    print('DOC Error (возможно, старый формат .doc):', e)
