using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System.IO;
using Newtonsoft.Json;
using System.Globalization;
using System.Web.Services;

public partial class master_Default : System.Web.UI.Page
{
    string sRta = string.Empty;
    csUsuario cUsuario = new csUsuario();

    protected void Page_Load(object sender, EventArgs e)
    {
        cUsuario = (csUsuario)Session["Usuario"];
        if (!IsPostBack)
        {           
            //ActualizarEstilosPaso(0, 0);
            WizardView.ActiveViewIndex = 0;
            
            if (Session["DatosCapturaAE"] != null)
            {
                LLenarWizard((DataTable)Session["DatosCapturaAE"]);
            }
                
        }

        // Calcula y actualiza todos los pasos
        //CalcularPorcentaje(1, 3);
        //CalcularPorcentaje(2, 4);

        /*
        if (Session["PorTramite"] != null)
        {
            if (WizardView.ActiveViewIndex == 0)  //Tramite
                ActualizarBadgeVisual(1, Convert.ToInt32(Session["PorTramite"].ToString()));            
        }
        else
            ActualizarBadgeVisual(1, 0);

        if (Session["PorDatosBasicos"] != null)
        {
             if (WizardView.ActiveViewIndex == 1)   //Datos basicos
                ActualizarBadgeVisual(2, Convert.ToInt32(Session["PorDatosBasicos"].ToString()));            
        }
        else
            ActualizarBadgeVisual(2, 0);

        if (Session["PorDatosComplementarios"] != null)
        {
            if (WizardView.ActiveViewIndex == 2) //Datos complementarios
                ActualizarBadgeVisual(3, Convert.ToInt32(Session["PorDatosComplementarios"].ToString()));            
        }
        else
            ActualizarBadgeVisual(3, 0);

        ActualizarBadgeVisual(4, 0);
        ActualizarBadgeVisual(5, 0);
        ActualizarBadgeVisual(6, 0);
        ActualizarBadgeVisual(7, 0);
        */
        // Control visual del paso activo
        AplicarEstilosWizard(WizardView.ActiveViewIndex);
    }

    private void LLenarWizard(DataTable dt)
    {
        //DatosBasicos
        DataRow[] rDatosCot;
        //Buscar al cotizante
        rDatosCot = dt.Select("TipoBeneficiario = '0'");

        if (rDatosCot.Length > 0)
        {
            //Tramite    
            ctrTramite1.TipoTramite = rDatosCot[0]["TipoTramite"].ToString();
            ctrTramite1.IdRegimen = rDatosCot[0]["TipoRegimen"].ToString();
            ctrTramite1.TipoAfiliacion = rDatosCot[0]["TipoAfiliacion"].ToString();
            ctrTramite1.ContribucionSolidaria = rDatosCot[0]["ContribucionSoli"].ToString();
            ctrTramite1.TipoAfiliado = rDatosCot[0]["TipoAfiliado"].ToString();
            ctrTramite1.TipoCotizante = rDatosCot[0]["TipoCotizante"].ToString();

            //Datos básicos
            ctrDatosBasicos1.InicializarControlesDatosBasicos();
            ctrDatosBasicos1.IdTipoDocumento = rDatosCot[0]["BeneficiarioTipoId"].ToString();
            ctrDatosBasicos1.NoDocumeno = rDatosCot[0]["BeneficiarioId"].ToString();
            ctrDatosBasicos1.PApellido = rDatosCot[0]["Apellido1"].ToString();
            ctrDatosBasicos1.SApellido = rDatosCot[0]["Apellido2"].ToString();
            ctrDatosBasicos1.PNombre = rDatosCot[0]["Nombre1"].ToString();
            ctrDatosBasicos1.SNombre = rDatosCot[0]["Nombre2"].ToString();
            ctrDatosBasicos1.SexoBilogico = rDatosCot[0]["IdGenero"].ToString();
            ctrDatosBasicos1.SexoIdentificacion = rDatosCot[0]["IdGeneroIdent"].ToString();            
            ctrDatosBasicos1.Nacionalidad = rDatosCot[0]["IdNacionalidad"].ToString() == string.Empty ? "-1" : rDatosCot[0]["IdNacionalidad"].ToString();
            ctrDatosBasicos1.Pais = rDatosCot[0]["IdPais"].ToString() == string.Empty ?"-1": rDatosCot[0]["IdPais"].ToString();
            ctrDatosBasicos1.DptoLugar = rDatosCot[0]["DptoLugar"].ToString() == string.Empty ? "-1" : rDatosCot[0]["DptoLugar"].ToString();
            ctrDatosBasicos1.MunicipioLugar = rDatosCot[0]["MunicipioLugar"].ToString() == string.Empty ? "-1" : rDatosCot[0]["MunicipioLugar"].ToString();
            ctrDatosBasicos1.FechaNacimiento = rDatosCot[0]["FechaNacimiento"].ToString();

            //Datos complementarios
            ctrContacto1.CargarTablasParametricas(cUsuario.Regimen);
            ctrContacto1.IdEtnia = rDatosCot[0]["IdEtnia"].ToString();
            ctrContacto1.ComunidadIndig = rDatosCot[0]["ComunidadIndigena"].ToString();
            ctrContacto1.Discapacidad = rDatosCot[0]["Discapacidad"].ToString();
            ctrContacto1.Categoria = rDatosCot[0]["Categoria"].ToString() == string.Empty ? "-1" : rDatosCot[0]["Categoria"].ToString();
            ctrContacto1.Telefono = rDatosCot[0]["Telefono"].ToString();
            ctrContacto1.Celular = rDatosCot[0]["Celular"].ToString();
            ctrContacto1.Correo = rDatosCot[0]["Correo"].ToString();
            ctrContacto1.TieneEncuestaSisben = rDatosCot[0]["TieneEncuestaSisben"].ToString();
            ctrContacto1.ClasificacionSisben = rDatosCot[0]["ClasificacionSisben"].ToString() == string.Empty ? "-1" : rDatosCot[0]["ClasificacionSisben"].ToString();
            ctrContacto1.PoblacionEspecialSisben = rDatosCot[0]["IdPoblacionE"].ToString() == string.Empty ? "-1" : rDatosCot[0]["IdPoblacionE"].ToString();
            ctrContacto1.Arl = rDatosCot[0]["IdArl"].ToString() == string.Empty ? "-1" : rDatosCot[0]["IdArl"].ToString();
            ctrContacto1.Afp = rDatosCot[0]["IdAfp"].ToString() == string.Empty ? "-1" : rDatosCot[0]["IdAfp"].ToString();
            ctrContacto1.Salario = rDatosCot[0]["Salario"].ToString();

            ctrContacto1.TarifaCont = rDatosCot[0]["TarifaCont"].ToString();
            ctrContacto1.Direccion = rDatosCot[0]["Direccion"].ToString();
            ctrContacto1.DptoContacto = rDatosCot[0]["Dpto"].ToString();
            ctrContacto1.CiudadContacto = rDatosCot[0]["Ciudad"].ToString();
            ctrContacto1.Zona = rDatosCot[0]["IdZona"].ToString();
            ctrContacto1.LocalidadComu = rDatosCot[0]["LocalidadComuna"].ToString();
            ctrContacto1.Ips = rDatosCot[0]["IdIps"].ToString();

            //Declaraciones y autorizaciones
            Session["DatosCapturaAE"] = ValidaCargueDeclaracionAutorizaciones((DataTable)Session["DatosCapturaAE"]);
            ctrDeclaAutorizaciones1.CargarDeclaraciones("1");
        }
    }

