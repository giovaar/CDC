using System.IO.Compression;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;

namespace CDC.Documentacion;

/// <summary>
/// Escritor mínimo de documentos Word (.docx, OOXML) sin bibliotecas externas: estilos de título
/// (para el índice), párrafos con **negrita**, listas, tablas, imágenes, saltos de página,
/// secciones verticales u horizontales, índice automático y número de página en el pie.
/// </summary>
public sealed class Docx
{
    private const long EmuPorPulgada = 914400;
    private readonly StringBuilder cuerpo = new();
    private readonly List<(string Id, string Archivo, byte[] Datos)> imagenes = [];
    private bool horizontal;
    private int idDibujo = 1;
    private readonly string titulo;

    public Docx(string titulo) => this.titulo = titulo;

    private static string X(string t) => SecurityElement.Escape(t) ?? "";

    private static string Runs(string texto, string extra = "")
    {
        var sb = new StringBuilder();
        var partes = Regex.Split(texto, @"(\*\*.+?\*\*)");
        foreach (string p in partes.Where(p => p.Length > 0))
        {
            bool negrita = p.StartsWith("**") && p.EndsWith("**");
            string t = negrita ? p[2..^2] : p;
            var lineas = t.Split('\n');
            sb.Append($"<w:r><w:rPr>{(negrita ? "<w:b/>" : "")}{extra}</w:rPr>");
            for (int i = 0; i < lineas.Length; i++)
            {
                if (i > 0) sb.Append("<w:br/>");
                sb.Append($"<w:t xml:space=\"preserve\">{X(lineas[i])}</w:t>");
            }
            sb.Append("</w:r>");
        }
        return sb.ToString();
    }

    public Docx Parrafo(string texto, string estilo = "", string alineacion = "", string extraRun = "")
    {
        string ppr = (estilo.Length > 0 ? $"<w:pStyle w:val=\"{estilo}\"/>" : "") + (alineacion.Length > 0 ? $"<w:jc w:val=\"{alineacion}\"/>" : "");
        cuerpo.Append($"<w:p><w:pPr>{ppr}</w:pPr>{Runs(texto, extraRun)}</w:p>");
        return this;
    }

    public Docx P(string texto) => Parrafo(texto);
    public Docx H1(string t) => Parrafo(t, "Heading1");
    public Docx H2(string t) => Parrafo(t, "Heading2");
    public Docx H3(string t) => Parrafo(t, "Heading3");
    public Docx Nota(string t) => Parrafo(t, "Nota");

    public Docx Lista(IEnumerable<string> items, bool numerada = false)
    {
        int n = 1;
        foreach (string i in items)
            Parrafo((numerada ? $"{n++}. " : "• ") + i, "Lista");
        return this;
    }

