using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System.IO;
using System.Globalization;
using System.Configuration;

public partial class controls_AFE_ctrTramite : System.Web.UI.UserControl
{
    //csUsuario cUsuario = new csUsuario();

    public string TipoTramite
    {
        get { return drpTipoTramite.SelectedValue; }
        set
        {
            drpTipoTramite.SelectedIndex = drpTipoTramite.Items.IndexOf(drpTipoTramite.Items.FindByValue(Convert.ToString(value)));
        }
    }

    public string IdRegimen
    {
        get { return drpRegimen.SelectedValue; }
        set
        {
            drpRegimen.SelectedIndex = drpRegimen.Items.IndexOf(drpRegimen.Items.FindByValue(Convert.ToString(value)));
        }
    }

    public string TipoAfiliacion
    {
        get { return drpTipoAfiliacion.SelectedValue; }
        set
        {
            drpTipoAfiliacion.SelectedIndex = drpTipoAfiliacion.Items.IndexOf(drpTipoAfiliacion.Items.FindByValue(Convert.ToString(value)));
        }
    }

    public string ContribucionSolidaria
    {
        get { return drpContribucion.SelectedValue; }
        set
        {
            drpContribucion.SelectedIndex = drpContribucion.Items.IndexOf(drpContribucion.Items.FindByValue(Convert.ToString(value)));
        }
    }

    public string TipoAfiliado
    {
        get { return drpTipoAfiliado.SelectedValue; }
        set
        {
            drpTipoAfiliado.SelectedIndex = drpTipoAfiliado.Items.IndexOf(drpTipoAfiliado.Items.FindByValue(Convert.ToString(value)));
        }
    }