    private DataTable ValidaCargueDeclaracionAutorizaciones(DataTable dt)
    {
        DataRow[] rDatos = dt.Select("TipoBeneficiario = 0");
        if (rDatos.Length > 0)
        {
            if (rDatos[0]["ContribucionSoli"].ToString() =="1") //Si contribucion solidaria es SI
            {
                rDatos[0]["Aut77"] = "X";
                rDatos[0]["Aut78"] = "X";
            }
            if (rDatos[0]["P1"].ToString() == "Si" && rDatos[0]["P2"].ToString() == "Si"
                    && rDatos[0]["P3"].ToString() == "Si" 
                    && rDatos[0]["P4"].ToString() == "Si" && rDatos[0]["P5"].ToString() == "Si") //
            {
                rDatos[0]["Aut76"] = "X";
            }
            rDatos[0]["Aut75"] = "X";

            //Validar si hay beneficiarios
            if (Session["BeneficiariosAE"] != null)
            {
                rDatos[0]["Aut69"] = "X";
                //Novedades para Inclusion de beneficiarios (Tipo afiliacion)
                if (rDatos[0]["TipoAfiliacionBD"].ToString() != "1")
                    rDatos[0]["N7"] = "X";
            }           
        }
        return dt;
    }
    private int CalcularPorcentaje(int paso, int totalCampos)
    {
        int llenos = 0;

        switch (paso)
        {
            //case 1:
            //    if (!string.IsNullOrWhiteSpace(ddlTipoDoc.SelectedValue)) llenos++;
            //    if (!string.IsNullOrWhiteSpace(txtDocumento.Text)) llenos++;
            //    if (!string.IsNullOrWhiteSpace(ddlAfiliacion.SelectedValue)) llenos++;
            //    break;
            case 2:
            //    if (!string.IsNullOrWhiteSpace(TextBox1.Text)) llenos++;
            //    if (!string.IsNullOrWhiteSpace(TextBox2.Text)) llenos++;
            //    if (!string.IsNullOrWhiteSpace(txtNoMatricula.Text)) llenos++;
                break;
            case 3:
                // Añade campos si aplica
                break;
        }

        int porcentaje = (int)(((double)llenos / totalCampos) * 100);

        // Actualizar visualmente
        //ActualizarBadgeVisual(paso, porcentaje);

        return porcentaje;
    }