    public Docx Tabla(string[] encabezados, IEnumerable<string[]> filas, int[]? anchosPorc = null)
    {
        double anchoTotal = (horizontal ? 9.6 : 6.5) * 1440;
        anchosPorc ??= Enumerable.Repeat(100 / encabezados.Length, encabezados.Length).ToArray();
        var anchos = anchosPorc.Select(p => (int)(anchoTotal * p / 100)).ToArray();
        var sb = new StringBuilder("<w:tbl><w:tblPr><w:tblStyle w:val=\"TablaCDC\"/><w:tblW w:w=\"5000\" w:type=\"pct\"/><w:tblLayout w:type=\"fixed\"/></w:tblPr><w:tblGrid>");
        foreach (int a in anchos) sb.Append($"<w:gridCol w:w=\"{a}\"/>");
        sb.Append("</w:tblGrid>");
        void Fila(string[] celdas, bool cabecera)
        {
            sb.Append(cabecera ? "<w:tr><w:trPr><w:tblHeader/><w:cantSplit/></w:trPr>" : "<w:tr><w:trPr><w:cantSplit/></w:trPr>");
            for (int i = 0; i < anchos.Length; i++)
            {
                string c = i < celdas.Length ? celdas[i] : "";
                string sombra = cabecera ? "<w:shd w:val=\"clear\" w:color=\"auto\" w:fill=\"123D2B\"/>" : "";
                sb.Append($"<w:tc><w:tcPr><w:tcW w:w=\"{anchos[i]}\" w:type=\"dxa\"/>{sombra}</w:tcPr>");
                foreach (string linea in c.Split("\n\n"))
                    sb.Append($"<w:p><w:pPr><w:pStyle w:val=\"Celda\"/></w:pPr>{Runs(linea, cabecera ? "<w:b/><w:color w:val=\"FFFFFF\"/>" : "")}</w:p>");
                sb.Append("</w:tc>");
            }
            sb.Append("</w:tr>");
        }
        Fila(encabezados, true);
        foreach (var f in filas) Fila(f, false);
        sb.Append("</w:tbl>");
        cuerpo.Append(sb).Append("<w:p/>");
        return this;
    }

    /// <summary>Inserta una imagen ajustada al área útil de la página actual (sin deformarla).</summary>
    public Docx Imagen(string ruta, string pie, double altoMaxPulgadas = 0)
    {
        if (!File.Exists(ruta)) return Nota($"[Imagen no disponible: {Path.GetFileName(ruta)}]");
        byte[] datos = File.ReadAllBytes(ruta);
        double anchoPx, altoPx, dpi;
        using (var img = Image.FromFile(ruta)) { anchoPx = img.Width; altoPx = img.Height; dpi = img.HorizontalResolution > 0 ? img.HorizontalResolution : 96; }
        double anchoIn = anchoPx / dpi, altoIn = altoPx / dpi;
        double maxW = horizontal ? 9.6 : 6.5, maxH = altoMaxPulgadas > 0 ? altoMaxPulgadas : (horizontal ? 5.9 : 8.2);
        double k = Math.Min(1, Math.Min(maxW / anchoIn, maxH / altoIn));
        long cx = (long)(anchoIn * k * EmuPorPulgada), cy = (long)(altoIn * k * EmuPorPulgada);
        string id = $"rImg{imagenes.Count + 1}";
        string archivo = $"imagen{imagenes.Count + 1}.png";
        imagenes.Add((id, archivo, datos));
        int n = idDibujo++;
        cuerpo.Append($"""
            <w:p><w:pPr><w:pStyle w:val="Figura"/><w:keepNext/></w:pPr><w:r><w:drawing><wp:inline distT="0" distB="0" distL="0" distR="0">
            <wp:extent cx="{cx}" cy="{cy}"/><wp:docPr id="{n}" name="Imagen {n}" descr="{X(pie)}"/>
            <a:graphic xmlns:a="http://schemas.openxmlformats.org/drawingml/2006/main"><a:graphicData uri="http://schemas.openxmlformats.org/drawingml/2006/picture">
            <pic:pic xmlns:pic="http://schemas.openxmlformats.org/drawingml/2006/picture"><pic:nvPicPr><pic:cNvPr id="{n}" name="{archivo}"/><pic:cNvPicPr/></pic:nvPicPr>
            <pic:blipFill><a:blip r:embed="{id}"/><a:stretch><a:fillRect/></a:stretch></pic:blipFill>
            <pic:spPr><a:xfrm><a:off x="0" y="0"/><a:ext cx="{cx}" cy="{cy}"/></a:xfrm><a:prstGeom prst="rect"><a:avLst/></a:prstGeom></pic:spPr></pic:pic>
            </a:graphicData></a:graphic></wp:inline></w:drawing></w:r></w:p>
            """);
        return Parrafo(pie, "Caption", "center");
    }

    public Docx SaltoPagina()
    {
        cuerpo.Append("<w:p><w:r><w:br w:type=\"page\"/></w:r></w:p>");
        return this;
    }

    private static string SectPr(bool hz) => hz
        ? "<w:sectPr><w:footerReference w:type=\"default\" r:id=\"rPie\"/><w:pgSz w:w=\"15840\" w:h=\"12240\" w:orient=\"landscape\"/><w:pgMar w:top=\"1008\" w:right=\"1008\" w:bottom=\"1008\" w:left=\"1008\" w:header=\"500\" w:footer=\"500\" w:gutter=\"0\"/></w:sectPr>"
        : "<w:sectPr><w:footerReference w:type=\"default\" r:id=\"rPie\"/><w:pgSz w:w=\"12240\" w:h=\"15840\"/><w:pgMar w:top=\"1440\" w:right=\"1440\" w:bottom=\"1440\" w:left=\"1440\" w:header=\"700\" w:footer=\"700\" w:gutter=\"0\"/></w:sectPr>";

    /// <summary>Cierra la sección actual y abre una nueva con la orientación indicada.</summary>
    public Docx Orientacion(bool nuevaHorizontal)
    {
        if (nuevaHorizontal == horizontal) return this;
        cuerpo.Append($"<w:p><w:pPr>{SectPr(horizontal)}</w:pPr></w:p>");
        horizontal = nuevaHorizontal;
        return this;
    }

    public bool Horizontal => horizontal;

    public Docx Indice()
    {
        cuerpo.Append("""
            <w:p><w:pPr><w:pStyle w:val="TOCHeading"/></w:pPr><w:r><w:t>Índice</w:t></w:r></w:p>
            <w:p><w:r><w:fldChar w:fldCharType="begin" w:dirty="true"/></w:r><w:r><w:instrText xml:space="preserve"> TOC \o "1-2" \h \z \u </w:instrText></w:r><w:r><w:fldChar w:fldCharType="separate"/></w:r>
            <w:r><w:t>Actualice el índice: clic derecho → «Actualizar campo» (Word lo propone al abrir el documento).</w:t></w:r><w:r><w:fldChar w:fldCharType="end"/></w:r></w:p>
            """);
        return SaltoPagina();
    }

    public void Guardar(string ruta)
    {
        string documento = $"""
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <w:document xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships" xmlns:wp="http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing" xmlns:a="http://schemas.openxmlformats.org/drawingml/2006/main" xmlns:pic="http://schemas.openxmlformats.org/drawingml/2006/picture">
            <w:body>{cuerpo}{SectPr(horizontal)}</w:body></w:document>
            """;
        var rels = new StringBuilder("""<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">""");
        rels.Append("""<Relationship Id="rEstilos" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/>""");
        rels.Append("""<Relationship Id="rAjustes" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/settings" Target="settings.xml"/>""");
        rels.Append("""<Relationship Id="rPie" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/footer" Target="footer1.xml"/>""");
        foreach (var (id, archivo, _) in imagenes)
            rels.Append($"""<Relationship Id="{id}" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/image" Target="media/{archivo}"/>""");
        rels.Append("</Relationships>");

        Directory.CreateDirectory(Path.GetDirectoryName(ruta)!);
        if (File.Exists(ruta)) File.Delete(ruta);
        using var zip = ZipFile.Open(ruta, ZipArchiveMode.Create);
        void Escribir(string nombre, string contenido)
        {
            using var w = new StreamWriter(zip.CreateEntry(nombre, CompressionLevel.Optimal).Open(), new UTF8Encoding(false));
            w.Write(contenido.Trim());
        }
        Escribir("[Content_Types].xml", """
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
            <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
            <Default Extension="xml" ContentType="application/xml"/>
            <Default Extension="png" ContentType="image/png"/>
            <Override PartName="/word/document.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml"/>
            <Override PartName="/word/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.styles+xml"/>
            <Override PartName="/word/settings.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.settings+xml"/>
            <Override PartName="/word/footer1.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.footer+xml"/>
            <Override PartName="/docProps/core.xml" ContentType="application/vnd.openxmlformats-package.core-properties+xml"/>
            </Types>
            """);
        Escribir("_rels/.rels", """
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
            <Relationship Id="r1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="word/document.xml"/>
            <Relationship Id="r2" Type="http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties" Target="docProps/core.xml"/>
            </Relationships>
            """);
        Escribir("docProps/core.xml", $"""
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <cp:coreProperties xmlns:cp="http://schemas.openxmlformats.org/package/2006/metadata/core-properties" xmlns:dc="http://purl.org/dc/elements/1.1/" xmlns:dcterms="http://purl.org/dc/terms/" xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">
            <dc:title>{X(titulo)}</dc:title><dc:creator>Grupo 2 · Ingeniería de Software II</dc:creator><dc:language>es-PA</dc:language>
            <dcterms:created xsi:type="dcterms:W3CDTF">{DateTime.UtcNow:yyyy-MM-ddTHH:mm:ssZ}</dcterms:created></cp:coreProperties>
            """);
        Escribir("word/document.xml", documento);
        Escribir("word/_rels/document.xml.rels", rels.ToString());
        Escribir("word/settings.xml", """
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <w:settings xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main"><w:updateFields w:val="true"/><w:defaultTabStop w:val="708"/><w:lang w:val="es-PA"/></w:settings>
            """);
        Escribir("word/footer1.xml", $"""
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <w:ftr xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main"><w:p><w:pPr><w:jc w:val="center"/></w:pPr>
            <w:r><w:rPr><w:sz w:val="16"/><w:color w:val="5E6B64"/></w:rPr><w:t xml:space="preserve">{X(titulo)} · Página </w:t></w:r>
            <w:r><w:rPr><w:sz w:val="16"/></w:rPr><w:fldChar w:fldCharType="begin"/></w:r><w:r><w:rPr><w:sz w:val="16"/></w:rPr><w:instrText xml:space="preserve"> PAGE </w:instrText></w:r><w:r><w:rPr><w:sz w:val="16"/></w:rPr><w:fldChar w:fldCharType="separate"/></w:r><w:r><w:rPr><w:sz w:val="16"/></w:rPr><w:t>1</w:t></w:r><w:r><w:rPr><w:sz w:val="16"/></w:rPr><w:fldChar w:fldCharType="end"/></w:r>
            </w:p></w:ftr>
            """);
        Escribir("word/styles.xml", Estilos);
        foreach (var (_, archivo, datos) in imagenes)
        {
            using var s = zip.CreateEntry("word/media/" + archivo, CompressionLevel.NoCompression).Open();
            s.Write(datos);
        }
    }

    private const string Estilos = """
        <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
        <w:styles xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main">
        <w:docDefaults><w:rPrDefault><w:rPr><w:rFonts w:ascii="Calibri" w:hAnsi="Calibri" w:eastAsia="Calibri" w:cs="Calibri"/><w:sz w:val="22"/><w:szCs w:val="22"/><w:lang w:val="es-PA"/></w:rPr></w:rPrDefault>
        <w:pPrDefault><w:pPr><w:spacing w:after="120" w:line="264" w:lineRule="auto"/></w:pPr></w:pPrDefault></w:docDefaults>
        <w:style w:type="paragraph" w:default="1" w:styleId="Normal"><w:name w:val="Normal"/><w:qFormat/></w:style>
        <w:style w:type="paragraph" w:styleId="Title"><w:name w:val="Title"/><w:basedOn w:val="Normal"/><w:qFormat/><w:pPr><w:jc w:val="center"/><w:spacing w:before="240" w:after="240"/></w:pPr><w:rPr><w:b/><w:color w:val="123D2B"/><w:sz w:val="52"/></w:rPr></w:style>
        <w:style w:type="paragraph" w:styleId="Subtitle"><w:name w:val="Subtitle"/><w:basedOn w:val="Normal"/><w:qFormat/><w:pPr><w:jc w:val="center"/><w:spacing w:after="80"/></w:pPr><w:rPr><w:color w:val="247A48"/><w:sz w:val="28"/></w:rPr></w:style>
        <w:style w:type="paragraph" w:styleId="Heading1"><w:name w:val="heading 1"/><w:basedOn w:val="Normal"/><w:next w:val="Normal"/><w:qFormat/><w:pPr><w:keepNext/><w:pageBreakBefore/><w:spacing w:before="120" w:after="160"/><w:pBdr><w:bottom w:val="single" w:sz="12" w:space="4" w:color="247A48"/></w:pBdr><w:outlineLvl w:val="0"/></w:pPr><w:rPr><w:b/><w:color w:val="123D2B"/><w:sz w:val="34"/></w:rPr></w:style>
        <w:style w:type="paragraph" w:styleId="Heading2"><w:name w:val="heading 2"/><w:basedOn w:val="Normal"/><w:next w:val="Normal"/><w:qFormat/><w:pPr><w:keepNext/><w:spacing w:before="280" w:after="100"/><w:outlineLvl w:val="1"/></w:pPr><w:rPr><w:b/><w:color w:val="247A48"/><w:sz w:val="27"/></w:rPr></w:style>
        <w:style w:type="paragraph" w:styleId="Heading3"><w:name w:val="heading 3"/><w:basedOn w:val="Normal"/><w:next w:val="Normal"/><w:qFormat/><w:pPr><w:keepNext/><w:spacing w:before="200" w:after="60"/><w:outlineLvl w:val="2"/></w:pPr><w:rPr><w:b/><w:color w:val="123D2B"/><w:sz w:val="23"/></w:rPr></w:style>
        <w:style w:type="paragraph" w:styleId="TOCHeading"><w:name w:val="TOC Heading"/><w:basedOn w:val="Normal"/><w:pPr><w:spacing w:after="200"/></w:pPr><w:rPr><w:b/><w:color w:val="123D2B"/><w:sz w:val="34"/></w:rPr></w:style>
        <w:style w:type="paragraph" w:styleId="TOC1"><w:name w:val="toc 1"/><w:basedOn w:val="Normal"/><w:pPr><w:spacing w:after="60"/></w:pPr><w:rPr><w:b/></w:rPr></w:style>
        <w:style w:type="paragraph" w:styleId="TOC2"><w:name w:val="toc 2"/><w:basedOn w:val="Normal"/><w:pPr><w:spacing w:after="40"/><w:ind w:left="360"/></w:pPr></w:style>
        <w:style w:type="paragraph" w:styleId="Caption"><w:name w:val="caption"/><w:basedOn w:val="Normal"/><w:pPr><w:spacing w:after="240"/></w:pPr><w:rPr><w:i/><w:color w:val="5E6B64"/><w:sz w:val="18"/></w:rPr></w:style>
        <w:style w:type="paragraph" w:styleId="Figura"><w:name w:val="Figura"/><w:basedOn w:val="Normal"/><w:pPr><w:jc w:val="center"/><w:spacing w:before="120" w:after="40"/></w:pPr></w:style>
        <w:style w:type="paragraph" w:styleId="Lista"><w:name w:val="Lista CDC"/><w:basedOn w:val="Normal"/><w:pPr><w:spacing w:after="60"/><w:ind w:left="360" w:hanging="240"/></w:pPr></w:style>
        <w:style w:type="paragraph" w:styleId="Nota"><w:name w:val="Nota CDC"/><w:basedOn w:val="Normal"/><w:pPr><w:shd w:val="clear" w:color="auto" w:fill="FFF4E0"/><w:spacing w:before="80" w:after="160"/><w:ind w:left="120" w:right="120"/></w:pPr><w:rPr><w:color w:val="6B4500"/><w:sz w:val="20"/></w:rPr></w:style>
        <w:style w:type="paragraph" w:styleId="Celda"><w:name w:val="Celda CDC"/><w:basedOn w:val="Normal"/><w:pPr><w:spacing w:before="20" w:after="20" w:line="240" w:lineRule="auto"/></w:pPr><w:rPr><w:sz w:val="19"/></w:rPr></w:style>
        <w:style w:type="table" w:styleId="TablaCDC"><w:name w:val="Tabla CDC"/><w:tblPr><w:tblBorders><w:top w:val="single" w:sz="4" w:color="BFD3C6"/><w:left w:val="single" w:sz="4" w:color="BFD3C6"/><w:bottom w:val="single" w:sz="4" w:color="BFD3C6"/><w:right w:val="single" w:sz="4" w:color="BFD3C6"/><w:insideH w:val="single" w:sz="4" w:color="BFD3C6"/><w:insideV w:val="single" w:sz="4" w:color="BFD3C6"/></w:tblBorders><w:tblCellMar><w:top w:w="40" w:type="dxa"/><w:left w:w="90" w:type="dxa"/><w:bottom w:w="40" w:type="dxa"/><w:right w:w="90" w:type="dxa"/></w:tblCellMar></w:tblPr></w:style>
        </w:styles>
        """;
}
