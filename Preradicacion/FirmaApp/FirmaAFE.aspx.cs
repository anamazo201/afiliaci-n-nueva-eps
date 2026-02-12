/*
 * Archivo: FirmaAFE.aspx.cs
 * Proyecto: FirmaApp (WebForms) - Código comentado para auditoría
 * Propósito: Proceso de firma AFE: validaciones, carga de PDF, y generación/actualización de documento firmado.
 *
 * Notas de auditoría (resumen):
 * - Este archivo contiene lógica de servidor (code-behind) para una página WebForms.
 * - Se documentan validaciones de sesión, control de flujo (redirect), y acceso a recursos (archivos/config).
 * - No se modifica la lógica original; solo se agregan comentarios y documentación XML.
 *
 * Fecha de documentación: 2026-02-11
 */

﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Configuration;
using Image = iTextSharp.text.Image;
using System.Globalization;

/// <summary>
/// Proceso de firma AFE: validaciones, carga de PDF, y generación/actualización de documento firmado.
/// </summary>
public partial class FirmaAFE : System.Web.UI.Page
{
    
    #region Dependencias / Servicios
    // Servicios auxiliares usados por la página (BD, firmas, etc.).
    #endregion

FirmaService cFirmaService = new FirmaService();

    protected void Page_Load(object sender, EventArgs e)
    {
        
        // Punto de entrada de la página: aquí se valida sesión, parámetros y se inicializa la vista.
if (!IsPostBack)
        {
            if (Session["token"] == null)
            {
                // Mensaje a mostrar en Message.aspx (información para el usuario)
                Session["msg"] = "No se encuentran datos necesarios para realizar la firma.";
                // Redirección controlada ante validación/flujo de negocio
                Response.Redirect("Message.aspx?status=invalid");
            }
            else if (cFirmaService.ValidaDocumentosFirmados(Session["IdProduccionFirma"].ToString()))
            {
                // Mensaje a mostrar en Message.aspx (información para el usuario)
                Session["msg"] = "Todos las firmas asociadas al documento ya se realizaron.";
                // Redirección controlada ante validación/flujo de negocio
                Response.Redirect("Message.aspx?status=invalid");
            }

            /*// Mensaje a mostrar en Message.aspx (información para el usuario)
                Session["msg"] = null;
            if (Request.QueryString["token"] != null &&
                    Request.QueryString["slot"] != null)
            {
                if (!cFirmaService.ValidarToken(Request.QueryString["token"].ToString(),
                    Request.QueryString["slot"].ToString()))
                {
                    // Mensaje a mostrar en Message.aspx (información para el usuario)
                Session["msg"] = cFirmaService.Mensaje;
                    // Redirección controlada ante validación/flujo de negocio
                Response.Redirect("Message.aspx?status=invalid");
                }
            }*/

        }
        if (Session["token"] != null)
            hfToken.Value = Session["token"].ToString().ToLower();
        if (Session["slot"] != null)
            hfSlot.Value = Session["slot"].ToString();
        /*
        string token = hfToken.Value;
        string slotStr = hfSlot.Value;
        string dataUrl = hfSignatureData.Value;
        if (string.IsNullOrEmpty(token) ||
            string.IsNullOrEmpty(slotStr) ||
            string.IsNullOrEmpty(dataUrl)) return;

        int slot = Convert.ToInt32(slotStr); // 1 = afiliado, 2 = empleador

        // 1) Obtener y validar solicitud
        SolicitudFirma sol = (new FirmaService()).ObtenerSolicitudDeFirma(token);
        if (sol == null || sol.FechaExpiracion < DateTime.Now)
        {
            Response.Write("Enlace inválido o expirado.");
            return;
        }

        // 2) Guardar imagen PNG
        string base64 = dataUrl.Split(',')[1];
        byte[] imgBytes = Convert.FromBase64String(base64);
        string firmaDir = Server.MapPath("~/Firmas/"); //CAMBIAR A LA RUTA (C:\Proyectos\ProyectoAsesorNEPS\img\AFE) DONDE QUEDÓ LA AFILIACIÓN
        if (!Directory.Exists(firmaDir))
            Directory.CreateDirectory(firmaDir);
        string firmaPath = Path.Combine(firmaDir,
                           token + "_slot" + slot + ".png");
        File.WriteAllBytes(firmaPath, imgBytes);


        // 3) Aplicar firma al PDF (modo append) en memoria
        // --- Leer bytes del PDF de entrada ---
        string origPath = Server.MapPath(sol.PdfFileName);
        string signedDir = Server.MapPath("~/Firmados/"); //CAMBIAR A LA RUTA (C:\Proyectos\ProyectoAsesorNEPS\img)
        if (!Directory.Exists(signedDir))
            Directory.CreateDirectory(signedDir);

        string partialPath = Path.Combine(signedDir, sol.PdfFileName);

        // Si ya existe una firma parcial, la usamos como base
        byte[] pdfBytes = File.Exists(partialPath)
            ? File.ReadAllBytes(partialPath)
            : File.ReadAllBytes(origPath);

        // --- Firmar en un MemoryStream ---
        byte[] signedPdf;
        using (var inputMs = new MemoryStream(pdfBytes))
        using (var outputMs = new MemoryStream())
        {
            var reader = new PdfReader(inputMs);
            // 'true' en el constructor para modo append
            var stamper = new PdfStamper(reader, outputMs, '\0', true);

            PdfContentByte canvas = stamper.GetOverContent(1);
            var img = iTextSharp.text.Image.GetInstance(firmaPath);
            img.ScaleAbsolute(150, 50);
            //img.ScaleAbsolute(300, 100);

            // Coordenadas según slot
            if (slot == 1)
                img.SetAbsolutePosition(100, 190);
            else
                img.SetAbsolutePosition(350, 190);

            canvas.AddImage(img);


            if (slot == 1)
            {
                // 2) Página 2
                // recargamos la imagen para no romper la referencia de la matriz interna
                var img2 = iTextSharp.text.Image.GetInstance(firmaPath);
                img2.ScaleAbsolute(150, 50);
                // aquí ajusta estas coordenadas a donde quieras en la página 2
                if (slot == 1) img2.SetAbsolutePosition(100, 650);
                //else img2.SetAbsolutePosition(350, 150);
                PdfContentByte canvas2 = stamper.GetOverContent(2);
                canvas2.AddImage(img2);
            }   

            stamper.Close();
            reader.Close();

            signedPdf = outputMs.ToArray();
        }

        // --- Volcar a disco ---
        string outputPath = Path.Combine(signedDir, sol.PdfFileName);
        File.WriteAllBytes(outputPath, signedPdf);


        // 4) Marcar en BD
        if (slot == 1) sol.FirmadoAfiliado = true;
        else sol.FirmadoEmpleador = true;
        (new FirmaService()).ActualizarSolicitudEnBaseDeDatos(sol);       
        
        // 5) Si ambas firmas, mostrar PDF final
        if (sol.FirmadoAfiliado && sol.FirmadoEmpleador)
        {
            // Redirección controlada ante validación/flujo de negocio
                Response.Redirect("~/Firmados/" + sol.PdfFileName, false);
            Context.ApplicationInstance.CompleteRequest();
        }
        else
        {
            Response.Write("Firma recibida. Falta la otra firma.");
        }
        */
    }