    private void AplicarEstilosWizard(int pasoActual)
    {
        // Limpia clases
        step1.Attributes["class"] = "wizard-step step-inactive";
        step2.Attributes["class"] = "wizard-step step-inactive";
        step3.Attributes["class"] = "wizard-step step-inactive";
        step4.Attributes["class"] = "wizard-step step-inactive";
        step5.Attributes["class"] = "wizard-step step-inactive";
        step6.Attributes["class"] = "wizard-step step-inactive";
        step7.Attributes["class"] = "wizard-step step-inactive";

        // Activa el paso actual
        switch (pasoActual)
        {
            case 0:
                step1.Attributes["class"] = "wizard-step step-active";
                break;
            case 1:
                step2.Attributes["class"] = "wizard-step step-active";
                break;
            case 2:
                step3.Attributes["class"] = "wizard-step step-active";
                break;
            case 3:
                step4.Attributes["class"] = "wizard-step step-active";
                break;
            case 4:
                step5.Attributes["class"] = "wizard-step step-active";
                break;
            case 5:
                step6.Attributes["class"] = "wizard-step step-active";
                break;
            case 6:
                step7.Attributes["class"] = "wizard-step step-active";
                break;
        }
    }
    /*
    private void ActualizarBadgeVisual(int paso, int porcentaje)
    {
        HtmlGenericControl badge = null;

        switch (paso)
        {
            case 1:
                badge = badge1;
                break;
            case 2:
                badge = badge2;
                break;
            case 3:
                badge = badge3;
                break;
            case 4:
                badge = badge4;
                break;
            case 5:
                badge = badge5;
                break;
            case 6:
                badge = badge6;
                break;
            case 7:
                badge = badge7;
                break;
        }

        if (badge != null)
        {
            badge.InnerText = porcentaje + "%";
            EstablecerColorBadge(badge, porcentaje);
        }
    }
   
    private void EstablecerColorBadge(HtmlGenericControl badge, int porcentaje)
    {
        string css = "badge ";

        if (porcentaje == 100)
            css += "badge-success";
        else if (porcentaje >= 50)
            css += "badge-warning";
        else
            css += "badge-danger";

        badge.Attributes["class"] = css;
    }
     */
    protected void btnNext1_Click(object sender, EventArgs e)
    {
        if (Session["DatosCapturaAE"] != null)
        {
            int nPaso = 1;
            WizardView.ActiveViewIndex = nPaso;
            //int porcentaje = ctrTramite1.CalcularPorcentaje(nPaso, 6);
           
            // Actualizar visualmente
            //ActualizarBadgeVisual(nPaso, porcentaje);
            AplicarEstilosWizard(nPaso);
            

            ctrTramite1.GuardarTramite((DataTable)Session["DatosCapturaAE"]);
            //ctrDatosBasicos1.Title("Datos Básicos de Identificación Cotizante o Cabeza de Familia");
        }
        else
        {
            MessageAlert1.MensajeAlert("No existen datos de sesión para continuar con la afiliación.");
        }        
    }

    protected void btnBack1_Click(object sender, EventArgs e)
    {
        if (Session["DatosCapturaAE"] != null)
        {
            WizardView.ActiveViewIndex = 0;

            //int porcentaje = ctrTramite.CalcularPorcentaje(1, 3);
            /*
             if (Session["PorTramite"] != null)
                 // Actualizar visualmente
                 ActualizarBadgeVisual(1, Convert.ToInt32(Session["PorTramite"].ToString()));
             */
            AplicarEstilosWizard(0);
            LLenarWizard((DataTable)Session["DatosCapturaAE"]);
        }
        else
        {
            MessageAlert1.MensajeAlert("No existen datos de sesión para continuar con la afiliación.");
        }
    }

    protected void btnNext2_Click(object sender, EventArgs e)
    {
        string sMsj = string.Empty;
        if (Session["DatosCapturaAE"] != null)
        {
            int nPaso = 2;
           
            //int porcentaje = ctrDatosBasicos1.CalcularPorcentaje(nPaso, 4);

            //ActualizarBadgeVisual(nPaso, porcentaje);
            

            sMsj = ctrDatosBasicos1.GuardarDatosBasicosCotizante((DataTable)Session["DatosCapturaAE"]);
            if (sMsj ==string.Empty)
            {
                WizardView.ActiveViewIndex = nPaso;
                AplicarEstilosWizard(nPaso);
                ctrContacto1.DatosComplementariosCotizante(true);
                ctrContacto1.AgregarBeneficiarios(false);
                MessageAlert1.Ocultar();
            }
            else
            {
                MessageAlert1.MensajeAlert(sMsj);
            }
            //Hacerlo tambien para el paso 1
            //porcentaje = ctrTramite.CalcularPorcentaje(1, 3);
            /*
            if (Session["PorTramite"] != null)
                ActualizarBadgeVisual(1, Convert.ToInt32(Session["PorTramite"].ToString()));
            */
        }
        else
        {
            MessageAlert1.MensajeAlert("No existen datos de sesión para continuar con la afiliación.");
        }        
    }

    protected void btnBack2_Click(object sender, EventArgs e)
    {
        if (Session["DatosCapturaAE"] != null)
        {
            WizardView.ActiveViewIndex = 1;

            //int porcentaje = ctrDatosBasicos1.CalcularPorcentaje(2, 3);
            /*
            if (Session["PorDatosBasicos"] != null)
                // Actualizar visualmente
                ActualizarBadgeVisual(2, Convert.ToInt32(Session["PorDatosBasicos"].ToString()));
            */
            AplicarEstilosWizard(1);
            LLenarWizard((DataTable)Session["DatosCapturaAE"]);
        }
        else
        {
            MessageAlert1.MensajeAlert("No existen datos de sesión para continuar con la afiliación.");
        }
    }

