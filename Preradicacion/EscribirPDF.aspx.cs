/*
 * Archivo: EscribirPDF.aspx.cs
 * Propósito: Generación/escritura de PDF a partir de datos del trámite.
 * Nota de auditoría: Este archivo fue documentado con comentarios descriptivos (sin alterar la lógica).
 * Fecha de documentación: 2026-02-11
 */

﻿using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

/// <summary>
/// Code-behind de la página EscribirPDF. Implementa lógica de UI y flujo del proceso.
/// </summary>
public partial class EscribirPDF : System.Web.UI.Page
{
    
    /// <summary>
    /// Manejador de ciclo de vida de la página WebForms.
    /// </summary>
    /// <param name="sender">Parámetro del método.</param>
    /// <param name="e">Parámetro del método.</param>
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            FechaHoy();
        }
    }
    /// <summary>
    /// Realiza una operación asociada al flujo de la página.
    /// </summary>
    /// <returns>Resultado de la operación.</returns>
    private string FechaHoy()
    {
        string sDia, sMes, sAno;
        string FechaHoy;
        string HoraMinutos;
        sDia = DateTime.Now.Day.ToString().Length == 1 ? "0" + DateTime.Now.Day.ToString() : DateTime.Now.Day.ToString();
        sMes = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
        sAno = DateTime.Now.Year.ToString();
        HoraMinutos = DateTime.Now.Hour.ToString()+":" + DateTime.Now.Minute.ToString();
        FechaHoy = sDia +"/"+ sMes + "/" + sAno;
        return FechaHoy;
    }
    /// <summary>
    /// Realiza una operación asociada al flujo de la página.
    /// </summary>
    /// <returns>Resultado de la operación.</returns>
    private DataTable TableEjemplo()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("TipoBeneficiario"); // 0=cotizante, 1=conyuge, 2=beneficiario
        dt.Columns.Add("Nombre1");
        dt.Columns.Add("Nombre2");
        dt.Columns.Add("Apellido1");
        dt.Columns.Add("Apellido2");
        dt.Columns.Add("Parentesco");
        dt.Columns.Add("TipoDocumento");
        dt.Columns.Add("BeneficiarioId");
        dt.Columns.Add("FechaNacimiento");
        dt.Columns.Add("IdGenero");

        dt.Columns.Add("IdGeneroIdent", typeof(string));
        dt.Columns.Add("SexoOtro", typeof(string));
        dt.Columns.Add("IdNacionalidad", typeof(string));
        dt.Columns.Add("IdPais", typeof(string));
        dt.Columns.Add("DptoLugar", typeof(string));
        dt.Columns.Add("CiudadLugar", typeof(string));

        // Cotizante
        dt.Rows.Add("0", "LUIS", "FERNANDO", "RAMIREZ", "ZURITA", "Cotizante", "CC", "123456789", "01/15/1980","1");
        // Conyuge
        dt.Rows.Add("1", "ANA", "FERNANDA", "MARTINEZ", "PEREZ", "Conyuge", "TI", "987654321", "07/21/1983", "2");
        // Beneficiarios
        dt.Rows.Add("2", "PEDRO", "FERNANDO", "RAMIREZ", "FERNANDO", "Hijo", "CE", "11223344", "04/12/2005", "1");
        dt.Rows.Add("2", "JUAN", "FERNANDO", "RAMIREZ", "FERNANDO", "Hijo", "RC", "22334455", "09/30/2008", "1");
        return dt;
    }

    /*private void PintarDatosPDF()
    {
        DataTable dtDatos = TableEjemplo();
        csAFE cCampos = new csAFE();

        string rutaJson = Server.MapPath("~/Pages/AFE/campos_FAE.json");
        List<PdfCamposFAE> campos = cCampos.LeerCamposDesdeJson(rutaJson);

        // Filtra los registros
        DataRow cotizante = dtDatos.AsEnumerable().FirstOrDefault(r => r["TipoBeneficiario"].ToString() == "0");
        DataRow conyuge = dtDatos.AsEnumerable().FirstOrDefault(r => r["TipoBeneficiario"].ToString() == "1");
        var beneficiarios = dtDatos.AsEnumerable().Where(r => r["TipoBeneficiario"].ToString() == "2").ToList();

    }*/

    /// <summary>
    /// Realiza una operación asociada al flujo de la página.
    /// </summary>
    /// <param name="maxWidth">Parámetro del método.</param>
    /// <param name="cadena">Parámetro del método.</param>
    /// <param name="Font">Parámetro del método.</param>
    /// <param name="gfx">Parámetro del método.</param>
    /// <returns>Resultado de la operación.</returns>
    private XFont CalcularFontText(double maxWidth,string cadena, XFont Font, XGraphics gfx)
    {
        //XFont fontXDir;
        //string Dir = "Carrera 70C No 1 86 Sur Plazuelas del hipodromo 1";
        //double maxWidth = 170; // ajusta según el tamaño de la celda en el PDF
                                // Medir ancho actual del texto
        //fontXDir = fontX;
        double textWidth1 = gfx.MeasureString(cadena, Font).Width;
        // Si el texto excede el ancho, reducir la fuente gradualmente
        while (textWidth1 > maxWidth && Font.Size > 4)
        {
            Font = new XFont("Arial", Font.Size - 0.3, XFontStyle.Regular);
            textWidth1 = gfx.MeasureString(cadena, Font).Width;
        }
        return Font;
    }
    /// <summary>
    /// Realiza una operación asociada al flujo de la página.
    /// </summary>
    /// <returns>Resultado de la operación.</returns>
    private byte[] Prueba()
    {
        DataTable dtDatos = TableEjemplo();
        csAFE cCampos = new csAFE();
       

        string rutaJson = Server.MapPath("~/Pages/AFE/campos_FAE.json");
        string json = System.IO.File.ReadAllText(rutaJson);
        var camposPorSeccion = JsonConvert.DeserializeObject<csAFE.PdfCamposPorSeccion>(json);

        // Filtra los registros
        DataRow cotizante = dtDatos.AsEnumerable().FirstOrDefault(r => r["TipoBeneficiario"].ToString() == "0");
        DataRow conyuge = dtDatos.AsEnumerable().FirstOrDefault(r => r["TipoBeneficiario"].ToString() == "1");
        var beneficiarios = dtDatos.AsEnumerable().Where(r => r["TipoBeneficiario"].ToString() == "2").ToList();


        // 1. Abrir el PDF existente
        PdfDocument document = PdfReader.Open(
            Server.MapPath("~/Firmas/FormularioUnico_NuevaEPS.pdf"),
            PdfDocumentOpenMode.Modify);

        // Solo trabajamos con la primera página (índice 0)
        PdfPage page = document.Pages[0];

        // 2. Obtener el XGraphics para dibujar
        XGraphics gfx = XGraphics.FromPdfPage(page, XGraphicsPdfPageOptions.Append);

        // 3. Elegir la fuente y tamaño adecuado (por ejemplo, Verdana 10 pt)
        XFont font = new XFont("sans-serif", 8, XFontStyle.Regular);
        XFont fontX = new XFont("sans-serif", 7, XFontStyle.Regular);
        // 2) Definir fuente y pincel con transparencia (0 = invisible, 255 = opaco)
        var fontMarca = new XFont("Arial", 60, XFontStyle.Bold);

        // Alpha = 80/255 → muy tenue; RGB = (150,150,150) para gris claro
        var brush = new XSolidBrush(XColor.FromArgb(80, 150, 150, 150));



        // --- Cotizante ---
        /*
        if (cotizante != null && camposPorSeccion.Cotizante != null)
        {
            foreach (var campo in camposPorSeccion.Cotizante)
            {
                if (campo.NombreCampo.StartsWith("TipoDocumento_"))
                {
                    string tipoDoc = cotizante["TipoDocumento"].ToString();
                    if (campo.Valor == tipoDoc)
                    {
                        gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                    }
                }
                else if (campo.NombreCampo.StartsWith("IdGenero_"))
                {
                    string tipoDoc = cotizante["IdGenero"].ToString();
                    if (campo.Valor == tipoDoc)
                    {
                        gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                    }
                }
                else
                {
                    string valor = string.Empty;
                    if (cotizante.Table.Columns.Contains(campo.NombreCampo) && cotizante[campo.NombreCampo] != null)
                    {                        
                        valor = cotizante[campo.NombreCampo].ToString();
                        gfx.DrawString(valor, font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                    } 
                    else
                    {
                        //Separar la fecha de nacimiento en dia mes y año
                        if (campo.NombreCampo.StartsWith("FechaNacimiento_"))
                        {
                            valor = cotizante["FechaNacimiento"].ToString();
                            partes = valor.Split('/');

                            if (campo.NombreCampo == "FechaNacimiento_dia")
                            {
                                gfx.DrawString(partes[0].ToString(), font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                            }
                            else if (campo.NombreCampo == "FechaNacimiento_mes")
                            {
                                gfx.DrawString(partes[1].ToString(), font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                            }
                            else if (campo.NombreCampo == "FechaNacimiento_ano")
                            {
                                gfx.DrawString(partes[2].ToString(), font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                            }
                        }

                    }
                }
            }
        }
        */

        //NoFormulario
        gfx.DrawString("No.Radicacion: 123455",
            fontX, XBrushes.Black, new XRect(70, 108, page.Width, page.Height), XStringFormats.TopLeft);

        //Tipo Tramite Afiliacion
        gfx.DrawString("X",
            fontX, XBrushes.Black, new XRect(70, 108, page.Width, page.Height), XStringFormats.TopLeft);

        //Tipo Tramite Reporte Novedades
        gfx.DrawString("X",
            fontX, XBrushes.Black, new XRect(140, 108, page.Width, page.Height), XStringFormats.TopLeft);

        //Tipo Afiliacion Cotizante
        gfx.DrawString("X",
            fontX, XBrushes.Black, new XRect(256, 108, page.Width, page.Height), XStringFormats.TopLeft);

        //Tipo Afiliacion Beneficiario
        gfx.DrawString("X",
            fontX, XBrushes.Black, new XRect(330, 108, page.Width, page.Height), XStringFormats.TopLeft);

        //Tipo Afiliacion Colectiva
        gfx.DrawString("X",
            fontX, XBrushes.Black, new XRect(384, 108, page.Width, page.Height), XStringFormats.TopLeft);

        //Tipo Afiliacion Institucional
        gfx.DrawString("X",
            fontX, XBrushes.Black, new XRect(447, 108, page.Width, page.Height), XStringFormats.TopLeft);

        //Tipo Afiliacion De oficio
        gfx.DrawString("X",
            fontX, XBrushes.Black, new XRect(505, 108, page.Width, page.Height), XStringFormats.TopLeft);

        //Regimen contributivo
        gfx.DrawString("X",
            fontX, XBrushes.Black, new XRect(572, 104, page.Width, page.Height), XStringFormats.TopLeft);

        //Regimen Subsidiado
        gfx.DrawString("X",
            fontX, XBrushes.Black, new XRect(572, 112, page.Width, page.Height), XStringFormats.TopLeft);
        
        //Fila 2
        //Contribucion solictaria SI
        gfx.DrawString("X",
            fontX, XBrushes.Black, new XRect(80, 128, page.Width, page.Height), XStringFormats.TopLeft);

        //Contribucion solictaria NO
        gfx.DrawString("X",
            fontX, XBrushes.Black, new XRect(96, 128, page.Width, page.Height), XStringFormats.TopLeft);

        //Tipo afiliado Cotizante
        gfx.DrawString("X",
            fontX, XBrushes.Black, new XRect(186, 122, page.Width, page.Height), XStringFormats.TopLeft);

        //Tipo afiliado Cabeza de familia
        gfx.DrawString("X",
            fontX, XBrushes.Black, new XRect(214, 128, page.Width, page.Height), XStringFormats.TopLeft);

        //Tipo afiliado Benficiario
        gfx.DrawString("X",
            fontX, XBrushes.Black, new XRect(282, 121, page.Width, page.Height), XStringFormats.TopLeft);

        //Tipo afiliado Afiliado adicional
        gfx.DrawString("X",
            fontX, XBrushes.Black, new XRect(296, 129, page.Width, page.Height), XStringFormats.TopLeft);

        //Tipo Cotizante Dependiente
        gfx.DrawString("X",
            fontX, XBrushes.Black, new XRect(406, 121, page.Width, page.Height), XStringFormats.TopLeft);

        //Tipo Cotizante Independiente
        gfx.DrawString("X",
            fontX, XBrushes.Black, new XRect(406, 129, page.Width, page.Height), XStringFormats.TopLeft);

        //Tipo Cotizante Pnesionado
        gfx.DrawString("X",
            fontX, XBrushes.Black, new XRect(473, 121, page.Width, page.Height), XStringFormats.TopLeft);

        //Codigo
        gfx.DrawString("X",
            fontX, XBrushes.Black, new XRect(502, 129, page.Width, page.Height), XStringFormats.TopLeft);
        //// 4. Coordenadas obtenidas previamente:
        //double x = 74;                   // en puntos (pt)
        //double y = 159;                  // en puntos (pt), origen abajo

        #region Pruebas

        //// 5. Dibujar el texto. Ajusta la alineación si lo deseas:

        ///*
        //gfx.DrawString("RESTREPO",
        //                font, XBrushes.Black, new XRect(74, 159, page.Width, page.Height), XStringFormats.TopLeft);

        //gfx.DrawString("ZURITA",
        //                font, XBrushes.Black, new XRect(234, 159, page.Width, page.Height), XStringFormats.TopLeft);

        //gfx.DrawString("LUIS",
        //                font, XBrushes.Black, new XRect(380, 159, page.Width, page.Height), XStringFormats.TopLeft);

        //gfx.DrawString("FERNANDO",
        //                font, XBrushes.Black, new XRect(512, 159, page.Width, page.Height), XStringFormats.TopLeft);
        //*/

        //CC
        gfx.DrawString("CC",
            fontX, XBrushes.Black, new XRect(140, 169, page.Width, page.Height), XStringFormats.TopLeft);

        ////MS
        //gfx.DrawString("X",
        //    fontX, XBrushes.Black, new XRect(82, 169, page.Width, page.Height), XStringFormats.TopLeft);

        ////CN
        //gfx.DrawString("X",
        //    fontX, XBrushes.Black, new XRect(95, 169, page.Width, page.Height), XStringFormats.TopLeft);        

        ////RC
        //gfx.DrawString("X",
        //    fontX, XBrushes.Black, new XRect(112, 169, page.Width, page.Height), XStringFormats.TopLeft);

        //TI
        gfx.DrawString("TI",
            fontX, XBrushes.Black, new XRect(125, 169, page.Width, page.Height), XStringFormats.TopLeft);


        //CE
        gfx.DrawString("PO",
            //fontX, XBrushes.Black, new XRect(95, 179, page.Width, page.Height), XStringFormats.TopLeft);
            fontX, XBrushes.Black, new XRect(110, 176, page.Width, page.Height), XStringFormats.TopLeft);

        ////SC
        //gfx.DrawString("X",
        //    fontX, XBrushes.Black, new XRect(82, 179, page.Width, page.Height), XStringFormats.TopLeft);

        ////CD
        //gfx.DrawString("X",
        //    fontX, XBrushes.Black, new XRect(112, 179, page.Width, page.Height), XStringFormats.TopLeft);

        ////AS
        //gfx.DrawString("X",
        //    fontX, XBrushes.Black, new XRect(125, 179, page.Width, page.Height), XStringFormats.TopLeft);


        ////PT
        //gfx.DrawString("X",
        //    fontX, XBrushes.Black, new XRect(140, 179, page.Width, page.Height), XStringFormats.TopLeft);


        //gfx.DrawString("8852278",
        //    font, XBrushes.Black, new XRect(275, 176, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo bilogico
        ////Femenino
        //gfx.DrawString("X",
        //    fontX, XBrushes.Black, new XRect(440, 170, page.Width, page.Height), XStringFormats.TopLeft);

        ////Masculino
        //gfx.DrawString("X",
        //    fontX, XBrushes.Black, new XRect(440, 178, page.Width, page.Height), XStringFormats.TopLeft);

        ////////////Sexo identificacion
        ////F
        //gfx.DrawString("X",
        //                fontX, XBrushes.Black, new XRect(512, 170, page.Width, page.Height), XStringFormats.TopLeft);

        ////M
        //gfx.DrawString("X",
        //                fontX, XBrushes.Black, new XRect(526, 170, page.Width, page.Height), XStringFormats.TopLeft);

        //// T
        //gfx.DrawString("X",
        //                fontX, XBrushes.Black, new XRect(540, 170, page.Width, page.Height), XStringFormats.TopLeft);

        //// NB
        //gfx.DrawString("X",
        //                fontX, XBrushes.Black, new XRect(556, 170, page.Width, page.Height), XStringFormats.TopLeft);

        //// Otro
        //gfx.DrawString("X",
        //                fontX, XBrushes.Black, new XRect(572, 170, page.Width, page.Height), XStringFormats.TopLeft);

        ////Cual
        //gfx.DrawString("Cual",
        //                font, XBrushes.Black, new XRect(534, 178, page.Width, page.Height), XStringFormats.TopLeft);

        ////////////// FIN
        /////
        ////Nacionalidad
        //gfx.DrawString("COLOMBIANA",
        //                font, XBrushes.Black, new XRect(36, 193, page.Width, page.Height), XStringFormats.TopLeft);

        ////Pais
        //gfx.DrawString("COLOMBIA",
        //                font, XBrushes.Black, new XRect(172, 193, page.Width, page.Height), XStringFormats.TopLeft);

        ////DEPARTAMENTO
        //gfx.DrawString("CUNDINAMARCA",
        //                font, XBrushes.Black, new XRect(265, 193, page.Width, page.Height), XStringFormats.TopLeft);

        ////MUNICIPIO
        //gfx.DrawString("BOGOTÁ",
        //                font, XBrushes.Black, new XRect(365, 193, page.Width, page.Height), XStringFormats.TopLeft);

        ////Dia
        //gfx.DrawString("19",
        //                font, XBrushes.Black, new XRect(512, 192, page.Width, page.Height), XStringFormats.TopLeft);
        ////Mes
        //gfx.DrawString("06",
        //                font, XBrushes.Black, new XRect(536, 192, page.Width, page.Height), XStringFormats.TopLeft);
        ////Año
        //gfx.DrawString("1980",
        //                font, XBrushes.Black, new XRect(560, 192, page.Width, page.Height), XStringFormats.TopLeft);

        ////Etnia
        //gfx.DrawString("6",
        //                font, XBrushes.Black, new XRect(34, 218, page.Width, page.Height), XStringFormats.TopLeft);

        ////Comunidad indigena
        //gfx.DrawString("23",
        //                font, XBrushes.Black, new XRect(72, 218, page.Width, page.Height), XStringFormats.TopLeft);

        ////Discapacidad Si
        //gfx.DrawString("X",
        //                font, XBrushes.Black, new XRect(120, 218, page.Width, page.Height), XStringFormats.TopLeft);
        ////Discapacidad No
        //gfx.DrawString("X",
        //                fontX, XBrushes.Black, new XRect(147, 218, page.Width, page.Height), XStringFormats.TopLeft);

        ////Cat.Discapacidad
        //gfx.DrawString("2",
        //                font, XBrushes.Black, new XRect(212, 216, page.Width, page.Height), XStringFormats.TopLeft);

        ////Tiene Sisben Si
        //gfx.DrawString("X",
        //                fontX, XBrushes.Black, new XRect(260, 218, page.Width, page.Height), XStringFormats.TopLeft);

        ////Tiene Sisben No
        //gfx.DrawString("X",
        //                fontX, XBrushes.Black, new XRect(284, 218, page.Width, page.Height), XStringFormats.TopLeft);

        ////Clasificacion sisben Nivel
        //gfx.DrawString("5",
        //                font, XBrushes.Black, new XRect(360, 218, page.Width, page.Height), XStringFormats.TopLeft);

        ////Grupo Caja1
        //gfx.DrawString("5",
        //                font, XBrushes.Black, new XRect(384, 218, page.Width, page.Height), XStringFormats.TopLeft);
        ////Grupo Caja2
        //gfx.DrawString("5",
        //                font, XBrushes.Black, new XRect(404, 218, page.Width, page.Height), XStringFormats.TopLeft);

        ////Grupo poblacional Especial
        gfx.DrawString("5",
                        font, XBrushes.Black, new XRect(488, 218, page.Width, page.Height), XStringFormats.TopLeft);

        ////ARL
        //gfx.DrawString("NOMBRE ARL",
        //                font, XBrushes.Black, new XRect(508, 218, page.Width, page.Height), XStringFormats.TopLeft);

        ////AFP
        //gfx.DrawString("NOMBRE AFP",
        //                font, XBrushes.Black, new XRect(30, 236, page.Width, page.Height), XStringFormats.TopLeft);

        ////IBC
        //gfx.DrawString("$2.000.000",
        //                font, XBrushes.Black, new XRect(140, 236, page.Width, page.Height), XStringFormats.TopLeft);

        ////tarifa Contribucion
        //gfx.DrawString("XXX",
        //                font, XBrushes.Black, new XRect(284, 236, page.Width, page.Height), XStringFormats.TopLeft);

        XFont fontXDir;
        string Dir = "Carrera 70C No 1 86 Sur Plazuelas del hipodromo 1, Torre 7 Apto 225";
        fontXDir = CalcularFontText(170, Dir, fontX, gfx);
        //double maxWidth1 = 170; // ajusta según el tamaño de la celda en el PDF
        //                        // Medir ancho actual del texto
        //fontXDir = fontX;
        //double textWidth1 = gfx.MeasureString(Dir, fontXDir).Width;
        //// Si el texto excede el ancho, reducir la fuente gradualmente
        //while (textWidth1 > maxWidth1 && fontXDir.Size > 4)
        //{
        //    fontXDir = new XFont("Arial", fontXDir.Size - 0.3, XFontStyle.Regular);
        //    textWidth1 = gfx.MeasureString(Dir, fontXDir).Width;
        //}

        ////Direccion
        gfx.DrawString(Dir,
                        fontXDir, XBrushes.Black, new XRect(422, 236, page.Width, page.Height), XStringFormats.TopLeft);

        ////Telefono fijo
        //gfx.DrawString("6777037",
        //                font, XBrushes.Black, new XRect(50, 252, page.Width, page.Height), XStringFormats.TopLeft);

        ////Telefono Celular
        //gfx.DrawString("3005072510",
        //                font, XBrushes.Black, new XRect(180, 252, page.Width, page.Height), XStringFormats.TopLeft);

        ////Correo
        //gfx.DrawString("LUREZU@HOTMAIL.COM",
        //                font, XBrushes.Black, new XRect(264, 252, page.Width, page.Height), XStringFormats.TopLeft);

        ////DEPARTAMENTO
        //gfx.DrawString("CUNDINAMARCA",
        //                font, XBrushes.Black, new XRect(454, 252, page.Width, page.Height), XStringFormats.TopLeft);

        ////MUNICIPIO
        //gfx.DrawString("BOGOTÁ",
        //                font, XBrushes.Black, new XRect(30, 268, page.Width, page.Height), XStringFormats.TopLeft);

        ////LOCALIDAD
        //gfx.DrawString("LOCALIDAD",
        //                font, XBrushes.Black, new XRect(170, 268, page.Width, page.Height), XStringFormats.TopLeft);

        ////Zona (Cabecera)
        //gfx.DrawString("X",
        //                fontX, XBrushes.Black, new XRect(412, 267, page.Width, page.Height), XStringFormats.TopLeft);

        ////Zona (Centro poblado)
        //gfx.DrawString("X",
        //                fontX, XBrushes.Black, new XRect(453, 267, page.Width, page.Height), XStringFormats.TopLeft);

        ////Zona (Rural disperso)
        //gfx.DrawString("X",
        //                fontX, XBrushes.Black, new XRect(495, 267, page.Width, page.Height), XStringFormats.TopLeft);

        ////Zona (Resto rural)
        //gfx.DrawString("X",
        //                fontX, XBrushes.Black, new XRect(530, 267, page.Width, page.Height), XStringFormats.TopLeft);

        ////IPS
        //gfx.DrawString("234",
        //                font, XBrushes.Black, new XRect(554, 267, page.Width, page.Height), XStringFormats.TopLeft);

        ////CONYUGUE O COMPAÑERA
        gfx.DrawString("PEREZ",
                        font, XBrushes.Black, new XRect(74, 294, page.Width, page.Height), XStringFormats.TopLeft);

        gfx.DrawString("ZAPATA",
                        font, XBrushes.Black, new XRect(234, 294, page.Width, page.Height), XStringFormats.TopLeft);

        gfx.DrawString("MARIA",
                        font, XBrushes.Black, new XRect(380, 294, page.Width, page.Height), XStringFormats.TopLeft);

        gfx.DrawString("MARIA",
                        font, XBrushes.Black, new XRect(512, 294, page.Width, page.Height), XStringFormats.TopLeft);

        //TIPO DOCUMENTO
        //TI
        gfx.DrawString("X",
            fontX, XBrushes.Black, new XRect(82, 305, page.Width, page.Height), XStringFormats.TopLeft);

        //SC
        gfx.DrawString("X",
            fontX, XBrushes.Black, new XRect(82, 314, page.Width, page.Height), XStringFormats.TopLeft);

        //CC
        gfx.DrawString("X",
            fontX, XBrushes.Black, new XRect(96, 305, page.Width, page.Height), XStringFormats.TopLeft);

        //CD
        gfx.DrawString("X",
            fontX, XBrushes.Black, new XRect(96, 314, page.Width, page.Height), XStringFormats.TopLeft);

        //Comodin unico
        gfx.DrawString("LU",
            fontX, XBrushes.Black, new XRect(96, 311, page.Width, page.Height), XStringFormats.TopLeft);

        //CE
        gfx.DrawString("X",
            fontX, XBrushes.Black, new XRect(112, 305, page.Width, page.Height), XStringFormats.TopLeft);

        //PT
        gfx.DrawString("X",
            fontX, XBrushes.Black, new XRect(112, 314, page.Width, page.Height), XStringFormats.TopLeft);

        //DOCUMENTO DE IDENTIDAD
        gfx.DrawString("1025636466",
            font, XBrushes.Black, new XRect(220, 310, page.Width, page.Height), XStringFormats.TopLeft);

        //Sexo bilogico
        //Femenino
        gfx.DrawString("X",
                        fontX, XBrushes.Black, new XRect(440, 306, page.Width, page.Height), XStringFormats.TopLeft);

        //Masculino
        gfx.DrawString("X",
                        fontX, XBrushes.Black, new XRect(440, 314, page.Width, page.Height), XStringFormats.TopLeft);

        ///////////// FIN
        /////

        //////////Sexo identificacion
        //F
        gfx.DrawString("X",
                        fontX, XBrushes.Black, new XRect(512, 306, page.Width, page.Height), XStringFormats.TopLeft);

        //M
        gfx.DrawString("X",
                        fontX, XBrushes.Black, new XRect(526, 306, page.Width, page.Height), XStringFormats.TopLeft);

        // T
        gfx.DrawString("X",
                        fontX, XBrushes.Black, new XRect(540, 306, page.Width, page.Height), XStringFormats.TopLeft);

        // NB
        gfx.DrawString("X",
                        fontX, XBrushes.Black, new XRect(556, 306, page.Width, page.Height), XStringFormats.TopLeft);

        // Otro
        gfx.DrawString("X",
                        fontX, XBrushes.Black, new XRect(572, 306, page.Width, page.Height), XStringFormats.TopLeft);

        //Cual
        gfx.DrawString("Cual",
                        font, XBrushes.Black, new XRect(534, 314, page.Width, page.Height), XStringFormats.TopLeft);

        //Nacionalidad
        gfx.DrawString("COLOMBIANA",
                        font, XBrushes.Black, new XRect(36, 328, page.Width, page.Height), XStringFormats.TopLeft);

        //Pais
        gfx.DrawString("COLOMBIA",
                        font, XBrushes.Black, new XRect(172, 328, page.Width, page.Height), XStringFormats.TopLeft);

        //DEPARTAMENTO
        gfx.DrawString("CUNDINAMARCA",
                        font, XBrushes.Black, new XRect(265, 328, page.Width, page.Height), XStringFormats.TopLeft);

        //MUNICIPIO
        gfx.DrawString("BOGOTÁ",
                        font, XBrushes.Black, new XRect(365, 328, page.Width, page.Height), XStringFormats.TopLeft);

        //Dia
        gfx.DrawString("20",
                        font, XBrushes.Black, new XRect(512, 328, page.Width, page.Height), XStringFormats.TopLeft);
        //Mes
        gfx.DrawString("02",
                        font, XBrushes.Black, new XRect(536, 328, page.Width, page.Height), XStringFormats.TopLeft);
        //Año
        gfx.DrawString("1990",
                        font, XBrushes.Black, new XRect(560, 328, page.Width, page.Height), XStringFormats.TopLeft);

        //////////// FIN

        /////Datos basicos de los beneficiarios
        /////
        //#region Datos basicos Beneficiario1

        ///////APELLIDOS Y NOMBRE DEL BENEFICIARIO 1
        //double maxWidth = 130; // ajusta según el tamaño de la celda en el PDF
        //                       // Medir ancho actual del texto
        //double textWidth = gfx.MeasureString("SANTIAGO MONTESINO YELLIANIS PATRICIA DE LA ROSA", fontX).Width;
        //// Si el texto excede el ancho, reducir la fuente gradualmente
        //while (textWidth > maxWidth && fontX.Size > 4)
        //{
        //    fontX = new XFont("Arial", fontX.Size - 0.3, XFontStyle.Regular);
        //    textWidth = gfx.MeasureString("SANTIAGO MONTESINO YELLIANIS PATRICIA DE LA ROSA", fontX).Width;
        //}

        XFont fontXNom;
        string Nom = "SANTIAGO MONTESINO YELLIANIS PATRICIA DE LA ROSA";
        fontXNom = CalcularFontText(130, Nom, fontX, gfx);

        gfx.DrawString(Nom,
                        fontXNom, XBrushes.Black, new XRect(32, 362, page.Width, page.Height), XStringFormats.TopLeft);

        ///////TIPO DE DOCUMENTO CN
        gfx.DrawString("X",
                        fontX, XBrushes.Black, new XRect(164, 362, page.Width, page.Height), XStringFormats.TopLeft);

        //CC
        gfx.DrawString("TO",
                       fontX, XBrushes.Black, new XRect(198, 362, page.Width, page.Height), XStringFormats.TopLeft);

        ////MS
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(172, 362, page.Width, page.Height), XStringFormats.TopLeft);

        ////RC
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(180, 362, page.Width, page.Height), XStringFormats.TopLeft);

        ////TI
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(188, 362, page.Width, page.Height), XStringFormats.TopLeft);

        ////CC
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(194, 362, page.Width, page.Height), XStringFormats.TopLeft);

        ////CE
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(202, 362, page.Width, page.Height), XStringFormats.TopLeft);

        ////SC
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(210, 362, page.Width, page.Height), XStringFormats.TopLeft);

        ////PA
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(218, 362, page.Width, page.Height), XStringFormats.TopLeft);

        ////CD
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(224, 362, page.Width, page.Height), XStringFormats.TopLeft);

        ////AS
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(232, 362, page.Width, page.Height), XStringFormats.TopLeft);

        ////PT
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(240, 362, page.Width, page.Height), XStringFormats.TopLeft);

        ////Numero identidad
        //gfx.DrawString("123456",
        //               fontX, XBrushes.Black, new XRect(265, 362, page.Width, page.Height), XStringFormats.TopLeft);

        ////Nacionalidad
        //gfx.DrawString("COLOMBIANA",
        //               fontX, XBrushes.Black, new XRect(332, 362, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Femenino
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(388, 362, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Masculino
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(400, 362, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Identificacion F
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(410, 362, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Identificacion M
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(418, 362, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Identificacion T
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(428, 362, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Identificacion NB
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(436, 362, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Identificacion Otro
        //gfx.DrawString("Otro",
        //               fontX, XBrushes.Black, new XRect(444, 362, page.Width, page.Height), XStringFormats.TopLeft);

        ////Pais
        //gfx.DrawString("COL",
        //               fontX, XBrushes.Black, new XRect(468, 362, page.Width, page.Height), XStringFormats.TopLeft);

        ////Departamento
        //gfx.DrawString("CUN",
        //               fontX, XBrushes.Black, new XRect(492, 362, page.Width, page.Height), XStringFormats.TopLeft);

        ////Municipio
        //gfx.DrawString("BOGT",
        //               fontX, XBrushes.Black, new XRect(514, 362, page.Width, page.Height), XStringFormats.TopLeft);

        ////Fecha nacimiento dia
        //gfx.DrawString("23",
        //               fontX, XBrushes.Black, new XRect(542, 362, page.Width, page.Height), XStringFormats.TopLeft);

        ////Fecha nacimiento mes
        //gfx.DrawString("04",
        //               fontX, XBrushes.Black, new XRect(558, 362, page.Width, page.Height), XStringFormats.TopLeft);

        ////Fecha nacimiento dia
        //gfx.DrawString("2011",
        //               fontX, XBrushes.Black, new XRect(570, 362, page.Width, page.Height), XStringFormats.TopLeft);

        //////Fin beneficiario 1
        //#endregion

        //#region Datos basicos Beneficiario2

        ///////APELLIDOS Y NOMBRE DEL BENEFICIARIO 1
        //gfx.DrawString("ANGULO PARDO SARA VANESSA",
        //                fontX, XBrushes.Black, new XRect(32, 372, page.Width, page.Height), XStringFormats.TopLeft);

        ///////TIPO DE DOCUMENTO CN
        //gfx.DrawString("X",
        //                fontX, XBrushes.Black, new XRect(164, 372, page.Width, page.Height), XStringFormats.TopLeft);

        ////MS
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(172, 372, page.Width, page.Height), XStringFormats.TopLeft);

        ////RC
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(180, 372, page.Width, page.Height), XStringFormats.TopLeft);

        ////TI
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(188, 372, page.Width, page.Height), XStringFormats.TopLeft);

        ////CC
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(194, 372, page.Width, page.Height), XStringFormats.TopLeft);

        ////CE
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(202, 372, page.Width, page.Height), XStringFormats.TopLeft);

        ////SC
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(210, 372, page.Width, page.Height), XStringFormats.TopLeft);

        ////PA
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(218, 372, page.Width, page.Height), XStringFormats.TopLeft);

        ////CD
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(224, 372, page.Width, page.Height), XStringFormats.TopLeft);

        ////AS
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(232, 372, page.Width, page.Height), XStringFormats.TopLeft);

        ////PT
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(240, 372, page.Width, page.Height), XStringFormats.TopLeft);

        ////Numero identidad
        //gfx.DrawString("123456",
        //               fontX, XBrushes.Black, new XRect(265, 372, page.Width, page.Height), XStringFormats.TopLeft);

        ////Nacionalidad
        //gfx.DrawString("COLOMBIANA",
        //               fontX, XBrushes.Black, new XRect(332, 372, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Femenino
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(388, 372, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Masculino
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(400, 372, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Identificacion F
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(410, 372, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Identificacion M
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(418, 372, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Identificacion T
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(428, 372, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Identificacion NB
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(436, 372, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Identificacion Otro
        //gfx.DrawString("Otro",
        //               fontX, XBrushes.Black, new XRect(444, 372, page.Width, page.Height), XStringFormats.TopLeft);

        ////Pais
        //gfx.DrawString("COL",
        //               fontX, XBrushes.Black, new XRect(468, 372, page.Width, page.Height), XStringFormats.TopLeft);

        ////Departamento
        //gfx.DrawString("CUN",
        //               fontX, XBrushes.Black, new XRect(492, 372, page.Width, page.Height), XStringFormats.TopLeft);

        ////Municipio
        //gfx.DrawString("BOGT",
        //               fontX, XBrushes.Black, new XRect(514, 372, page.Width, page.Height), XStringFormats.TopLeft);

        ////Fecha nacimiento dia
        //gfx.DrawString("23",
        //               fontX, XBrushes.Black, new XRect(542, 372, page.Width, page.Height), XStringFormats.TopLeft);

        ////Fecha nacimiento mes
        //gfx.DrawString("04",
        //               fontX, XBrushes.Black, new XRect(558, 372, page.Width, page.Height), XStringFormats.TopLeft);

        ////Fecha nacimiento dia
        //gfx.DrawString("2011",
        //               fontX, XBrushes.Black, new XRect(570, 372, page.Width, page.Height), XStringFormats.TopLeft);

        //////Fin beneficiario 2
        //#endregion

        //#region Datos basicos Beneficiario3

        ///////APELLIDOS Y NOMBRE DEL BENEFICIARIO 3
        //gfx.DrawString("RAMIREZ FONSECA JOSE LUIS",
        //                fontX, XBrushes.Black, new XRect(32, 382, page.Width, page.Height), XStringFormats.TopLeft);

        ///////TIPO DE DOCUMENTO CN
        //gfx.DrawString("X",
        //                fontX, XBrushes.Black, new XRect(164, 382, page.Width, page.Height), XStringFormats.TopLeft);

        ////MS
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(172, 382, page.Width, page.Height), XStringFormats.TopLeft);

        ////RC
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(180, 382, page.Width, page.Height), XStringFormats.TopLeft);

        ////TI
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(188, 382, page.Width, page.Height), XStringFormats.TopLeft);

        ////CC
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(194, 382, page.Width, page.Height), XStringFormats.TopLeft);

        ////CE
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(202, 382, page.Width, page.Height), XStringFormats.TopLeft);

        ////SC
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(210, 382, page.Width, page.Height), XStringFormats.TopLeft);

        ////PA
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(218, 382, page.Width, page.Height), XStringFormats.TopLeft);

        ////CD
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(224, 382, page.Width, page.Height), XStringFormats.TopLeft);

        ////AS
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(232, 382, page.Width, page.Height), XStringFormats.TopLeft);

        ////PT
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(240, 382, page.Width, page.Height), XStringFormats.TopLeft);

        ////Numero identidad
        //gfx.DrawString("123456",
        //               fontX, XBrushes.Black, new XRect(265, 382, page.Width, page.Height), XStringFormats.TopLeft);

        ////Nacionalidad
        //gfx.DrawString("COLOMBIANA",
        //               fontX, XBrushes.Black, new XRect(332, 382, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Femenino
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(388, 382, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Masculino
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(400, 382, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Identificacion F
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(410, 382, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Identificacion M
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(418, 382, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Identificacion T
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(428, 382, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Identificacion NB
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(436, 382, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Identificacion Otro
        //gfx.DrawString("Otro",
        //               fontX, XBrushes.Black, new XRect(444, 382, page.Width, page.Height), XStringFormats.TopLeft);

        ////Pais
        //gfx.DrawString("COL",
        //               fontX, XBrushes.Black, new XRect(468, 382, page.Width, page.Height), XStringFormats.TopLeft);

        ////Departamento
        //gfx.DrawString("CUN",
        //               fontX, XBrushes.Black, new XRect(492, 382, page.Width, page.Height), XStringFormats.TopLeft);

        ////Municipio
        //gfx.DrawString("BOGT",
        //               fontX, XBrushes.Black, new XRect(514, 382, page.Width, page.Height), XStringFormats.TopLeft);

        ////Fecha nacimiento dia
        //gfx.DrawString("23",
        //               fontX, XBrushes.Black, new XRect(542, 382, page.Width, page.Height), XStringFormats.TopLeft);

        ////Fecha nacimiento mes
        //gfx.DrawString("04",
        //               fontX, XBrushes.Black, new XRect(558, 382, page.Width, page.Height), XStringFormats.TopLeft);

        ////Fecha nacimiento dia
        //gfx.DrawString("2011",
        //               fontX, XBrushes.Black, new XRect(570, 382, page.Width, page.Height), XStringFormats.TopLeft);

        //////Fin beneficiario 3
        //#endregion

        //#region Datos basicos Beneficiario4

        ///////APELLIDOS Y NOMBRE DEL BENEFICIARIO 4
        //gfx.DrawString("SANCHEZ SANCHEZ DANIEL DAVID",
        //                fontX, XBrushes.Black, new XRect(32, 392, page.Width, page.Height), XStringFormats.TopLeft);

        ///////TIPO DE DOCUMENTO CN
        //gfx.DrawString("X",
        //                fontX, XBrushes.Black, new XRect(164, 392, page.Width, page.Height), XStringFormats.TopLeft);

        ////MS
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(172, 392, page.Width, page.Height), XStringFormats.TopLeft);

        ////RC
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(180, 392, page.Width, page.Height), XStringFormats.TopLeft);

        ////TI
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(188, 392, page.Width, page.Height), XStringFormats.TopLeft);

        ////CC
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(194, 392, page.Width, page.Height), XStringFormats.TopLeft);

        ////CE
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(202, 392, page.Width, page.Height), XStringFormats.TopLeft);

        ////SC
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(210, 392, page.Width, page.Height), XStringFormats.TopLeft);

        ////PA
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(218, 392, page.Width, page.Height), XStringFormats.TopLeft);

        ////CD
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(224, 392, page.Width, page.Height), XStringFormats.TopLeft);

        ////AS
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(232, 392, page.Width, page.Height), XStringFormats.TopLeft);

        ////PT
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(240, 392, page.Width, page.Height), XStringFormats.TopLeft);

        ////Numero identidad
        //gfx.DrawString("123456",
        //               fontX, XBrushes.Black, new XRect(265, 392, page.Width, page.Height), XStringFormats.TopLeft);

        ////Nacionalidad
        //gfx.DrawString("COLOMBIANA",
        //               fontX, XBrushes.Black, new XRect(332, 392, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Femenino
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(388, 392, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Masculino
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(400, 392, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Identificacion F
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(410, 392, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Identificacion M
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(418, 392, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Identificacion T
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(428, 392, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Identificacion NB
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(436, 392, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Identificacion Otro
        //gfx.DrawString("Otro",
        //               fontX, XBrushes.Black, new XRect(444, 392, page.Width, page.Height), XStringFormats.TopLeft);

        ////Pais
        //gfx.DrawString("COL",
        //               fontX, XBrushes.Black, new XRect(468, 392, page.Width, page.Height), XStringFormats.TopLeft);

        ////Departamento
        //gfx.DrawString("CUN",
        //               fontX, XBrushes.Black, new XRect(492, 392, page.Width, page.Height), XStringFormats.TopLeft);

        ////Municipio
        //gfx.DrawString("BOGT",
        //               fontX, XBrushes.Black, new XRect(514, 392, page.Width, page.Height), XStringFormats.TopLeft);

        ////Fecha nacimiento dia
        //gfx.DrawString("23",
        //               fontX, XBrushes.Black, new XRect(542, 392, page.Width, page.Height), XStringFormats.TopLeft);

        ////Fecha nacimiento mes
        //gfx.DrawString("04",
        //               fontX, XBrushes.Black, new XRect(558, 392, page.Width, page.Height), XStringFormats.TopLeft);

        ////Fecha nacimiento dia
        //gfx.DrawString("2011",
        //               fontX, XBrushes.Black, new XRect(570, 392, page.Width, page.Height), XStringFormats.TopLeft);

        //////Fin beneficiario 4
        //#endregion

        //#region Datos basicos Beneficiario5

        ///////APELLIDOS Y NOMBRE DEL BENEFICIARIO 5
        //gfx.DrawString("RESTREPO ZURITA DAVID",
        //                fontX, XBrushes.Black, new XRect(32, 402, page.Width, page.Height), XStringFormats.TopLeft);

        ///////TIPO DE DOCUMENTO CN
        //gfx.DrawString("X",
        //                fontX, XBrushes.Black, new XRect(164, 402, page.Width, page.Height), XStringFormats.TopLeft);

        ////MS
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(172, 402, page.Width, page.Height), XStringFormats.TopLeft);

        ////RC
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(180, 402, page.Width, page.Height), XStringFormats.TopLeft);

        ////TI
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(188, 402, page.Width, page.Height), XStringFormats.TopLeft);

        ////CC
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(194, 402, page.Width, page.Height), XStringFormats.TopLeft);

        ////CE
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(202, 402, page.Width, page.Height), XStringFormats.TopLeft);

        ////SC
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(210, 402, page.Width, page.Height), XStringFormats.TopLeft);

        ////PA
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(218, 402, page.Width, page.Height), XStringFormats.TopLeft);

        ////CD
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(224, 402, page.Width, page.Height), XStringFormats.TopLeft);

        ////AS
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(232, 402, page.Width, page.Height), XStringFormats.TopLeft);

        ////PT
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(240, 402, page.Width, page.Height), XStringFormats.TopLeft);

        ////Numero identidad
        //gfx.DrawString("123456",
        //               fontX, XBrushes.Black, new XRect(265, 402, page.Width, page.Height), XStringFormats.TopLeft);

        ////Nacionalidad
        //gfx.DrawString("COLOMBIANA",
        //               fontX, XBrushes.Black, new XRect(332, 402, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Femenino
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(388, 402, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Masculino
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(400, 402, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Identificacion F
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(410, 402, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Identificacion M
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(418, 402, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Identificacion T
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(428, 402, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Identificacion NB
        //gfx.DrawString("X",
        //               fontX, XBrushes.Black, new XRect(436, 402, page.Width, page.Height), XStringFormats.TopLeft);

        ////Sexo Identificacion Otro
        //gfx.DrawString("Otro",
        //               fontX, XBrushes.Black, new XRect(444, 402, page.Width, page.Height), XStringFormats.TopLeft);

        ////Pais
        //gfx.DrawString("COL",
        //               fontX, XBrushes.Black, new XRect(468, 402, page.Width, page.Height), XStringFormats.TopLeft);

        ////Departamento
        //gfx.DrawString("CUN",
        //               fontX, XBrushes.Black, new XRect(492, 402, page.Width, page.Height), XStringFormats.TopLeft);

        ////Municipio
        //gfx.DrawString("BOGT",
        //               fontX, XBrushes.Black, new XRect(514, 402, page.Width, page.Height), XStringFormats.TopLeft);

        ////Fecha nacimiento dia
        //gfx.DrawString("21",
        //               fontX, XBrushes.Black, new XRect(542, 402, page.Width, page.Height), XStringFormats.TopLeft);

        ////Fecha nacimiento mes
        //gfx.DrawString("06",
        //               fontX, XBrushes.Black, new XRect(558, 402, page.Width, page.Height), XStringFormats.TopLeft);

        ////Fecha nacimiento dia
        //gfx.DrawString("2000",
        //               fontX, XBrushes.Black, new XRect(570, 402, page.Width, page.Height), XStringFormats.TopLeft);

        //////Fin beneficiario 5
        //#endregion

        /////// Fin
        #endregion
        ///Datos complementarios del beneficiario

        #region Beneficiario 1
        //Parentesco
        gfx.DrawString("Hijo",
                        font, XBrushes.Black, new XRect(32, 430, page.Width, page.Height), XStringFormats.TopLeft);
       
        //Etnia
        gfx.DrawString("6",
                        font, XBrushes.Black, new XRect(95, 430, page.Width, page.Height), XStringFormats.TopLeft);
        //Comunidad
        gfx.DrawString("Comu",
                        font, XBrushes.Black, new XRect(114, 430, page.Width, page.Height), XStringFormats.TopLeft);

        //Grupo poblacional
        gfx.DrawString("XXX",
                        font, XBrushes.Black, new XRect(164, 430, page.Width, page.Height), XStringFormats.TopLeft);
        
        //Encuesta sisben SI
        gfx.DrawString("X",
                        font, XBrushes.Black, new XRect(210, 430, page.Width, page.Height), XStringFormats.TopLeft);
        //Encuesta sisben NO
        gfx.DrawString("X",
                        font, XBrushes.Black, new XRect(232, 430, page.Width, page.Height), XStringFormats.TopLeft);

        //Clasificacion sisten Nivel
        gfx.DrawString("C",
                        font, XBrushes.Black, new XRect(255, 430, page.Width, page.Height), XStringFormats.TopLeft);

        //Clasificacion sisten Grupo
        gfx.DrawString("16",
                        font, XBrushes.Black, new XRect(274, 430, page.Width, page.Height), XStringFormats.TopLeft);

        //Discapacidad Si
        gfx.DrawString("X",
                        font, XBrushes.Black, new XRect(292, 430, page.Width, page.Height), XStringFormats.TopLeft);

        //Discapacidad No
        gfx.DrawString("X",
                        font, XBrushes.Black, new XRect(304, 430, page.Width, page.Height), XStringFormats.TopLeft);

        //Incapacidad SI
        gfx.DrawString("X",
                        font, XBrushes.Black, new XRect(344, 430, page.Width, page.Height), XStringFormats.TopLeft);

        //Incapacidad NO
        gfx.DrawString("X",
                        font, XBrushes.Black, new XRect(364, 430, page.Width, page.Height), XStringFormats.TopLeft);

        //Departamento
        gfx.DrawString("CUN",
                        font, XBrushes.Black, new XRect(380, 430, page.Width, page.Height), XStringFormats.TopLeft);

        //MUNICIPIO
        gfx.DrawString("CART",
                        font, XBrushes.Black, new XRect(432, 430, page.Width, page.Height), XStringFormats.TopLeft);


        //ZONA 1
        gfx.DrawString("X",
                        font, XBrushes.Black, new XRect(482, 430, page.Width, page.Height), XStringFormats.TopLeft);

        //ZONA 2
        gfx.DrawString("Y",
                        font, XBrushes.Black, new XRect(510, 430, page.Width, page.Height), XStringFormats.TopLeft);

        //ZONA 3
        gfx.DrawString("Z",
                        font, XBrushes.Black, new XRect(542, 430, page.Width, page.Height), XStringFormats.TopLeft);

        //ZONA 4
        gfx.DrawString("M",
                        font, XBrushes.Black, new XRect(572, 430, page.Width, page.Height), XStringFormats.TopLeft);

        #endregion

        #region Beneficiario 2
        //Parentesco
        gfx.DrawString("Hijo2",
                        font, XBrushes.Black, new XRect(32, 440, page.Width, page.Height), XStringFormats.TopLeft);
        #endregion

        #region Beneficiario 3
        //Parentesco
        gfx.DrawString("Hijo3",
                        font, XBrushes.Black, new XRect(32, 452, page.Width, page.Height), XStringFormats.TopLeft);
        #endregion

        #region Beneficiario 4
        //Parentesco
        gfx.DrawString("Hijo4",
                        font, XBrushes.Black, new XRect(32, 464, page.Width, page.Height), XStringFormats.TopLeft);
        #endregion

        #region Beneficiario 5
        //Parentesco
        gfx.DrawString("Hijo5",
                        font, XBrushes.Black, new XRect(32, 474, page.Width, page.Height), XStringFormats.TopLeft);
        #endregion


        ///OTRO DATOS DEL BENEFICIARIO

        #region Beneficiario 1
        //telefono celular
        gfx.DrawString("6777037",
                        font, XBrushes.Black, new XRect(32, 495, page.Width, page.Height), XStringFormats.TopLeft);

        //Valor de la upc
        gfx.DrawString("200.000",
                        font, XBrushes.Black, new XRect(114, 495, page.Width, page.Height), XStringFormats.TopLeft);

        XFont fontXDir1;
        string Dir1 = "Carrera 70C No 1 86 Sur";
        fontXDir1 = CalcularFontText(100, Dir1, fontX, gfx);

        //Direccion
        gfx.DrawString(Dir1,
                        fontXDir1, XBrushes.Black, new XRect(171, 495, page.Width, page.Height), XStringFormats.TopLeft);

        //Localidad
        gfx.DrawString("Localidad",
                        font, XBrushes.Black, new XRect(274, 495, page.Width, page.Height), XStringFormats.TopLeft);

        //Correo
        gfx.DrawString("correo@hotmail.com",
                        font, XBrushes.Black, new XRect(316, 495, page.Width, page.Height), XStringFormats.TopLeft);

        //Ips
        gfx.DrawString("ips",
                        font, XBrushes.Black, new XRect(411, 495, page.Width, page.Height), XStringFormats.TopLeft);

        //Codigo de la ips
        gfx.DrawString("9999",
                        font, XBrushes.Black, new XRect(566, 495, page.Width, page.Height), XStringFormats.TopLeft);

        #endregion

        #region Beneficiario 2
        //telefono celular
        gfx.DrawString("6777038",
                        font, XBrushes.Black, new XRect(32, 506, page.Width, page.Height), XStringFormats.TopLeft);
        #endregion

        #region Beneficiario 3
        //telefono celular
        gfx.DrawString("6777039",
                        font, XBrushes.Black, new XRect(32, 517, page.Width, page.Height), XStringFormats.TopLeft);
        #endregion

        #region Beneficiario 4
        //telefono celular
        gfx.DrawString("6777031",
                        font, XBrushes.Black, new XRect(32, 527, page.Width, page.Height), XStringFormats.TopLeft);
        #endregion

        #region Beneficiario 5
        //telefono celular
        gfx.DrawString("6777032",
                        font, XBrushes.Black, new XRect(32, 538, page.Width, page.Height), XStringFormats.TopLeft);
        #endregion


        #region DAtos del empleador
        //Razon social
        gfx.DrawString("Salon comunal",
                        font, XBrushes.Black, new XRect(26, 563, page.Width, page.Height), XStringFormats.TopLeft);

        //Tipo Documento NI
        gfx.DrawString("X",
                        font, XBrushes.Black, new XRect(150, 563, page.Width, page.Height), XStringFormats.TopLeft);

        //Tipo Documento TI
        gfx.DrawString("Y",
                        font, XBrushes.Black, new XRect(164, 563, page.Width, page.Height), XStringFormats.TopLeft);

        //Tipo Documento CC
        gfx.DrawString("Z",
                        font, XBrushes.Black, new XRect(180, 563, page.Width, page.Height), XStringFormats.TopLeft);

        //Tipo Documento CE
        gfx.DrawString("X",
                        font, XBrushes.Black, new XRect(194, 563, page.Width, page.Height), XStringFormats.TopLeft);

        //Tipo Documento SC
        gfx.DrawString("Y",
                        font, XBrushes.Black, new XRect(210, 563, page.Width, page.Height), XStringFormats.TopLeft);

        //Tipo Documento PA
        gfx.DrawString("Z",
                        font, XBrushes.Black, new XRect(226, 563, page.Width, page.Height), XStringFormats.TopLeft);

        //Tipo Documento CD
        gfx.DrawString("X",
                        font, XBrushes.Black, new XRect(240, 563, page.Width, page.Height), XStringFormats.TopLeft);

        //Tipo Documento PT
        gfx.DrawString("Y",
                        font, XBrushes.Black, new XRect(256, 563, page.Width, page.Height), XStringFormats.TopLeft);

        //No.Documento
        gfx.DrawString("800130907",
                        font, XBrushes.Black, new XRect(272, 563, page.Width, page.Height), XStringFormats.TopLeft);

        //Tipo APortante
        gfx.DrawString("XXXYYY",
                        font, XBrushes.Black, new XRect(498, 563, page.Width, page.Height), XStringFormats.TopLeft);

        //Ubicacion empleador
        gfx.DrawString("Ubicacion",
                        font, XBrushes.Black, new XRect(26, 580, page.Width, page.Height), XStringFormats.TopLeft);

        //direccion empleador
        XFont fontXDirE;
        string DirE = "Carrera 70C No 1 86 Sur Plazuelas del";
        fontXDirE = CalcularFontText(100, DirE, fontX, gfx);
        gfx.DrawString(DirE,
                        fontXDirE, XBrushes.Black, new XRect(68, 580, page.Width, page.Height), XStringFormats.TopLeft);

        //Telefono empleador
        gfx.DrawString("4546565",
                        font, XBrushes.Black, new XRect(180, 580, page.Width, page.Height), XStringFormats.TopLeft);

        //Correo empleador
        gfx.DrawString("salon@hotmail.com",
                        font, XBrushes.Black, new XRect(272, 580, page.Width, page.Height), XStringFormats.TopLeft);

        //departamento empleador
        gfx.DrawString("CUNDINAMARCA",
                        font, XBrushes.Black, new XRect(402, 580, page.Width, page.Height), XStringFormats.TopLeft);

        //municipio empleador
        gfx.DrawString("FUNZA",
                        font, XBrushes.Black, new XRect(506, 580, page.Width, page.Height), XStringFormats.TopLeft);


        //NOVEDADES
        //Pregunta 7
        gfx.DrawString("X",
                        font, XBrushes.Black, new XRect(194, 642, page.Width, page.Height), XStringFormats.TopLeft);
        //Pregunta 9
        gfx.DrawString("X",
                        font, XBrushes.Black, new XRect(414, 595, page.Width, page.Height), XStringFormats.TopLeft);

        //Pregunta 15
        //Mismo regimen
        gfx.DrawString("X",
                        font, XBrushes.Black, new XRect(575, 600, page.Width, page.Height), XStringFormats.TopLeft);
        //Diferente regimen
        gfx.DrawString("X",
                        font, XBrushes.Black, new XRect(575, 605, page.Width, page.Height), XStringFormats.TopLeft);
        //Eps Anterior
        gfx.DrawString("EPS002",
                        font, XBrushes.Black, new XRect(180, 705, page.Width, page.Height), XStringFormats.TopLeft);

        //Fecha Novedad
        //Dia
        gfx.DrawString("22",
                        font, XBrushes.Black, new XRect(272, 705, page.Width, page.Height), XStringFormats.TopLeft);

        //Mes
        gfx.DrawString("10",
                        font, XBrushes.Black, new XRect(292, 705, page.Width, page.Height), XStringFormats.TopLeft);

        //Ano
        gfx.DrawString("2025",
                        font, XBrushes.Black, new XRect(310, 705, page.Width, page.Height), XStringFormats.TopLeft);

        //Motivo traslado
        gfx.DrawString("5",
                        font, XBrushes.Black, new XRect(410, 705, page.Width, page.Height), XStringFormats.TopLeft);

        //DECLARACIONES Y AUTORIZACIONES
        //69
        gfx.DrawString("X",
                        font, XBrushes.Black, new XRect(574, 727, page.Width, page.Height), XStringFormats.TopLeft);

        //70
        gfx.DrawString("X",
                        font, XBrushes.Black, new XRect(574, 733, page.Width, page.Height), XStringFormats.TopLeft);

        //71
        gfx.DrawString("X",
                        font, XBrushes.Black, new XRect(574, 747, page.Width, page.Height), XStringFormats.TopLeft);

        //72
        gfx.DrawString("X",
                        font, XBrushes.Black, new XRect(574, 754, page.Width, page.Height), XStringFormats.TopLeft);

        //73
        gfx.DrawString("X",
                        font, XBrushes.Black, new XRect(574, 761, page.Width, page.Height), XStringFormats.TopLeft);

        //74
        gfx.DrawString("X",
                        font, XBrushes.Black, new XRect(574, 768, page.Width, page.Height), XStringFormats.TopLeft);

        //75
        gfx.DrawString("X",
                        font, XBrushes.Black, new XRect(574, 775, page.Width, page.Height), XStringFormats.TopLeft);

        //76
        gfx.DrawString("X",
                        font, XBrushes.Black, new XRect(574, 782, page.Width, page.Height), XStringFormats.TopLeft);

        //77
        gfx.DrawString("X",
                        font, XBrushes.Black, new XRect(574, 789, page.Width, page.Height), XStringFormats.TopLeft);

        //78
        gfx.DrawString("X",
                        font, XBrushes.Black, new XRect(574, 796, page.Width, page.Height), XStringFormats.TopLeft);


        //Observaciones XII
        //78
        gfx.DrawString("73 - INDEPENDIENTE - INTERNO DE MEDICINA",
                        font, XBrushes.Black, new XRect(80, 1040, page.Width, page.Height), XStringFormats.TopLeft);

        #endregion

        #region Hoja 2 Carta derechos y deberes
        if (document.PageCount > 1)
        {
            PdfPage page2 = document.Pages[1]; // segunda página

            // 2. Obtener el XGraphics para dibujar
            XGraphics gfx2 = XGraphics.FromPdfPage(page2, XGraphicsPdfPageOptions.Append);

            //Hoja 2
            gfx2.DrawString("Luis fernando",
                fontX, XBrushes.Black, new XRect(52, 167, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Identificacion RC
            gfx2.DrawString("X",
                fontX, XBrushes.Black, new XRect(396, 166, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Identificacion TI
            gfx2.DrawString("Y",
                fontX, XBrushes.Black, new XRect(416, 166, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Identificacion CC
            gfx2.DrawString("M",
                fontX, XBrushes.Black, new XRect(436, 166, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Identificacion CE
            //gfx2.DrawString("H",
            //    fontX, XBrushes.Black, new XRect(458, 166, page2.Width, page2.Height), XStringFormats.TopLeft);

            //POSICION TIPO DE DOCUMENTO COMODIN
            gfx2.DrawString("TT",
                fontX, XBrushes.Black, new XRect(465, 166, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Identificacion SC
            gfx2.DrawString("T",
                fontX, XBrushes.Black, new XRect(479, 166, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Identificacion CD
            gfx2.DrawString("D",
                fontX, XBrushes.Black, new XRect(499, 166, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Identificacion PE
            gfx2.DrawString("P",
                fontX, XBrushes.Black, new XRect(520, 166, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Identificacion PT
            gfx2.DrawString("J",
                fontX, XBrushes.Black, new XRect(540, 166, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Número
            gfx2.DrawString("8852278",
                fontX, XBrushes.Black, new XRect(70, 182, page2.Width, page2.Height), XStringFormats.TopLeft);

            //de
            gfx2.DrawString("Cartagena",
                fontX, XBrushes.Black, new XRect(180, 182, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Carta de derechos Pregunta 1 SI
            gfx2.DrawString("X",
                fontX, XBrushes.Black, new XRect(298, 211, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Carta de derechos Pregunta 1 NO
            gfx2.DrawString("Y",
                fontX, XBrushes.Black, new XRect(320, 211, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Carta de derechos Pregunta 2 SI
            gfx2.DrawString("X",
                fontX, XBrushes.Black, new XRect(298, 249, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Carta de derechos Pregunta 2 NO
            gfx2.DrawString("Y",
                fontX, XBrushes.Black, new XRect(320, 249, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Carta de derechos Pregunta 3 SI
            gfx2.DrawString("X",
                fontX, XBrushes.Black, new XRect(298, 282, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Carta de derechos Pregunta 3 NO
            gfx2.DrawString("Y",
                fontX, XBrushes.Black, new XRect(320, 282, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Carta de derechos Pregunta 4 SI
            gfx2.DrawString("X",
                fontX, XBrushes.Black, new XRect(298, 311, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Carta de derechos Pregunta 4 NO
            gfx2.DrawString("Y",
                fontX, XBrushes.Black, new XRect(320, 311, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Carta de derechos Pregunta 5 SI
            gfx2.DrawString("X",
                fontX, XBrushes.Black, new XRect(298, 333, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Carta de derechos Pregunta 5 NO
            gfx2.DrawString("Y",
                fontX, XBrushes.Black, new XRect(320, 333, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Celular
            gfx2.DrawString("3005072510",
                fontX, XBrushes.Black, new XRect(416, 249, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Celular
            gfx2.DrawString("pruebas@gmail.com",
                fontX, XBrushes.Black, new XRect(428, 262, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Envio informacion SI
            gfx2.DrawString("X",
                fontX, XBrushes.Black, new XRect(354, 279, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Envio informacion NO
            gfx2.DrawString("Y",
                fontX, XBrushes.Black, new XRect(375, 279, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Autorizo entrega carta en formato electronico SI
            gfx2.DrawString("M",
                fontX, XBrushes.Black, new XRect(511, 303, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Autorizo entrega carta en formato electronico NO
            gfx2.DrawString("K",
                fontX, XBrushes.Black, new XRect(533, 303, page2.Width, page2.Height), XStringFormats.TopLeft);

            //EVITANDO IMPRESIONES SI
            gfx2.DrawString("X",
                fontX, XBrushes.Black, new XRect(541, 341, page2.Width, page2.Height), XStringFormats.TopLeft);

            //EVITANDO IMPRESIONES NO
            gfx2.DrawString("Y",
                fontX, XBrushes.Black, new XRect(566, 341, page2.Width, page2.Height), XStringFormats.TopLeft);

            //FIN PREGUNTAS CARTA DD


            //DECLARACION JURAMENTADA
            //Nombre señor o señora
            gfx2.DrawString("Caterine Franco",
                fontX, XBrushes.Black, new XRect(332, 359, page2.Width, page2.Height), XStringFormats.TopLeft);
            
            //Tipo documeno
            gfx2.DrawString("CC",
                fontX, XBrushes.Black, new XRect(512, 359, page2.Width, page2.Height), XStringFormats.TopLeft);

            //No documento
            gfx2.DrawString("1026263966",
                fontX, XBrushes.Black, new XRect(40, 378, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Desde el dia
            gfx2.DrawString("02 de Enero",
                fontX, XBrushes.Black, new XRect(190, 378, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Año
            gfx2.DrawString("2025",
                fontX, XBrushes.Black, new XRect(320, 378, page2.Width, page2.Height), XStringFormats.TopLeft);

            //fin
            //DATOS FIRMA AFILIADO Tipo ID
            gfx2.DrawString("CC",
                fontX, XBrushes.Black, new XRect(70, 428, page2.Width, page2.Height), XStringFormats.TopLeft);
            
            //Documento
            gfx2.DrawString("8852278",
                fontX, XBrushes.Black, new XRect(136, 428, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Fecha solicitud
            gfx2.DrawString("02/08/2025",
                fontX, XBrushes.Black, new XRect(110, 440, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Direccion
            gfx2.DrawString("Cra 70 C",
                fontX, XBrushes.Black, new XRect(76, 454, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Teléfono
            gfx2.DrawString("6777037",
                fontX, XBrushes.Black, new XRect(56, 468, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Municipio
            gfx2.DrawString("FUNZA",
                fontX, XBrushes.Black, new XRect(178, 468, page2.Width, page2.Height), XStringFormats.TopLeft);

            //dPTO
            gfx2.DrawString("CUNDINAMARCA",
                fontX, XBrushes.Black, new XRect(94, 480, page2.Width, page2.Height), XStringFormats.TopLeft);

            //FIN DATOS FIRMA AFILIADO

            //DATOS DEL INDEPENDIENTE
            //Actividad económica
            gfx2.DrawString("INDEPENDIENTE",
                fontX, XBrushes.Black, new XRect(32, 870, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Riesgos
            gfx2.DrawString("Riesgos",
                fontX, XBrushes.Black, new XRect(117, 870, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Pension
            gfx2.DrawString("Pension",
                fontX, XBrushes.Black, new XRect(237, 870, page2.Width, page2.Height), XStringFormats.TopLeft);

            //IBC
            gfx2.DrawString("2.000.000",
                fontX, XBrushes.Black, new XRect(364, 870, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Vivienda propia SI
            gfx2.DrawString("X",
                fontX, XBrushes.Black, new XRect(513, 857, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Vivienda propia NO
            gfx2.DrawString("Y",
                fontX, XBrushes.Black, new XRect(513, 870, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Productor agropecuario SI
            gfx2.DrawString("M",
                fontX, XBrushes.Black, new XRect(580, 857, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Productor agropecuario NO
            gfx2.DrawString("T",
                fontX, XBrushes.Black, new XRect(580, 870, page2.Width, page2.Height), XStringFormats.TopLeft);

            //////////////////Nivel escolaridad
            //Ninguno
            gfx2.DrawString("X",
                fontX, XBrushes.Black, new XRect(96, 886, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Preescolar
            gfx2.DrawString("Y",
                fontX, XBrushes.Black, new XRect(96, 902, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Basico primaria
            gfx2.DrawString("Z",
                fontX, XBrushes.Black, new XRect(96, 918, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Secundaria
            gfx2.DrawString("X",
                fontX, XBrushes.Black, new XRect(169, 886, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Media academica
            gfx2.DrawString("Y",
                fontX, XBrushes.Black, new XRect(169, 902, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Media tecnica
            gfx2.DrawString("Z",
                fontX, XBrushes.Black, new XRect(169, 918, page2.Width, page2.Height), XStringFormats.TopLeft);


            //Normalista
            gfx2.DrawString("X",
                fontX, XBrushes.Black, new XRect(225, 886, page2.Width, page2.Height), XStringFormats.TopLeft);

            //tecnica profesional
            gfx2.DrawString("Y",
                fontX, XBrushes.Black, new XRect(225, 902, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Tecnologica
            gfx2.DrawString("Z",
                fontX, XBrushes.Black, new XRect(225, 918, page2.Width, page2.Height), XStringFormats.TopLeft);


            //Profesional
            gfx2.DrawString("X",
                fontX, XBrushes.Black, new XRect(278, 886, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Especializacion
            gfx2.DrawString("Y",
                fontX, XBrushes.Black, new XRect(278, 902, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Maestria
            gfx2.DrawString("Z",
                fontX, XBrushes.Black, new XRect(278, 918, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Doctorado
            gfx2.DrawString("Z",
                fontX, XBrushes.Black, new XRect(321, 886, page2.Width, page2.Height), XStringFormats.TopLeft);

            ////

            //////////////////Posicion ocupacional
            //Patron/empleador
            gfx2.DrawString("X",
                fontX, XBrushes.Black, new XRect(453, 886, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Contratista
            gfx2.DrawString("Y",
                fontX, XBrushes.Black, new XRect(501, 886, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Trabaja por su cuenta
            gfx2.DrawString("Z",
                fontX, XBrushes.Black, new XRect(578, 886, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Inico contrato
            gfx2.DrawString("01/02/2005",
                fontX, XBrushes.Black, new XRect(392, 914, page2.Width, page2.Height), XStringFormats.TopLeft);


            //NOMBRE Y CODIGO DEL ASESOR
            gfx2.DrawString("MARIA SOCORRO",
                fontX, XBrushes.Black, new XRect(32, 1002, page2.Width, page2.Height), XStringFormats.TopLeft);

            //NOMBRE Y CODIGO DEL ASESOR
            gfx2.DrawString("Z001",
                fontX, XBrushes.Black, new XRect(182, 1002, page2.Width, page2.Height), XStringFormats.TopLeft);
        }

        #endregion

        //document.Save(stream, false);

        // Prepend dibuja DETRÁS del contenido; usa Append si quieres que quede SOBRE él
        //XGraphics gfxmarca = XGraphics.FromPdfPage(page, XGraphicsPdfPageOptions.Prepend);
        // Guardar el estado gráfico para luego restaurarlo
        XGraphicsState state = gfx.Save();

        // Calcular punto central de la página
        var center = new XPoint(page.Width.Point / 2, page.Height.Point / 2);

        // Rotar en torno al centro
        gfx.RotateAtTransform(-45, center);

        // Dibujar "BORRADOR" centrado ocupando todo el rectángulo de la página
        var layout = new XRect(0, 0, page.Width.Point, page.Height.Point);
        gfx.DrawString("BORRADOR", fontMarca, brush, layout, XStringFormats.Center);

        // Restaurar estado gráfico
        gfx.Restore(state);

        // 6. Guardar cambios en un MemoryStream y devolver bytes
        using (MemoryStream stream = new MemoryStream())
        {
            document.Save(stream, false);
            return stream.ToArray();
        }
    }

    /// <summary>
    /// Manejador de evento de clic de un control de la interfaz.
    /// </summary>
    /// <param name="sender">Parámetro del método.</param>
    /// <param name="e">Parámetro del método.</param>
    protected void Button1_Click(object sender, EventArgs e)
    {
        byte[] pdfBytes = Prueba();

        Response.Clear();
        Response.ContentType = "application/pdf";
        Response.AddHeader("Content-Disposition", "attachment; filename=miDocumento.pdf");
        Response.OutputStream.Write(pdfBytes, 0, pdfBytes.Length);
        Response.End();
    }

    /// <summary>
    /// Manejador de evento de clic de un control de la interfaz.
    /// </summary>
    /// <param name="sender">Parámetro del método.</param>
    /// <param name="e">Parámetro del método.</param>
    protected void btnPAC_Click(object sender, EventArgs e)
    {
        byte[] pdfBytes = DatosPDF(); ;

        Response.Clear();
        Response.ContentType = "application/pdf";
        Response.AddHeader("Content-Disposition", "attachment; filename=miDocumento.pdf");
        Response.OutputStream.Write(pdfBytes, 0, pdfBytes.Length);
        Response.End();
    }
    /// <summary>
    /// Genera o escribe información en un documento PDF.
    /// </summary>
    /// <returns>Resultado de la operación.</returns>
    private byte[] DatosPDF()
    {
        // 1. Abrir el PDF existente
        PdfDocument document = PdfReader.Open(
            Server.MapPath("~/PAC_Sanita.pdf"),
            PdfDocumentOpenMode.Modify);

        // Solo trabajamos con la primera página (índice 0)
        PdfPage page = document.Pages[0];

        // 2. Obtener el XGraphics para dibujar
        XGraphics gfx = XGraphics.FromPdfPage(page, XGraphicsPdfPageOptions.Append);

        // 3. Elegir la fuente y tamaño adecuado (por ejemplo, Verdana 10 pt)
        XFont font = new XFont("Tahoma", 10, XFontStyle.Regular);
        XFont fontX = new XFont("Tahoma", 6, XFontStyle.Regular);
        // 2) Definir fuente y pincel con transparencia (0 = invisible, 255 = opaco)
        var fontMarca = new XFont("Arial", 60, XFontStyle.Bold);

        // Alpha = 80/255 → muy tenue; RGB = (150,150,150) para gris claro
        var brush = new XSolidBrush(XColor.FromArgb(80, 150, 150, 150));

        //Declaro
        gfx.DrawString("Juan Perez Martinez",
            font, XBrushes.Black, new XRect(54, 125, page.Width, page.Height), XStringFormats.TopLeft);

        //Firma hoja 1
        gfx.DrawString("firma 1",
            font, XBrushes.Black, new XRect(76, 448, page.Width, page.Height), XStringFormats.TopLeft);

        //Nombre hoja 1
        gfx.DrawString("Luis Fernando Restrepo",
            font, XBrushes.Black, new XRect(84, 474, page.Width, page.Height), XStringFormats.TopLeft);

        //Identificacion hoja 1
        gfx.DrawString("8852278",
            font, XBrushes.Black, new XRect(102, 498, page.Width, page.Height), XStringFormats.TopLeft);

        //Fecha hoja 1
        gfx.DrawString("14/11/2025",
            font, XBrushes.Black, new XRect(76, 520, page.Width, page.Height), XStringFormats.TopLeft);

        if (document.PageCount > 1)
        {
            //Hoja 2
            PdfPage page2 = document.Pages[1]; // segunda página

            // 2. Obtener el XGraphics para dibujar
            XGraphics gfx2 = XGraphics.FromPdfPage(page2, XGraphicsPdfPageOptions.Append);

            //Fecha Diligenciamiento
            //Dia
            gfx2.DrawString("14",
                font, XBrushes.Black, new XRect(42, 80, page2.Width, page2.Height), XStringFormats.TopLeft);
            //Mes
            gfx2.DrawString("11",
                font, XBrushes.Black, new XRect(82, 80, page2.Width, page2.Height), XStringFormats.TopLeft);

            //ano
            gfx2.DrawString("2025",
                font, XBrushes.Black, new XRect(124, 80, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Tipo Vinculacion
            gfx2.DrawString("X",
                font, XBrushes.Black, new XRect(96, 109, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Actualizacion de datos
            gfx2.DrawString("X",
                font, XBrushes.Black, new XRect(225, 109, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Otro
            gfx2.DrawString("X",
                font, XBrushes.Black, new XRect(267, 109, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Cual
            gfx2.DrawString("Cual",
                font, XBrushes.Black, new XRect(330, 110, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Primer Apellido
            gfx2.DrawString("Perez",
                font, XBrushes.Black, new XRect(40, 146, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Segundo Apellido
            gfx2.DrawString("Martinez",
                font, XBrushes.Black, new XRect(222, 146, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Nombres
            gfx2.DrawString("Juan",
                font, XBrushes.Black, new XRect(380, 146, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Lugar de nacimiento
            gfx2.DrawString("Bogotá",
                font, XBrushes.Black, new XRect(40, 164, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Fecha de nacimiento
            gfx2.DrawString("19/06/1980",
                font, XBrushes.Black, new XRect(222, 164, page2.Width, page2.Height), XStringFormats.TopLeft);

            //No.documento
            gfx2.DrawString("8852278",
                font, XBrushes.Black, new XRect(394, 165, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Tipo documento
            //T.I
            gfx2.DrawString("X",
                font, XBrushes.Black, new XRect(485, 157, page2.Width, page2.Height), XStringFormats.TopLeft);

            //P.P
            gfx2.DrawString("X",
                font, XBrushes.Black, new XRect(509, 157, page2.Width, page2.Height), XStringFormats.TopLeft);

            //C.C
            gfx2.DrawString("X",
                font, XBrushes.Black, new XRect(534, 157, page2.Width, page2.Height), XStringFormats.TopLeft);

            //C.E
            gfx2.DrawString("X",
                font, XBrushes.Black, new XRect(561, 157, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Ocupacion
            gfx2.DrawString("Auditor de Sistemas",
                font, XBrushes.Black, new XRect(40, 187, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Nacionalidad
            gfx2.DrawString("Colombiano",
                font, XBrushes.Black, new XRect(222, 187, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Ciudad
            gfx2.DrawString("Bogotá",
                font, XBrushes.Black, new XRect(386, 187, page2.Width, page2.Height), XStringFormats.TopLeft);


            //Direccion
            gfx2.DrawString("Carrera 1 Calle 2",
                font, XBrushes.Black, new XRect(40, 210, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Teléfono
            gfx2.DrawString("6016777037",
                font, XBrushes.Black, new XRect(40, 230, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Teléfono movil
            gfx2.DrawString("3005072510",
                font, XBrushes.Black, new XRect(222, 230, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Email
            gfx2.DrawString("juanperez@hotmail.com",
                font, XBrushes.Black, new XRect(386, 230, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Recursos Publicos
            //Si
            gfx2.DrawString("X",
                font, XBrushes.Black, new XRect(234, 251, page2.Width, page2.Height), XStringFormats.TopLeft);
            //No
            gfx2.DrawString("Y",
                font, XBrushes.Black, new XRect(256, 251, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Poder publico
            //Si
            gfx2.DrawString("X",
                font, XBrushes.Black, new XRect(534, 251, page2.Width, page2.Height), XStringFormats.TopLeft);
            //No
            gfx2.DrawString("Y",
                font, XBrushes.Black, new XRect(556, 251, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Reconocimiento publico
            //Si
            gfx2.DrawString("X",
                font, XBrushes.Black, new XRect(256, 271, page2.Width, page2.Height), XStringFormats.TopLeft);
            //No
            gfx2.DrawString("Y",
                font, XBrushes.Black, new XRect(278, 271, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Cual Reconocimiento publico
            gfx2.DrawString("Cual reconocimiento publico",
                font, XBrushes.Black, new XRect(294, 277, page2.Width, page2.Height), XStringFormats.TopLeft);


            //Operaciones internacionales
            //Si
            gfx2.DrawString("X",
                font, XBrushes.Black, new XRect(182, 299, page2.Width, page2.Height), XStringFormats.TopLeft);
            //No
            gfx2.DrawString("X",
                font, XBrushes.Black, new XRect(203, 299, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Cual Operaciones internaciones
            gfx2.DrawString("Cual operaciones internacionales",
                font, XBrushes.Black, new XRect(58, 316, page2.Width, page2.Height), XStringFormats.TopLeft);

            //VERIFICACION
            //Hora
            gfx2.DrawString(DateTime.Now.Hour.ToString() + ":" + DateTime.Now.Minute.ToString(),
               font, XBrushes.Black, new XRect(308, 448, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Fecha
            gfx2.DrawString(FechaHoy(),
               font, XBrushes.Black, new XRect(392, 448, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Ciudad
            gfx2.DrawString("Bogotá",
               font, XBrushes.Black, new XRect(478, 448, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Nombre funcionario responsable
            gfx2.DrawString("Juan Perez Martinez",
               font, XBrushes.Black, new XRect(308, 480, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Tipos de documento
            //P.P
            gfx2.DrawString("X",
               font, XBrushes.Black, new XRect(325, 496, page2.Width, page2.Height), XStringFormats.TopLeft);

            //C.C
            gfx2.DrawString("X",
               font, XBrushes.Black, new XRect(353, 496, page2.Width, page2.Height), XStringFormats.TopLeft);

            //C.E
            gfx2.DrawString("X",
               font, XBrushes.Black, new XRect(383, 496, page2.Width, page2.Height), XStringFormats.TopLeft);

            //T.I
            gfx2.DrawString("X",
               font, XBrushes.Black, new XRect(409, 496, page2.Width, page2.Height), XStringFormats.TopLeft);

            //No.Documento
            gfx2.DrawString("8852278",
               font, XBrushes.Black, new XRect(438, 496, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Firma 2
            gfx2.DrawString("Firma2",
               font, XBrushes.Black, new XRect(342, 552, page2.Width, page2.Height), XStringFormats.TopLeft);

            //Cargo
            gfx2.DrawString("Auditor de Sistemas",
               font, XBrushes.Black, new XRect(342, 582, page2.Width, page2.Height), XStringFormats.TopLeft);

            //HOJA 3 ****************************
            
            //Hoja 3
            PdfPage page3 = document.Pages[2]; // segunda página

            // 2. Obtener el XGraphics para dibujar
            XGraphics gfx3 = XGraphics.FromPdfPage(page3, XGraphicsPdfPageOptions.Append);

            //Contratante
            gfx3.DrawString("Juan Perez Martinez",
               font, XBrushes.Black, new XRect(40, 140, page3.Width, page3.Height), XStringFormats.TopLeft);

            //Identificacion
            gfx3.DrawString("8852278",
               font, XBrushes.Black, new XRect(340, 140, page3.Width, page3.Height), XStringFormats.TopLeft);

            XFont fontXDir;
            string Dir = "Carrera 70C No 1 86 Sur Plazuelas del hipodromo 1, Torre 7 Apto 225";
            fontXDir = CalcularFontText(180, Dir, font, gfx3);

            //Direccion
            gfx3.DrawString(Dir,
               fontXDir, XBrushes.Black, new XRect(34, 194, page3.Width, page3.Height), XStringFormats.TopLeft);

            //Telefono
            gfx3.DrawString("0616777037",
               font, XBrushes.Black, new XRect(240, 194, page3.Width, page3.Height), XStringFormats.TopLeft);

            //Ciudad
            gfx3.DrawString("Bogotá",
               font, XBrushes.Black, new XRect(440, 194, page3.Width, page3.Height), XStringFormats.TopLeft);

            //Valor inicial del contrato
            gfx3.DrawString("$2.000.000",
               font, XBrushes.Black, new XRect(40, 246, page3.Width, page3.Height), XStringFormats.TopLeft);

            //Periocidad
            gfx3.DrawString("Mensual",
               font, XBrushes.Black, new XRect(240, 246, page3.Width, page3.Height), XStringFormats.TopLeft);

            //Valor cuota
            gfx3.DrawString("500.000",
               font, XBrushes.Black, new XRect(440, 246, page3.Width, page3.Height), XStringFormats.TopLeft);

            //Fecha solicitud
            //Dia
            gfx3.DrawString("14",
               font, XBrushes.Black, new XRect(42, 292, page3.Width, page3.Height), XStringFormats.TopLeft);

            //Mes
            gfx3.DrawString("05",
               font, XBrushes.Black, new XRect(90, 292, page3.Width, page3.Height), XStringFormats.TopLeft);

            //Año
            gfx3.DrawString("2000",
               font, XBrushes.Black, new XRect(132, 292, page3.Width, page3.Height), XStringFormats.TopLeft);

            //Fecha Aceptación
            //Dia
            gfx3.DrawString("14",
               font, XBrushes.Black, new XRect(182, 292, page3.Width, page3.Height), XStringFormats.TopLeft);

            //Mes
            gfx3.DrawString("03",
               font, XBrushes.Black, new XRect(230, 292, page3.Width, page3.Height), XStringFormats.TopLeft);

            //Año
            gfx3.DrawString("2001",
               font, XBrushes.Black, new XRect(272, 292, page3.Width, page3.Height), XStringFormats.TopLeft);

            //Fecha Contratación
            //Dia
            gfx3.DrawString("15",
               font, XBrushes.Black, new XRect(320, 292, page3.Width, page3.Height), XStringFormats.TopLeft);

            //Mes
            gfx3.DrawString("06",
               font, XBrushes.Black, new XRect(368, 292, page3.Width, page3.Height), XStringFormats.TopLeft);

            //Año
            gfx3.DrawString("2023",
               font, XBrushes.Black, new XRect(410, 292, page3.Width, page3.Height), XStringFormats.TopLeft);

            //Vigencia hasta
            //Dia
            gfx3.DrawString("15",
               font, XBrushes.Black, new XRect(460, 292, page3.Width, page3.Height), XStringFormats.TopLeft);

            //Mes
            gfx3.DrawString("06",
               font, XBrushes.Black, new XRect(506, 292, page3.Width, page3.Height), XStringFormats.TopLeft);

            //Año
            gfx3.DrawString("2023",
               font, XBrushes.Black, new XRect(548, 292, page3.Width, page3.Height), XStringFormats.TopLeft);

            //Beneficiario 1 (Incremento de 14 hacia abajo)
            //Nombre
            gfx3.DrawString("Felipe Perez",
               font, XBrushes.Black, new XRect(32, 342, page3.Width, page3.Height), XStringFormats.TopLeft);

            //No.documento
            gfx3.DrawString("545451215",
               font, XBrushes.Black, new XRect(308, 342, page3.Width, page3.Height), XStringFormats.TopLeft);

            //Beneficiario 2
            //Nombre
            gfx3.DrawString("Sara Perez",
               font, XBrushes.Black, new XRect(32, 356, page3.Width, page3.Height), XStringFormats.TopLeft);

            //No.documento
            gfx3.DrawString("24889545",
               font, XBrushes.Black, new XRect(308, 356, page3.Width, page3.Height), XStringFormats.TopLeft);

            //Beneficiario 3
            //Nombre
            gfx3.DrawString("Milo Jose",
               font, XBrushes.Black, new XRect(32, 370, page3.Width, page3.Height), XStringFormats.TopLeft);

            //No.documento
            gfx3.DrawString("12434343",
               font, XBrushes.Black, new XRect(308, 370, page3.Width, page3.Height), XStringFormats.TopLeft);

            //HOJA 8 ****************************

            //Hoja 8
            PdfPage page8 = document.Pages[7]; // segunda página

            // 2. Obtener el XGraphics para dibujar
            XGraphics gfx8 = XGraphics.FromPdfPage(page8, XGraphicsPdfPageOptions.Append);

            //Firma contratante
            gfx8.DrawString("Firma 3",
               font, XBrushes.Black, new XRect(324, 650, page8.Width, page8.Height), XStringFormats.TopLeft);

        }
        // 6. Guardar cambios en un MemoryStream y devolver bytes
        using (MemoryStream stream = new MemoryStream())
        {
            document.Save(stream, false);
            return stream.ToArray();
        }
    }
}