    /*protected void btnUploadImage_Click(object sender, EventArgs e)
    {
        string RutaFile = ConfigurationManager.AppSettings["RutaFileAFE"].ToString();
        string token = hfToken.Value;
        string slotStr = hfSlot.Value;

        if (fuImage.HasFile)
        {

            int slot = Convert.ToInt32(slotStr);
            // Leemos los bytes de la imagen
            byte[] bytes = fuImage.FileBytes;
            // La convertimos a Base64 y preparamos el data URL
            string base64 = Convert.ToBase64String(bytes);

            byte[] imgBytes = Convert.FromBase64String(base64);
            //Ubicacion para guardar la imagen de la firma
            string firmaDir = RutaFile + "\\" + Session["RutaFileName"].ToString() + "\\SinFirmar\\";// Server.MapPath("~/Firmas/"); //CAMBIAR A LA RUTA (C:\Proyectos\ProyectoAsesorNEPS\img\AFE) DONDE QUEDÓ LA AFILIACIÓN
            if (!Directory.Exists(firmaDir))
                Directory.CreateDirectory(firmaDir);
            string firmaPath = Path.Combine(firmaDir,
                               token + "_slot" + slot + ".png");
            File.WriteAllBytes(firmaPath, imgBytes);


            // 3) Aplicar firma al PDF (modo append) en memoria
            // --- Leer bytes del PDF de entrada ---
            string origPath = RutaFile + "\\" + Session["RutaFileName"].ToString() + "\\SinFirmar\\" + Session["FileNamePdf"].ToString(); //Server.MapPath(sol.PdfFileName);
            string signedDir = RutaFile + "\\" + Session["RutaFileName"].ToString() + "\\Firmados\\"; // Server.MapPath("~/Firmados/"); //CAMBIAR A LA RUTA (C:\Proyectos\ProyectoAsesorNEPS\img)

            if (!Directory.Exists(signedDir))
                Directory.CreateDirectory(signedDir);

            string partialPath = Path.Combine(signedDir, Session["FileNamePdf"].ToString()); //sol.PdfFileName);

            // Si ya existe una firma parcial, la usamos como base
            byte[] pdfBytes = File.Exists(partialPath)
                ? File.ReadAllBytes(partialPath)
                : File.ReadAllBytes(origPath);

            // --- Firmar en un MemoryStream ---
            byte[] signedPdf;
            using (var inputMs = new MemoryStream(pdfBytes))
            using (var outputMs = new MemoryStream())
            {
                var reader = new PdfReader(inputMs);
                // 'true' en el constructor para modo append
                var stamper = new PdfStamper(reader, outputMs, '\0', true);

                PdfContentByte canvas = stamper.GetOverContent(1);

                var img = iTextSharp.text.Image.GetInstance(firmaPath);
                img.ScaleAbsolute(150, 50);

                // Coordenadas según slot
                if (slot == 1)
                    img.SetAbsolutePosition(70, 190);
                else
                    img.SetAbsolutePosition(350, 190);

                canvas.AddImage(img);

                if (cFirmaService.paValidaDocumentosFirmados(Session["RadicadoTmp"].ToString()))
                {
                    //BARCODE
                    BaseFont bf = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false);
                    canvas.BeginText();

                    canvas.SetFontAndSize(bf, 12); // tamaño 10
                    canvas.SetTextMatrix(230, 992); // ajusta X,Y: por encima de la firma
                    canvas.ShowText("No.Radicación: 8852278");
                    canvas.EndText();

                    // 3) Creamos y configuramos el código de barras
                    var barcode = new Barcode128
                    {
                        CodeType = Barcode.CODE128,       // Tipo de código
                        Code = "123456",                // El número
                        X = 0.7f,                         // Ancho de barra (en puntos); disminúyelo para barras más delgadas
                        BarHeight = 20f,                  // Altura de la barra
                        Font = null                       // null = no dibuja el texto debajo
                    };

                    // 4) Generamos un PdfTemplate (vector) con el barcode
                    PdfTemplate template = barcode.CreateTemplateWithBarcode(
                        canvas, BaseColor.BLACK, BaseColor.BLACK);

                    // 5) Escalamos el template si hace falta
                    //    Por ejemplo, queremos que tenga 120 pts de ancho
                    float desiredWidth = 110f;
                    float templateWidth = template.Width;
                    float scale = desiredWidth / templateWidth;

                    // 6) Lo colocamos en (X,Y) — coordenadas desde la esquina inferior izquierda
                    float posX = 40f;
                    float posY = reader.GetPageSize(1).Bottom + 990f;

                    canvas.AddTemplate(template, scale, 0, 0, scale, posX, posY);

                    ///FIN BARCODE
                }

                if (slot == 1)
                {
                    // 2) Página 2
                    // recargamos la imagen para no romper la referencia de la matriz interna
                    var img2 = iTextSharp.text.Image.GetInstance(firmaPath);
                    img2.ScaleAbsolute(150, 50);
                    // aquí ajusta estas coordenadas a donde quieras en la página 2
                    if (slot == 1) img2.SetAbsolutePosition(70, 645);
                    //else img2.SetAbsolutePosition(350, 150);
                    PdfContentByte canvas2 = stamper.GetOverContent(2);
                    canvas2.AddImage(img2);
                }

                stamper.Close();
                reader.Close();

                signedPdf = outputMs.ToArray();
            }

            // --- Volcar a disco ---
            string outputPath = Path.Combine(signedDir, Session["FileNamePdf"].ToString());
            File.WriteAllBytes(outputPath, signedPdf);
        }
    }*/