    protected void btnNext3_Click(object sender, EventArgs e)
    {
        int nPaso = 3;
        MessageAlert1.Ocultar();
        sRta = ctrContacto1.ValidaCamposVacios();
        if (sRta == string.Empty)
        {
            WizardView.ActiveViewIndex = nPaso;
            //int porcentaje = ctrContacto1.CalcularPorcentaje(nPaso, 4);
            //CalcularPorcentaje(2, 3);

            //ActualizarBadgeVisual(nPaso, porcentaje);
            AplicarEstilosWizard(nPaso);
            Session["DatosCapturaAE"] = ctrContacto1.LlenarDatosComplementarios((DataTable)Session["DatosCapturaAE"]);
            /*
            if (Session["PorDatosBasicos"] != null)
                ActualizarBadgeVisual(2, Convert.ToInt32(Session["PorDatosBasicos"].ToString()));
            */
        }
        else
        {
            MessageAlert1.MensajeAlert(sRta);
        }
    }

    protected void btnBack3_Click(object sender, EventArgs e)
    {
        WizardView.ActiveViewIndex = 2;
        /*
        if (Session["PorDatosGF"] != null)
            // Actualizar visualmente
            ActualizarBadgeVisual(3, Convert.ToInt32(Session["PorDatosGF"].ToString()));
        */
        AplicarEstilosWizard(2);
    }

    protected void btnNext4_Click(object sender, EventArgs e)
    {
        //Este me lo posiciona en Generar la afiliacion
        int nPaso = 6;
        WizardView.ActiveViewIndex = nPaso;
        //int porcentaje = ctrContacto1.CalcularPorcentaje(nPaso, 4);
        //CalcularPorcentaje(2, 3);

        //ActualizarBadgeVisual(nPaso, porcentaje);
        AplicarEstilosWizard(nPaso);
        //ctrDeclaAutorizaciones1.CargarDeclaraciones("1");
        /*
        //Este me lo posiciona en Generar la afiliacion
        int nPaso = 7;
        WizardView.ActiveViewIndex = nPaso;
        //int porcentaje = ctrContacto1.CalcularPorcentaje(nPaso, 4);
        //CalcularPorcentaje(2, 3);

        //ActualizarBadgeVisual(nPaso, porcentaje);
        AplicarEstilosWizard(nPaso);                
       */
    }

    protected void btnGenerarAfiliacion_Click(object sender, EventArgs e)
    {
        csAFE cAFE = new csAFE();
        DatosCotizante dDatosCotizante = (DatosCotizante)Session["dDatosCotizante"];

        MessageAlert1.Ocultar();
        if (Session["DatosCapturaAE"] != null)
        {
            byte[] pdfBytes = EscribirFormularioAfiliacion((DataTable)Session["DatosCapturaAE"]);

            string baseUrl = ConfigurationManager.AppSettings["DocsExterna"].ToString();
            string url = baseUrl + "img/AFE/" + Session["RutaRelativaBD"].ToString() + "/SinFirmar/" + Session["NombreFormularioAfiliacion_Marca"].ToString(); //ResolveUrl("~/Firmados/miDocumento.pdf");

            ltPdfViewer.Text = "<iframe src='" + url + "'></iframe>";

            pnlGenerarAE.Visible = pnlEnvioCorreo.Visible = false;
            pnlPDF.Visible = true;

            //cAFE.CrearGrupoFamiliarAFE((DataTable)Session["DatosCapturaAE"]);
            if (cAFE.CrearGrupoFamiliarAFE(
                        cAFE.ActualizarIdProduccion((DataTable)Session["DatosCapturaAE"],
                            dDatosCotizante.IdProduccion)))
            {
                //Actualizar estado del Formulario a preradicado
                string RutaPdfPreradicado = Session["RutaRelativaBD"].ToString() + "/SinFirmar/" +
                    Session["NombreFormularioAfiliacion"].ToString();
                cAFE.ActualizarSolicitudAFE(1, "0",
                    Convert.ToInt64(dDatosCotizante.IdProduccion), RutaPdfPreradicado);
            }
            
        }
        else
        {
            MessageAlert1.MensajeAlert("Los tiempos de procesamiento fueron muy extensos, no existen los datos para procesar la afiliación.");
        }        
    }

    protected void btnRegresar_Click(object sender, EventArgs e)
    {
        WizardView.ActiveViewIndex = 6;
        /*
        if (Session["PorDatosGF"] != null)
            // Actualizar visualmente
            ActualizarBadgeVisual(3, Convert.ToInt32(Session["PorDatosGF"].ToString()));
        */
        AplicarEstilosWizard(6);
    }