    public string TipoCotizante
    {
        get { return drpTipoCotizante.SelectedValue; }
        set
        {
            drpTipoCotizante.SelectedIndex = drpTipoCotizante.Items.IndexOf(drpTipoCotizante.Items.FindByValue(Convert.ToString(value)));
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        //cUsuario = (csUsuario)Session["Usuario"];
        if (!IsPostBack)
        {
            //if (Session["DatosCapturaAE"] != null)
            //{
            //    DataRow[] rDatosCot;
            //    //Buscar al cotizante
            //    rDatosCot = ((DataTable)(Session["DatosCapturaAE"])).Select("TipoBeneficiario = '0'");

            //    if (rDatosCot.Length > 0)
            //    {
                    
            //        drpContribucion.SelectedIndex = drpContribucion.Items.IndexOf(drpContribucion.Items.FindByValue("2"));
            //    }
            //}
            //    drpTipoTramite.SelectedIndex = drpTipoTramite.Items.IndexOf(drpTipoTramite.Items.FindByValue("1"));
            //drpTipoAfiliacion.SelectedIndex = drpTipoAfiliacion.Items.IndexOf(drpTipoAfiliacion.Items.FindByValue("1"));
            //drpTipoCotizante.SelectedIndex = drpTipoCotizante.Items.IndexOf(drpTipoCotizante.Items.FindByValue("3"));
           
            //drpRegimen.SelectedIndex = drpRegimen.Items.IndexOf(drpRegimen.Items.FindByValue(cUsuario.Regimen));
        }
    }

    public string GuardarTramite(DataTable dtCotizante)
    {
        string sMsj = string.Empty;
        try
        {
            DataRow[] rDatos = dtCotizante.Select("TipoBeneficiario = 0");
            if (rDatos.Length > 0)
            {
                foreach (DataRow row in rDatos)
                {
                    row["TipoTramite"] = drpTipoTramite.SelectedValue; //1=Afiliacion 2=ReporteNovedades
                    row["TipoAfiliacion"] = drpTipoAfiliacion.SelectedValue; //1=Cotizante 2=Beneficiario 3=Colectiva 4=Institucional 5=De oficio
                    row["TipoRegimen"] = drpRegimen.SelectedValue; //1=Contributivo 2=Subsidiado
                    row["ContribucionSoli"] = drpContribucion.SelectedValue; //1=Si 2=No
                    row["TipoAfiliado"] = drpTipoAfiliado.SelectedValue; //1=Cotizante 2=Cabeza Familia 3=Beneficiario 4=Afiliado adicional
                    row["TipoCotizante"] = drpTipoCotizante.SelectedValue;

                }
                Session["DatosCapturaAE"] = dtCotizante;
            }
            else
            {
                sMsj = "No existe Cotizante en el Grupo familiar, por favor verifique.";
            }    
        }
        catch (Exception ex)
        {
           sMsj = ex.Message;

        }

        return sMsj;
    }

    public int CalcularPorcentaje(int paso, int totalCampos)
    {
        int llenos = 0;
       
        if (!(drpTipoTramite.SelectedValue=="-1")) llenos++;
        if (!(drpTipoAfiliacion.SelectedValue == "-1")) llenos++;
        if (!(drpRegimen.SelectedValue == "-1")) llenos++;
        if (!(drpContribucion.SelectedValue == "-1")) llenos++;
        if (!(drpTipoAfiliado.SelectedValue == "-1")) llenos++;
        if (!(drpTipoCotizante.SelectedValue == "-1")) llenos++;

        int porcentaje = (int)(((double)llenos / totalCampos) * 100);
        Session["PorTramite"] = porcentaje;
        return porcentaje;
    }

    protected void btnGenerarAE_Click(object sender, EventArgs e)
    {
        byte[] pdfBytes = Prueba((DataTable)Session["DatosCapturaAE"]);

        Response.Clear();
        Response.ContentType = "application/pdf";
        Response.AddHeader("Content-Disposition", "attachment; filename=miDocumento.pdf");
        Response.OutputStream.Write(pdfBytes, 0, pdfBytes.Length);
        Response.End();
    }

    private byte[] Prueba(DataTable dtDatos)
    {
        //string[] partes;

        string rutaJson = Server.MapPath("~/Pages/AFE/campos_FAE.json");
        string json = System.IO.File.ReadAllText(rutaJson);
        var camposPorSeccion = JsonConvert.DeserializeObject<csAFE.PdfCamposPorSeccion>(json);

        // Filtra los registros
        DataRow cotizante = dtDatos.AsEnumerable().FirstOrDefault(r => r["TipoBeneficiario"].ToString() == "0");
        DataRow conyuge = dtDatos.AsEnumerable().FirstOrDefault(r => r["TipoBeneficiario"].ToString() == "1");
        var beneficiarios = dtDatos.AsEnumerable().Where(r => r["TipoBeneficiario"].ToString() == "2").ToList();

        string[] seccionesBeneficiario = {
                "Beneficiario_DatosBasicos",
                "Beneficiario_DatosComplementarios",
                "Beneficiario_DatosFinales"
            };

        // 1. Abrir el PDF existente
        PdfDocument document = PdfReader.Open(
            Server.MapPath("~/Firmas/FormularioUnico_NuevaEPS.pdf"),
            PdfDocumentOpenMode.Modify);

        // Solo trabajamos con la primera página (índice 0)
        PdfPage page = document.Pages[0];

        // 2. Obtener el XGraphics para dibujar
        XGraphics gfx = XGraphics.FromPdfPage(page, XGraphicsPdfPageOptions.Append);

        // 3. Elegir la fuente y tamaño adecuado (por ejemplo, Verdana 10 pt)
        XFont font = new XFont("Tahoma", 8, XFontStyle.Bold);
        XFont fontX = new XFont("Tahoma", 8, XFontStyle.Regular);

        #region Cotizante y Conyugue
        if (camposPorSeccion.Cotizante != null)
            PintarCotizante(camposPorSeccion.Cotizante, cotizante, gfx, page, fontX);

        if (camposPorSeccion.Conyuge != null)
            PintarConyugue(camposPorSeccion.Conyuge, conyuge, gfx, page, fontX);
        #endregion


        #region Beneficiarios
        // Llama el helper para cada sección usando reflection para obtener la lista:
        foreach (string seccion in seccionesBeneficiario)
        {
            var property = typeof(csAFE.PdfCamposPorSeccion).GetProperty(seccion);
            if (property != null)
            {
                var campos = property.GetValue(camposPorSeccion, null) as List<csAFE.PdfCamposFAE>;
                if (campos != null)
                {
                    PintarGrillaBeneficiarios(campos, beneficiarios, gfx, page, fontX);
                }
            }
        }
        #endregion

        //Pintar en hoja 2
        if (document.PageCount > 1)
        {
            PdfPage page2 = document.Pages[1]; // segunda página

            // 2. Obtener el XGraphics para dibujar
            XGraphics gfx2 = XGraphics.FromPdfPage(page2, XGraphicsPdfPageOptions.Append);

            if (camposPorSeccion.Conyuge != null)
                PintarCartaDD(camposPorSeccion.CartaDD, cotizante, gfx2, page2, fontX);
        }

        #region Comentado

        // Beneficiarios
        /*
        if (camposPorSeccion.Beneficiario != null)
        {
            int fila = 0;
            foreach (DataRow dr in beneficiarios)
            {
                foreach (var campo in camposPorSeccion.Beneficiario)
                {
                    double y = campo.Y + (campo.IncrementoY * fila);

                    if (campo.NombreCampo.StartsWith("BeneficiarioTipoId_"))
                    {
                        string tipoDoc = dr["BeneficiarioTipoId"].ToString();
                        if (campo.Valor == tipoDoc)
                        {
                            gfx.DrawString("X", fontX, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);
                        }
                    }
                    else if (campo.NombreCampo.StartsWith("IdGenero_"))
                    {
                        string tipoDoc = dr["IdGenero"].ToString();
                        if (campo.Valor == tipoDoc)
                        {
                            gfx.DrawString("X", fontX, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);
                        }
                    }
                    else if (campo.NombreCampo.StartsWith("IdGeneroIdent_"))
                    {
                        string tipoDoc = dr["IdGeneroIdent"].ToString();
                        if (campo.Valor == tipoDoc)
                        {
                            gfx.DrawString("X", fontX, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);
                        }
                    }
                    else if (campo.NombreCampo.StartsWith("NombresApellidos"))
                    {
                        string nombrecompleto =dr["Apellido1"].ToString() + " " + dr["Apellido2"].ToString() + " " + dr["Nombre1"].ToString() + " " + dr["Nombre2"].ToString();                        
                        gfx.DrawString(nombrecompleto, fontX, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);

                    }
                    else if (campo.NombreCampo.StartsWith("DepartamentoContacto"))
                    {
                        string nombrecompleto = dr["DepartamentoContacto"].ToString().Substring(0,3);
                        gfx.DrawString(nombrecompleto, fontX, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);

                    }
                    else if (campo.NombreCampo.StartsWith("MunicipioContacto"))
                    {
                        string nombrecompleto = dr["MunicipioContacto"].ToString().Substring(0, 3);
                        gfx.DrawString(nombrecompleto, fontX, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);

                    }
                    else
                    {
                        string valor = "";
                        if (dr.Table.Columns.Contains(campo.NombreCampo) && dr[campo.NombreCampo] != null)
                        {
                            valor = dr[campo.NombreCampo].ToString();
                            gfx.DrawString(valor, fontX, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);
                        }
                        else
                        {
                            //Separar la fecha de nacimiento en dia mes y año
                            if (campo.NombreCampo.StartsWith("FechaNacimiento_"))
                            {
                                valor = dr["FechaNacimiento"].ToString();
                                partes = valor.Split('/');

                                if (campo.NombreCampo == "FechaNacimiento_dia")
                                {
                                    gfx.DrawString(partes[0].ToString(), fontX, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);
                                }
                                else if (campo.NombreCampo == "FechaNacimiento_mes")
                                {
                                    gfx.DrawString(partes[1].ToString(), fontX, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);
                                }
                                else if (campo.NombreCampo == "FechaNacimiento_ano")
                                {
                                    gfx.DrawString(partes[2].ToString(), fontX, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);
                                }
                            }
                        }
                    }
                }
                fila++;
            }
        }*/
        #endregion
        byte[] pdfBytes;
        using (MemoryStream stream = new MemoryStream())
        {
            document.Save(stream, false);
            //return stream.ToArray();
            pdfBytes = stream.ToArray();
        }

        string RutaFile = ConfigurationManager.AppSettings["RutaFileAFE"].ToString();
        string RutaFormulario = RutaFile + Session["RutaRelativaBD"].ToString() + "\\SinFirmar\\";
        try
        {

            if (!Directory.Exists(RutaFormulario))
            {
                DirectoryInfo d = Directory.CreateDirectory(RutaFormulario);
            }

            // Nombre con timestamp para evitar sobreescrituras si quieres
            string nombreArchivo = "Formulario_" + cotizante["BeneficiarioId"].ToString() + ".pdf";
            string rutaCompleta = Path.Combine(RutaFormulario, nombreArchivo);
            Session["NombreFormularioAfiliacion"] = nombreArchivo;
            // Escribir los bytes directamente
            File.WriteAllBytes(rutaCompleta, pdfBytes);
            // Alternativa: document.Save(rutaCompleta); // si no necesitas el byte[] de nuevo
        }
        catch (Exception ex)
        {
            // Manejar error de escritura, por ejemplo permisos, ruta inválida, etc.
            // Loguear o reaccionar según tu lógica
            System.Diagnostics.Debug.WriteLine("Error guardando en disco: " + ex.Message);
        }
        return pdfBytes;
    }

    public void PintarCartaDD(List<csAFE.PdfCamposFAE> campos, DataRow persona,
               XGraphics gfx, PdfPage page, XFont font)
    {
       
        //if (cotizante != null && camposPorSeccion.Cotizante != null)
        //{
        if (persona == null || campos == null) return;

        foreach (var campo in campos)
        {
            if (campo.NombreCampo.StartsWith("NombresApellidos"))
            {
                string nombrecompleto = persona["Nombre1"].ToString() + " " + persona["Nombre2"].ToString() + " " +
                    persona["Apellido1"].ToString() + " " + persona["Apellido2"].ToString();
                gfx.DrawString(nombrecompleto, font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
            }
            else if (campo.NombreCampo.StartsWith("BeneficiarioTipoId_"))
            {
                string tipoDoc = persona["BeneficiarioTipoId"].ToString();
                if (campo.Valor == tipoDoc)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else if (campo.NombreCampo.StartsWith("P1_"))
            {
                string tipoDoc = persona["P1"].ToString();
                if (campo.Valor == tipoDoc)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else if (campo.NombreCampo.StartsWith("P2_"))
            {
                string tipoDoc = persona["P2"].ToString();
                if (campo.Valor == tipoDoc)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else if (campo.NombreCampo.StartsWith("P3_"))
            {
                string tipoDoc = persona["P3"].ToString();
                if (campo.Valor == tipoDoc)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else if (campo.NombreCampo.StartsWith("P4_"))
            {
                string tipoDoc = persona["P4"].ToString();
                if (campo.Valor == tipoDoc)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else if (campo.NombreCampo.StartsWith("P5_"))
            {
                string tipoDoc = persona["P5"].ToString();
                if (campo.Valor == tipoDoc)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else if (campo.NombreCampo.StartsWith("P6_"))
            {
                string tipoDoc = persona["P6"].ToString();
                if (campo.Valor == tipoDoc)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else if (campo.NombreCampo.StartsWith("P7_"))
            {
                string tipoDoc = persona["P7"].ToString();
                if (campo.Valor == tipoDoc)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else if (campo.NombreCampo.StartsWith("P8_"))
            {
                string tipoDoc = persona["P8"].ToString();
                if (campo.Valor == tipoDoc)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }            
            else
            {
                string valor = string.Empty;
                if (persona.Table.Columns.Contains(campo.NombreCampo) && persona[campo.NombreCampo] != null)
                {
                    valor = persona[campo.NombreCampo].ToString();
                    gfx.DrawString(valor, font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
                
            }
        }
    }

    public void PintarConyugue(List<csAFE.PdfCamposFAE> campos, DataRow persona,
               XGraphics gfx, PdfPage page, XFont font)
    {
        string[] partes;
        if (persona == null || campos == null) return;

        //if (conyuge != null && camposPorSeccion.Conyuge != null)
        //{
        foreach (var campo in campos)
        {
            if (campo.NombreCampo.StartsWith("BeneficiarioTipoId_"))
            {
                string tipoDoc = persona["BeneficiarioTipoId"].ToString();
                if (campo.Valor == tipoDoc)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else if (campo.NombreCampo.StartsWith("IdGenero_"))
            {
                string tipoDoc = persona["IdGenero"].ToString();
                if (campo.Valor == tipoDoc)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else if (campo.NombreCampo.StartsWith("IdGeneroIdent_"))
            {
                string tipoDoc = persona["IdGeneroIdent"].ToString();
                if (campo.Valor == tipoDoc)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else
            {
                string valor = string.Empty;
                if (persona.Table.Columns.Contains(campo.NombreCampo) && persona[campo.NombreCampo] != null)
                {
                    valor = persona[campo.NombreCampo].ToString();
                    gfx.DrawString(valor, font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
                else
                {
                    //Separar la fecha de nacimiento en dia mes y año
                    if (campo.NombreCampo.StartsWith("FechaNacimiento_"))
                    {
                        valor = persona["FechaNacimiento"].ToString();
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
        //}
    }
    
    public void PintarCotizante(List<csAFE.PdfCamposFAE> campos, DataRow persona, 
                XGraphics gfx, PdfPage page, XFont font)
    {
        string[] partes;
        //if (cotizante != null && camposPorSeccion.Cotizante != null)
        //{
        if (persona == null || campos == null) return;

        foreach (var campo in campos)
        {
            if (campo.NombreCampo.StartsWith("TipoTramite_"))
            {
                string tipoDoc = persona["TipoTramite"].ToString();
                if (campo.Valor == tipoDoc)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else if (campo.NombreCampo.StartsWith("TipoAfiliacion_"))
            {
                string tipoDoc = persona["TipoAfiliacion"].ToString();
                if (campo.Valor == tipoDoc)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else if (campo.NombreCampo.StartsWith("TipoRegimen_"))
            {
                string tipoDoc = persona["TipoRegimen"].ToString();
                if (campo.Valor == tipoDoc)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else if (campo.NombreCampo.StartsWith("ContribucionSoli_"))
            {
                string tipoDoc = persona["ContribucionSoli"].ToString();
                if (campo.Valor == tipoDoc)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else if (campo.NombreCampo.StartsWith("TipoAfiliado_"))
            {
                string tipoDoc = persona["TipoAfiliado"].ToString();
                if (campo.Valor == tipoDoc)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else if (campo.NombreCampo.StartsWith("TipoCotizante_"))
            {
                string tipoDoc = persona["TipoCotizante"].ToString();
                if (campo.Valor == tipoDoc)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else if (campo.NombreCampo.StartsWith("BeneficiarioTipoId_"))
            {
                string tipoDoc = persona["BeneficiarioTipoId"].ToString();
                if (campo.Valor == tipoDoc)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else if (campo.NombreCampo.StartsWith("EmpleadorTipoId_"))
            {
                string tipoDoc = persona["EmpleadorTipoId"].ToString();
                if (campo.Valor == tipoDoc)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else if (campo.NombreCampo.StartsWith("IdGenero_"))
            {
                string tipoDoc = persona["IdGenero"].ToString();
                if (campo.Valor == tipoDoc)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else if (campo.NombreCampo.StartsWith("IdGeneroIdent_"))
            {
                string tipoDoc = persona["IdGeneroIdent"].ToString();
                if (campo.Valor == tipoDoc)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else if (campo.NombreCampo.StartsWith("Discapacidad_"))
            {
                string tipoDoc = persona["Discapacidad"].ToString();
                if (campo.Valor == tipoDoc)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else if (campo.NombreCampo.StartsWith("TieneEncuestaSisben_"))
            {
                string tipoDoc = persona["TieneEncuestaSisben"].ToString();
                if (campo.Valor == tipoDoc)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else if (campo.NombreCampo.StartsWith("IdZona_"))
            {
                string tipoDoc = persona["IdZona"].ToString();
                if (campo.Valor == tipoDoc)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else if (campo.NombreCampo.StartsWith("Salario"))
            {
                double salario;
                double.TryParse(persona["Salario"].ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out salario);
                gfx.DrawString(salario.ToString("C2"), font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
            }

            else
            {
                string valor = string.Empty;
                if (persona.Table.Columns.Contains(campo.NombreCampo) && persona[campo.NombreCampo] != null)
                {
                    valor = persona[campo.NombreCampo].ToString();
                    gfx.DrawString(valor, font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
                else
                {
                    //Separar la fecha de nacimiento en dia mes y año
                    if (campo.NombreCampo.StartsWith("FechaNacimiento_"))
                    {
                        valor = persona["FechaNacimiento"].ToString();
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
        //}
    }

    private void PintarGrillaBeneficiarios(List<csAFE.PdfCamposFAE> camposGrilla, 
                List<DataRow> beneficiarios, XGraphics gfx, PdfPage page, XFont fontX)
    {
        string[] partes;

        int fila = 0;
        foreach (DataRow dr in beneficiarios)
        {
            foreach (var campo in camposGrilla)
            {
                double y = campo.Y + (campo.IncrementoY * fila);
                // Si hay OffsetsY y existe valor para la fila actual, úsalo
                if (campo.OffsetsY != null && campo.OffsetsY.Count > fila)
                {
                    y += campo.OffsetsY[fila];
                }

                if (campo.NombreCampo.StartsWith("BeneficiarioTipoId_"))
                {
                    string tipoDoc = dr["BeneficiarioTipoId"].ToString();
                    if (campo.Valor == tipoDoc)
                    {
                        gfx.DrawString("X", fontX, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);
                    }
                }
                else if (campo.NombreCampo.StartsWith("TieneEncuestaSisben_"))
                {
                    string tipoDoc = dr["TieneEncuestaSisben"].ToString();
                    if (campo.Valor == tipoDoc)
                    {
                        gfx.DrawString("X", fontX, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);
                    }
                }
                else if (campo.NombreCampo.StartsWith("Discapacidad_"))
                {
                    string tipoDoc = dr["Discapacidad"].ToString();
                    if (campo.Valor == tipoDoc)
                    {
                        gfx.DrawString("X", fontX, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);
                    }
                }
                else if (campo.NombreCampo.StartsWith("IdZona_"))
                {
                    string tipoDoc = dr["IdZona"].ToString();
                    if (campo.Valor == tipoDoc)
                    {
                        gfx.DrawString("X", fontX, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);
                    }
                }
                else if (campo.NombreCampo.StartsWith("IdGenero_"))
                {
                    string tipoDoc = dr["IdGenero"].ToString();
                    if (campo.Valor == tipoDoc)
                    {
                        gfx.DrawString("X", fontX, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);
                    }
                }
                else if (campo.NombreCampo.StartsWith("IdGeneroIdent_"))
                {
                    string tipoDoc = dr["IdGeneroIdent"].ToString();
                    if (campo.Valor == tipoDoc)
                    {
                        gfx.DrawString("X", fontX, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);
                    }
                }
                else if (campo.NombreCampo.StartsWith("NombresApellidos"))
                {
                    string nombrecompleto = dr["Apellido1"].ToString() + " " + dr["Apellido2"].ToString() + " " + dr["Nombre1"].ToString() + " " + dr["Nombre2"].ToString();
                    gfx.DrawString(nombrecompleto, fontX, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);
                }
                else if (campo.NombreCampo.StartsWith("DepartamentoContacto"))
                {
                    string nombrecompleto = dr["DepartamentoContacto"].ToString().Substring(0, 3);
                    gfx.DrawString(nombrecompleto, fontX, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);
                }
                else if (campo.NombreCampo.StartsWith("MunicipioContacto"))
                {
                    string nombrecompleto = dr["MunicipioContacto"].ToString().Substring(0, 3);
                    gfx.DrawString(nombrecompleto, fontX, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);
                }
                else
                {
                    string valor = "";
                    if (dr.Table.Columns.Contains(campo.NombreCampo) && dr[campo.NombreCampo] != null)
                    {
                        valor = dr[campo.NombreCampo].ToString();
                        gfx.DrawString(valor, fontX, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);
                    }
                    else
                    {
                        // Separar la fecha de nacimiento en dia mes y año
                        if (campo.NombreCampo.StartsWith("FechaNacimiento_"))
                        {
                            valor = dr["FechaNacimiento"].ToString();
                            partes = valor.Split('/');

                            if (campo.NombreCampo == "FechaNacimiento_dia")
                            {
                                gfx.DrawString(partes[0], fontX, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);
                            }
                            else if (campo.NombreCampo == "FechaNacimiento_mes")
                            {
                                gfx.DrawString(partes[1], fontX, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);
                            }
                            else if (campo.NombreCampo == "FechaNacimiento_ano")
                            {
                                gfx.DrawString(partes[2], fontX, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);
                            }
                        }
                    }
                }
            }
            fila++;
        }
    }
}