    protected void btnSave_Click(object sender, EventArgs e)
    {
        string RutaFile = ConfigurationManager.AppSettings["RutaFileAFE"].ToString();
        string token = hfToken.Value;
        string slotStr = hfSlot.Value;
        string dataUrl = hfSignatureData.Value;
        if (string.IsNullOrEmpty(token) ||
            string.IsNullOrEmpty(slotStr) ||
            string.IsNullOrEmpty(dataUrl)) return;

        
        int slot = Convert.ToInt32(slotStr); // 1 = afiliado, 2 = empleador
        //string dataUrl = hfSignatureData.Value;
        // aquí tu lógica para tomar la firma y estamparla en el PDF…

        // 2) Guardar imagen PNG
        string base64 = dataUrl.Split(',')[1];
        byte[] imgBytes = Convert.FromBase64String(base64);
        
        //Ubicacion para guardar la imagen de la firma
        string firmaDir = RutaFile + "\\" + Session["RutaFileName"].ToString() + "\\SinFirmar\\";// Server.MapPath("~/Firmas/"); //CAMBIAR A LA RUTA (C:\Proyectos\ProyectoAsesorNEPS\img\AFE) DONDE QUEDÓ LA AFILIACIÓN
        if (!Directory.Exists(firmaDir))
            Directory.CreateDirectory(firmaDir);
        string firmaPath = Path.Combine(firmaDir,
                           token + "_slot" + slot + ".png");
        File.WriteAllBytes(firmaPath, imgBytes);


        // 3) Aplicar firma al PDF (modo append) en memoria
        // --- Leer bytes del PDF de entrada ---
        string origPath = RutaFile + "\\" +  Session["RutaFileName"].ToString() + "\\SinFirmar\\" + Session["FileNamePdf"].ToString(); //Server.MapPath(sol.PdfFileName);
        string signedDir = RutaFile + "\\" + Session["RutaFileName"].ToString() + "\\Firmados\\"; // Server.MapPath("~/Firmados/"); //CAMBIAR A LA RUTA (C:\Proyectos\ProyectoAsesorNEPS\img)
        string sFileNameUrl = Session["RutaFileName"].ToString() + "\\Firmados\\" + Session["FileNamePdf"].ToString();

        if (!Directory.Exists(signedDir))
            Directory.CreateDirectory(signedDir);

        string partialPath = Path.Combine(signedDir, Session["FileNamePdf"].ToString()); //sol.PdfFileName);

        // Si ya existe una firma parcial, la usamos como base
        byte[] pdfBytes = File.Exists(partialPath)
            ? File.ReadAllBytes(partialPath)
            : File.ReadAllBytes(origPath);

        // --- Firmar en un MemoryStream ---
        byte[] signedPdf;
        using (var inputMs = new MemoryStream(pdfBytes))
        using (var outputMs = new MemoryStream())
        {
            var reader = new PdfReader(inputMs);
            // 'true' en el constructor para modo append
            var stamper = new PdfStamper(reader, outputMs, '\0', true);

            PdfContentByte canvas = stamper.GetOverContent(1);            

            var img = iTextSharp.text.Image.GetInstance(firmaPath);
            img.ScaleAbsolute(150, 50);

            // Coordenadas según slot
            if (slot == 1)
                img.SetAbsolutePosition(70, 190);
            else
                img.SetAbsolutePosition(350, 190);

            canvas.AddImage(img);

            //Estampar el cotizante en la hoja 2
            if (slot == 1)
            {
                // 2) Página 2
                // recargamos la imagen para no romper la referencia de la matriz interna
                var img2 = iTextSharp.text.Image.GetInstance(firmaPath);
                img2.ScaleAbsolute(150, 50);
                // aquí ajusta estas coordenadas a donde quieras en la página 2
                if (slot == 1) img2.SetAbsolutePosition(70, 645);
                //else img2.SetAbsolutePosition(350, 150);
                PdfContentByte canvas2 = stamper.GetOverContent(2);
                canvas2.AddImage(img2);
            }
            #region Borrar

            ////BARCODE
            //BaseFont bf = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false);
            //canvas.BeginText();

            //canvas.SetFontAndSize(bf, 12); // tamaño 10
            //canvas.SetTextMatrix(230, 992); // ajusta X,Y: por encima de la firma
            //canvas.ShowText("No.Radicación:12345");// + cFirmaService.DtDatos.Rows[0]["NoFormulario"].ToString());
            //canvas.SetTextMatrix(50, 1025); // ajusta X,Y: por encima de la firma
            //canvas.ShowText(cFirmaService.DtDatos.Rows[0]["NoFormulario"].ToString());
            //canvas.EndText();

            //// 3) Creamos y configuramos el código de barras
            //var barcode = new Barcode128
            //{
            //    CodeType = Barcode.CODE128,       // Tipo de código
            //    Code = cFirmaService.DtDatos.Rows[0]["NoFormulario"].ToString(),         // El número
            //    X = 0.7f,                         // Ancho de barra (en puntos); disminúyelo para barras más delgadas
            //    BarHeight = 20f,                  // Altura de la barra
            //    Font = null                       // null = no dibuja el texto debajo
            //};

            //// 4) Generamos un PdfTemplate (vector) con el barcode
            //PdfTemplate template = barcode.CreateTemplateWithBarcode(
            //    canvas, BaseColor.BLACK, BaseColor.BLACK);

            //// 5) Escalamos el template si hace falta
            ////    Por ejemplo, queremos que tenga 120 pts de ancho
            //float desiredWidth = 110f;
            //float templateWidth = template.Width;
            //float scale = desiredWidth / templateWidth;

            //// 6) Lo colocamos en (X,Y) — coordenadas desde la esquina inferior izquierda
            //float posX = 40f;
            //float posY = reader.GetPageSize(1).Bottom + 990f;

            //canvas.AddTemplate(template, scale, 0, 0, scale, posX, posY);
            #endregion

            //Actualizar Estado
            cFirmaService.ActualizarToken(Session["IdFirma"].ToString());

            if (cFirmaService.GenerarNoFormularioAFE(Session["token"].ToString(), 
                        //Session["RadicadoTmp"].ToString(), 
                        sFileNameUrl.Replace("\\", "/"), 
                        Session["IdProduccionFirma"].ToString()))
            {
                if (cFirmaService.DtDatos.Rows.Count>0)
                {
                    if (cFirmaService.DtDatos.Rows[0]["NoFormulario"].ToString() != "0")
                    {
                        DateTime fechahoy = DateTime.Now;
                        string fechaRadicacion = fechahoy.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

                        string[] partes = fechaRadicacion.Split('/');

                        //BARCODE
                        BaseFont bf = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false);
                        canvas.BeginText();

                        canvas.SetFontAndSize(bf, 12); // tamaño 10
                        canvas.SetTextMatrix(230, 992); // ajusta X,Y: por encima de la firma
                        canvas.ShowText("No.Radicación: " + Session["IdProduccionFirma"].ToString());
                        
                        //Pintar fecha de radicacion
                        if (partes.Length >1)
                        {
                            canvas.SetTextMatrix(512, 980); // ajusta X,Y: por encima de la firma
                            canvas.ShowText(partes[0].ToString());
                            canvas.SetTextMatrix(537, 980); // ajusta X,Y: por encima de la firma
                            canvas.ShowText(partes[1].ToString());
                            canvas.SetTextMatrix(562, 980); // ajusta X,Y: por encima de la firma
                            canvas.ShowText(partes[2].ToString());
                        }
                        

                        canvas.SetTextMatrix(55, 1025); // ajusta X,Y: por encima de la firma
                        canvas.ShowText(cFirmaService.DtDatos.Rows[0]["NoFormulario"].ToString());
                        canvas.EndText();

                        // 3) Creamos y configuramos el código de barras
                        var barcode = new Barcode128
                        {
                            CodeType = Barcode.CODE128,       // Tipo de código
                            Code = cFirmaService.DtDatos.Rows[0]["NoFormulario"].ToString(),         // El número
                            X = 0.7f,                         // Ancho de barra (en puntos); disminúyelo para barras más delgadas
                            BarHeight = 15f,                  // Altura de la barra
                            Font = null                       // null = no dibuja el texto debajo
                        };

                        // 4) Generamos un PdfTemplate (vector) con el barcode
                        PdfTemplate template = barcode.CreateTemplateWithBarcode(
                            canvas, BaseColor.BLACK, BaseColor.BLACK);

                        // 5) Escalamos el template si hace falta
                        //    Por ejemplo, queremos que tenga 120 pts de ancho
                        float desiredWidth = 110f;
                        float templateWidth = template.Width;
                        float scale = desiredWidth / templateWidth;

                        // 6) Lo colocamos en (X,Y) — coordenadas desde la esquina inferior izquierda
                        float posX = 40f;
                        float posY = reader.GetPageSize(1).Bottom + 990f;

                        canvas.AddTemplate(template, scale, 0, 0, scale, posX, posY);

                        ///FIN BARCODE
                    }
                }
            }

            stamper.Close();
            reader.Close();

            signedPdf = outputMs.ToArray();
        }