    /// <summary>
    /// Toma un PdfDocument (sin marca) y genera un nuevo PDF con la marca de agua indicada.
    /// </summary>
    /// <param name="sourceDocument">Documento abierto sin marca.</param>
    /// <param name="watermarkText">Texto de la marca de agua (p.ej. "BORRADOR").</param>
    /// <param name="outputPath">Ruta completa donde se guardará el PDF con marca.</param>
    public static void GenerateWatermarkedPdf(PdfDocument sourceDocument, string watermarkText, string outputPath)
    {
        // Para cada página del documento
        foreach (PdfPage page in sourceDocument.Pages)
        {
            
            // Dibujar por debajo del contenido existente (Prepend)
            XGraphics gfx = XGraphics.FromPdfPage(page, XGraphicsPdfPageOptions.Append);
            XGraphicsState state = gfx.Save();

            // Configurar fuente y pincel semi-transparente
            var font = new XFont("Arial", 60, XFontStyle.Bold);
            var brush = new XSolidBrush(XColor.FromArgb(80, 150, 150, 150)); // 80/255 alpha

            // Calculamos el rectángulo de toda la página
            var rect = new XRect(0, 0, page.Width.Point, page.Height.Point);
            var center = new XPoint(page.Width.Point / 2, page.Height.Point / 2);

            // Guardamos estado, rotamos e imprimimos el texto
            gfx.Save();
            gfx.RotateAtTransform(-45, center);
            gfx.DrawString(watermarkText, font, brush, rect, XStringFormats.Center);
            gfx.Restore();
        }

        // Guardamos el documento completo en la ruta de salida
        sourceDocument.Save(outputPath);
    }
    
    private byte[] EscribirFormularioAfiliacion(DataTable dtDatos)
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
        //XFont font = new XFont("Tahoma", 8, XFontStyle.Bold);
        XFont fontX = new XFont("Tahoma", 7, XFontStyle.Regular);
        XFont fontXX = new XFont("Tahoma", 6, XFontStyle.Regular);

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
                    PintarGrillaBeneficiarios(campos, beneficiarios, gfx, page, fontXX);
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

            if (camposPorSeccion.Cotizante != null)
                PintarCartaDD(camposPorSeccion.CartaDD, cotizante, gfx2, page2, fontX);
            
            //Declaracion Juramentada
            if (camposPorSeccion.Conyuge != null)
                PintarDeclaracionJuramentada(camposPorSeccion.CartaDD, conyuge, gfx2, page2, fontX);
        }

        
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

            //Crear Marca de agua
            var docSinMarca = PdfReader.Open(rutaCompleta, PdfDocumentOpenMode.Modify);
            string NameFileMarca = "Formulario_Marca_" + cotizante["BeneficiarioId"].ToString() + ".pdf";
            Session["NombreFormularioAfiliacion_Marca"] = NameFileMarca;
            GenerateWatermarkedPdf(
                docSinMarca,"BORRADOR",RutaFormulario + NameFileMarca
            );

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
            else if (campo.NombreCampo.StartsWith("Telefono"))
            {
                string dato = persona["Telefono"].ToString() == string.Empty ? persona["Celular"].ToString(): persona["Telefono"].ToString();
                
                gfx.DrawString(dato, font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
               
            }
            else if (campo.NombreCampo.StartsWith("BeneficiarioTipoId_"))
            {
                string tipoDoc = persona["BeneficiarioTipoId"].ToString();
                if (campo.Valor == tipoDoc)
                {
                    DataRow CodigoTipoDocumento = ((DataSet)(Session["TiposDocumentosAE"])).Tables[0].AsEnumerable().FirstOrDefault(r => r["IdTipo"].ToString() == tipoDoc);
                    gfx.DrawString(CodigoTipoDocumento["codigo"].ToString(), font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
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
            else if (campo.NombreCampo.StartsWith("ViviendaPropia_"))
            {
                string valor = persona["ViviendaPropia"].ToString();
                if (campo.Valor == valor)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else if (campo.NombreCampo.StartsWith("PAgropecuario_"))
            {
                string valor = persona["PAgropecuario"].ToString();
                if (campo.Valor == valor)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else if (campo.NombreCampo.StartsWith("NEscolaridad_"))
            {
                string valor = persona["NEscolaridad"].ToString();
                if (campo.Valor == valor)
                {
                    gfx.DrawString("X", font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                }
            }
            else if (campo.NombreCampo.StartsWith("PosicionOcupacional_"))
            {
                string valor = persona["PosicionOcupacional"].ToString();
                if (campo.Valor == valor)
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

    public void PintarDeclaracionJuramentada(List<csAFE.PdfCamposFAE> campos, DataRow conyuge,
              XGraphics gfx, PdfPage page, XFont font)
    {
        if (conyuge == null || campos == null) return;

        foreach (var campo in campos)
        {
            if (campo.NombreCampo.StartsWith("NombreConyuge"))
            {
                gfx.DrawString(conyuge["NombreConyuge"].ToString(), font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
            }
            else if (campo.NombreCampo.StartsWith("TipoDocConyuge"))
            {
                gfx.DrawString(conyuge["TipoDocConyuge"].ToString(), font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
            }
            else if (campo.NombreCampo.StartsWith("NoDocumentoConyuge"))
            {
                gfx.DrawString(conyuge["NoDocumentoConyuge"].ToString(), font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
            }
            else if (campo.NombreCampo.StartsWith("DiaTextoFConvivencia"))
            {
                gfx.DrawString(conyuge["DiaTextoFConvivencia"].ToString(), font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
            }
            else if (campo.NombreCampo.StartsWith("AnoTextoFConvivencia"))
            {
                gfx.DrawString(conyuge["AnoTextoFConvivencia"].ToString(), font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
            }
            //string valor = string.Empty;
            //if (conyuge.Table.Columns.Contains(campo.NombreCampo) && conyuge[campo.NombreCampo] != null)
            //{
            //    valor = conyuge[campo.NombreCampo].ToString();
            //    gfx.DrawString(valor, font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
            //}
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
                    DataRow CodigoTipoDocumento = ((DataSet)(Session["TiposDocumentosAE"])).Tables[0].AsEnumerable().FirstOrDefault(r => r["IdTipo"].ToString() == tipoDoc);
                    gfx.DrawString(CodigoTipoDocumento["codigo"].ToString(), font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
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
        string valor = string.Empty;
        XFont fontXDir;
        XFont fontXDirEmp;
        string direccion;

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
                    DataRow CodigoTipoDocumento = ((DataSet)(Session["TiposDocumentosAE"])).Tables[0].AsEnumerable().FirstOrDefault(r => r["IdTipo"].ToString() == tipoDoc);
                    gfx.DrawString(CodigoTipoDocumento["codigo"].ToString(), font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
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
            else if (campo.NombreCampo == "Direccion")
            {
                direccion = persona["Direccion"].ToString();

                fontXDir = CalcularFontText(170, direccion, font, gfx);
                gfx.DrawString(direccion, fontXDir, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);                
            }
            else if (campo.NombreCampo == "DireccionEmpresa")
            {
                direccion = persona["DireccionEmpresa"].ToString();

                fontXDirEmp = CalcularFontText(100, direccion, font, gfx);
                gfx.DrawString(direccion, fontXDirEmp, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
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

            else if (campo.NombreCampo.StartsWith("TarifaContrib"))
            {
                double TarifaContrib;
                double.TryParse(persona["TarifaCont"].ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out TarifaContrib);
                gfx.DrawString(TarifaContrib.ToString("C2"), font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
            }
            //else if (campo.NombreCampo.StartsWith("DepartamentoLugar") ||
            //        campo.NombreCampo.StartsWith("MunicipioLugar"))
            //{
            //    //Para estos tipos de documento CE,PS,PT,SC replicar el pais en el departamemto lugar
            //    if (persona["BeneficiarioTipoId"].ToString() =="4" || 
            //            persona["BeneficiarioTipoId"].ToString() =="7" ||
            //            persona["BeneficiarioTipoId"].ToString() == "8" ||
            //            persona["BeneficiarioTipoId"].ToString() == "10")
            //    {
            //        gfx.DrawString(persona["Pais"].ToString(), font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
            //    }    
            //    else
            //    {
            //        valor = string.Empty;
            //        if (persona.Table.Columns.Contains(campo.NombreCampo) && persona[campo.NombreCampo] != null)
            //        {
            //            valor = persona[campo.NombreCampo].ToString();
            //            gfx.DrawString(valor, font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
            //        }
            //    }
            //}
            else
            {
                valor = string.Empty;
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
                    else if (campo.NombreCampo.StartsWith("FechaNovedad_"))
                    {
                        valor = persona["FechaNovedad"].ToString();
                        if (valor!=string.Empty)
                        {
                            partes = valor.Split('/');

                            if (campo.NombreCampo == "FechaNovedad_dia")
                            {
                                gfx.DrawString(partes[0].ToString(), font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                            }
                            else if (campo.NombreCampo == "FechaNovedad_mes")
                            {
                                gfx.DrawString(partes[1].ToString(), font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                            }
                            else if (campo.NombreCampo == "FechaNovedad_ano")
                            {
                                gfx.DrawString(partes[2].ToString(), font, XBrushes.Black, new XRect(campo.X, campo.Y, page.Width, page.Height), XStringFormats.TopLeft);
                            }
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
        XFont fontXNombresApellidos;
        XFont fontXDir;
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
                        DataRow CodigoTipoDocumento = ((DataSet)(Session["TiposDocumentosAE"])).Tables[0].AsEnumerable().FirstOrDefault(r => r["IdTipo"].ToString() == tipoDoc);
                        gfx.DrawString(CodigoTipoDocumento["codigo"].ToString(), fontX, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);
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
                    //Controlar que el nombre y apellido se adapte a la celda
                    string nombrecompleto = dr["Apellido1"].ToString() + " " + dr["Apellido2"].ToString() + " " + dr["Nombre1"].ToString() + " " + dr["Nombre2"].ToString();
                    //double maxWidth = 130;

                    fontXNombresApellidos = CalcularFontText(130, nombrecompleto, fontX, gfx);
                    //fontXNombresApellidos = fontX;
                    //double textWidth = gfx.MeasureString(nombrecompleto, fontXNombresApellidos).Width;
                    //while (textWidth > maxWidth && fontXNombresApellidos.Size > 4)
                    //{
                    //    fontXNombresApellidos = new XFont("Tahoma", fontXNombresApellidos.Size - 0.3, XFontStyle.Regular);
                    //    textWidth = gfx.MeasureString(nombrecompleto, fontXNombresApellidos).Width;
                    //}
                    gfx.DrawString(nombrecompleto, fontXNombresApellidos, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);
                }
                else if (campo.NombreCampo.StartsWith("Direccion"))
                {
                    string direccion = dr["Direccion"].ToString();

                    fontXDir = CalcularFontText(100, direccion, fontX, gfx);
                    gfx.DrawString(direccion, fontXDir, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);
                }
                else if (campo.NombreCampo.StartsWith("Pais"))
                {
                    string nombrecompleto = dr["Pais"].ToString().Substring(0, 3);
                    gfx.DrawString(nombrecompleto, fontX, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);
                }
                else if (campo.NombreCampo.StartsWith("DepartamentoLugar"))
                {
                    string nombrecompleto = dr["DepartamentoLugar"].ToString().Substring(0, 3);
                    gfx.DrawString(nombrecompleto, fontX, XBrushes.Black, new XRect(campo.X, y, page.Width, page.Height), XStringFormats.TopLeft);
                }

                else if (campo.NombreCampo.StartsWith("MunicipioLugar"))
                {
                    string nombrecompleto = dr["MunicipioLugar"].ToString().Substring(0, 3);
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

    private XFont CalcularFontText(double maxWidth, string cadena, 
            XFont Font, XGraphics gfx)
    {        
        double textWidth1 = gfx.MeasureString(cadena, Font).Width;
        // Si el texto excede el ancho, reducir la fuente gradualmente
        while (textWidth1 > maxWidth && Font.Size > 4)
        {
            Font = new XFont("Arial", Font.Size - 0.3, XFontStyle.Regular);
            textWidth1 = gfx.MeasureString(cadena, Font).Width;
        }
        return Font;
    }

    protected void btnContinuarFirma_Click(object sender, EventArgs e)
    {
        if (Session["DatosCapturaAE"] != null)
        {
            pnlGenerarAE.Visible = pnlPDF.Visible = false;
            pnlEnvioCorreo.Visible = true;
            DataRow Cotizante = ((DataTable)Session["DatosCapturaAE"]).AsEnumerable().FirstOrDefault(r => r["TipoBeneficiario"].ToString() == "0");
            ctrfirma1.GenerarUrlTarjetas(Cotizante);
        }
    }

    private string EnviarEmailCotizante(DataRow Cotizante,string Slot, string Aquien,
                string RutaArchivoPdf,string sNameFilePdf)
    {
        FirmaService cFirma = new FirmaService();
        csEmail email = new csEmail();

        if (cFirma.SolicitudFirma(Cotizante["RadicadoTmp"].ToString(),
                        Slot, RutaArchivoPdf, Aquien, sNameFilePdf))
        {
            //Enviar Email Cotizante
            if (email.SendMail(cFirma.DtDatos.Rows[0]["EmailBD"].ToString(),
                    Cotizante["Correo"].ToString(),
                cFirma.DtDatos.Rows[0]["Asunto"].ToString(),
                cFirma.DtDatos.Rows[0]["Body"].ToString(),
                string.Empty, null, cFirma.DtDatos.Rows[0]["Smtp"].ToString(),
                cFirma.DtDatos.Rows[0]["Pass"].ToString(), 587, true))
            {
                return string.Empty;
            }
            else
            {
                return email.Mensaje;
            }
        }
        else
        {
           return cFirma.Mensaje;
        }
    }

    private string EnviarEmailEmpleador(DataRow Cotizante, string Slot, string Aquien,
                string RutaArchivoPdf, string sNameFilePdf)
    {
        FirmaService cFirma = new FirmaService();
        csEmail email = new csEmail();

        if (cFirma.SolicitudFirma(Cotizante["RadicadoTmp"].ToString(),
                        Slot, RutaArchivoPdf, Aquien, sNameFilePdf))
        {
            //Enviar Email Cotizante
            if (email.SendMail(cFirma.DtDatos.Rows[0]["EmailBD"].ToString(),
                    Cotizante["CorreoEmpresa"].ToString(),                    
                cFirma.DtDatos.Rows[0]["Asunto"].ToString(),
                cFirma.DtDatos.Rows[0]["Body"].ToString(),
                string.Empty, null, cFirma.DtDatos.Rows[0]["Smtp"].ToString(),
                cFirma.DtDatos.Rows[0]["Pass"].ToString(), 587, true))
            {
                return string.Empty;
            }
            else
            {
                return email.Mensaje;
            }
        }
        else
        {
            return cFirma.Mensaje;
        }
    }
    
    protected void btnEnvioCorreo_Click(object sender, EventArgs e)
    {
        string sResul = string.Empty;
        string Aquien;
        MessageAlert1.Ocultar();

        if (Session["DatosCapturaAE"] != null)
        {
            DataRow Cotizante = ((DataTable)Session["DatosCapturaAE"]).AsEnumerable().FirstOrDefault(r => r["TipoBeneficiario"].ToString() == "0");
            csAFE cAFE = new csAFE();
            string RutaPdfPreradicado;

            if (Cotizante != null)
            {
                //if (Cotizante["TipoCotizante"].ToString() == "1")//Independiente
                //{
                if (Cotizante["Correo"].ToString() != string.Empty)
                {
                    Aquien = Cotizante["Nombre1"].ToString() + " " + Cotizante["Nombre2"].ToString() + " " +
                            Cotizante["Apellido1"].ToString() + " " + Cotizante["Apellido2"].ToString();

                    sResul = EnviarEmailCotizante(Cotizante, "1", Aquien,
                        Session["RutaRelativaBD"].ToString(),
                        Session["NombreFormularioAfiliacion"].ToString());
                    if (sResul != string.Empty)
                    {
                        MessageAlert1.MensajeAlert(sResul);
                    }
                    else
                    {
                        //Si es Pensionado o Dependiente
                        if (Cotizante["TipoCotizante"].ToString() == "2" ||
                            Cotizante["TipoCotizante"].ToString() == "3")   //Pensionado - Dependiente
                        {
                            if (Cotizante["CorreoEmpresa"].ToString() != string.Empty)
                            {
                                Aquien = Cotizante["RazonSocial"].ToString();

                                sResul = EnviarEmailEmpleador(Cotizante, "2", Aquien,
                                    Session["RutaRelativaBD"].ToString(),
                                    Session["NombreFormularioAfiliacion"].ToString());
                                if (sResul != string.Empty)
                                {
                                    MessageAlert1.MensajeAlert(sResul);
                                }

                                Response.Redirect("endfae.aspx");
                            }
                            else
                            {
                                MessageAlert1.MensajeAlert("No se pueden solicitar firmas al Empleador, porque el cotizante no tiene email registrado.");
                            }
                        }
                        /* LUEGO DEL ENVIO DEL CORREO SE DEBE VALIDAR
                         * 1. Actualizar el estado del formulario a Preradicado
                         * 2. Actualizar en base de datos los datos diligenciados
                         */
                        //Actualizar estado del Formulario a preradicado
                        RutaPdfPreradicado = Session["RutaRelativaBD"].ToString() + "/SinFirmar/" +
                            Session["NombreFormularioAfiliacion"].ToString();
                        cAFE.ActualizarSolicitudAFE(1, "0",
                            Convert.ToInt64(Cotizante["IdProduccion"].ToString()), RutaPdfPreradicado);


                        //cAFE.CrearGrupoFamiliarAFE((DataTable)Session["DatosCapturaAE"]);
                    
                        Response.Redirect("endfae.aspx");
                    }
                }
                else
                {
                    MessageAlert1.MensajeAlert("No se pueden solicitar firmas al Cotizante, porque el cotizante no tiene email registrado.");
                }

            }
        }
              
    }

    protected void btnNext6_Click(object sender, EventArgs e)
    {

        Session["DatosCapturaAE"] = ctrDeclaAutorizaciones1.ValidarDeclaracionesAutorizacion((DataTable)Session["DatosCapturaAE"]);

        //Este me lo posiciona en Generar la afiliacion
        int nPaso = 7;
        WizardView.ActiveViewIndex = nPaso;
        //int porcentaje = ctrContacto1.CalcularPorcentaje(nPaso, 4);
        //CalcularPorcentaje(2, 3);

        //ActualizarBadgeVisual(nPaso, porcentaje);
        AplicarEstilosWizard(nPaso);
    }

    protected void btnBack5_Click(object sender, EventArgs e)
    {
        WizardView.ActiveViewIndex = 3;       
        AplicarEstilosWizard(3);
    }

    protected void btnRegresarPdf_Click(object sender, EventArgs e)
    {
        WizardView.ActiveViewIndex = 6;        
        AplicarEstilosWizard(6);
    }

    //Borrar si no funciona
    // llamado desde el iframe vía postMessage -> fetch() en JS
    [WebMethod]
    public static string MarcarFirmanteComoFirmado(string slot)
    {
        // slot "1","2","3"
        GrabarFirmaEnServidor(slot);
        return "OK";
    }

    // ================== HELPERS SIMULANDO BD ==================
    private static void GrabarFirmaEnServidor(string slot)
    {
        // Aquí en real llamarías a tu capa de negocio:
        // FirmaNegocio.ConfirmarFirma(idFormulario, slot);

        // En demo: guardamos Session["Firma_xxx"]="FIRMADO"
        string tipo = SlotToTipo(slot);

        HttpContext.Current.Session["Firma_" + tipo] = "FIRMADO";
    }

    // util
    private static string SlotToTipo(string slot)
    {
        switch (slot)
        {
            case "1": return "cotizante";
            case "2": return "empleador";
            case "3": return "ente";
            default: return "desconocido";
        }
    }

    // llamado desde JS de OpcionesFirma.aspx para recargar banda general
    [WebMethod]
    public static string VerificarEstadoGeneral()
    {
        var s = HttpContext.Current.Session;
        string cot = (s["Firma_cotizante"] ?? "PENDIENTE").ToString();
        string emp = (s["Firma_empleador"] ?? "PENDIENTE").ToString();
        string ent = (s["Firma_ente"] ?? "PENDIENTE").ToString();

        if (cot == "FIRMADO" && emp == "FIRMADO" && ent == "FIRMADO")
            return "COMPLETADO";
        else if (cot == "FIRMADO" || emp == "FIRMADO" || ent == "FIRMADO")
            return "EN_PROCESO";
        else
            return "PENDIENTE";
    }

}