        // --- Volcar a disco ---
        string outputPath = Path.Combine(signedDir, Session["FileNamePdf"].ToString());
        File.WriteAllBytes(outputPath, signedPdf);

        string deviceInfo = hfDeviceInfo.Value;

        string tipo = SlotToTipo(slotStr);
        HttpContext.Current.Session["Firma_" + tipo] = "FIRMADO";

        // 3. Detectar si vengo desde modal interno o navegación directa
        bool fromModal = (Request.QueryString["fromModal"] == "1");

        if (fromModal)
        { 
            string script = @"
                (function(){
                    window.parent.postMessage({
                        tipo: 'FIRMA_COMPLETADA',
                        slot: '" + slot + @"'
                    }, '*');
                })();";

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "notifyParent",
                script,
                true
            );
           
        }
        else
        {
            
            // Redirección controlada ante validación/flujo de negocio
                Response.Redirect("firmaexito.aspx");
            Context.ApplicationInstance.CompleteRequest();
        }

       // // Redirección controlada ante validación/flujo de negocio
                Response.Redirect("firmaexito.aspx");
    }

    private string SlotToTipo(string slot)
    {
        switch (slot)
        {
            case "1": return "cotizante";
            case "2": return "empleador";
            case "3": return "ente";
        }
        return "desconocido";
    }

    protected void btnFirma2_Click(object sender, EventArgs e)
    {
        // 1. VALIDACIONES mínimas
        string token = hfToken.Value;
        string slot = hfSlot.Value; // "1","2","3"
        string firmaBase64 = hfSignatureData.Value;
        string deviceInfo = hfDeviceInfo.Value;

        //if (string.IsNullOrWhiteSpace(firmaBase64))
        //{
        //    // no firmó
        //    ClientScript.RegisterStartupScript(
        //        this.GetType(),
        //        "alerta",
        //        "alert('Por favor firme antes de enviar.');",
        //        true
        //    );
        //    return;
        //}

        // 2. GUARDAR EN BD
        // Aquí es donde realmente guardas:
        //   - la imagen base64 de la firma
        //   - el token
        //   - la IP, userAgent, fecha/hora
        //   - marcas en tu tabla que el firmante X ya firmó
        //
        // Simulación temporal: guardamos Session["Firma_xxx"]="FIRMADO"
        string tipo = SlotToTipo(slot);
        HttpContext.Current.Session["Firma_" + tipo] = "FIRMADO";

        // 3. Detectar si vengo desde modal interno o navegación directa
        bool fromModal = (Request.QueryString["fromModal"] == "1");

        if (fromModal)
        {
            // Camino Modal:
            // inyectamos JS que:
            //   - hace postMessage al padre
            //   - opcionalmente cierra esta ventana modal (el padre lo cerrará)
            string script = @"
                (function(){
                    window.parent.postMessage({
                        tipo: 'FIRMA_COMPLETADA',
                        slot: '" + slot + @"'
                    }, '*');
                })();";

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "notifyParent",
                script,
                true
            );
            //// Redirección controlada ante validación/flujo de negocio
                Response.Redirect("firmaexito.aspx");
        }
        else
        {
            // Camino correo / link directo:
            // redirigimos al panel padre con parámetros
            //// Redirección controlada ante validación/flujo de negocio
                Response.Redirect("OpcionesFirma.aspx?done=1&slot=" + slot, false);
            // Redirección controlada ante validación/flujo de negocio
                Response.Redirect("firmaexito.aspx");
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}