/*
 * Archivo: OcrProcesarPDF.aspx.cs
 * Propósito: Procesamiento OCR de PDF y extracción de datos.
 * Nota de auditoría: Este archivo fue documentado con comentarios descriptivos (sin alterar la lógica).
 * Fecha de documentación: 2026-02-11
 */

﻿using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// Code-behind de la página OcrProcesarPDF. Implementa lógica de UI y flujo del proceso.
/// </summary>
public partial class OcrProcesarPDF : System.Web.UI.Page
{
    /// <summary>
    /// Manejador de ciclo de vida de la página WebForms.
    /// </summary>
    /// <param name="sender">Parámetro del método.</param>
    /// <param name="e">Parámetro del método.</param>
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    /// <summary>
    /// Manejador de evento de clic de un control de la interfaz.
    /// </summary>
    /// <param name="sender">Parámetro del método.</param>
    /// <param name="e">Parámetro del método.</param>
    protected void btnUpload_Click(object sender, EventArgs e)
    {
        if (!FileUpload1.HasFile)
        {
            litResult.Text = "Por favor, selecciona un archivo PDF.";
            return;
        }


        string apiUrl = "http://localhost:5107/api/OcrProcessorPdf/pdf"; // Cambia el puerto según tu configuración
        string contentType = FileUpload1.PostedFile.ContentType;
        if (contentType == "application/pdf")
            apiUrl = "http://localhost:5108/api/OcrProcessorPdf/pdf";
        else if (contentType.StartsWith("image/"))
            apiUrl = "http://localhost:5108/api/OcrProcessorPdf/image";
        else
        {
            litResult.Text = "Formato no soportado.";
            return;
        }

        try
        {
            string boundary = "---------------------------" + DateTime.Now.Ticks.ToString("x");
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(apiUrl);
            request.Method = "POST";
            request.ContentType = "multipart/form-data; boundary=" + boundary;
            request.KeepAlive = true;

            using (Stream requestStream = request.GetRequestStream())
            {
                byte[] header = Encoding.UTF8.GetBytes(
                    "--" + boundary + "\r\n" +
                    "Content-Disposition: form-data; name=\"file\"; filename=\"" + FileUpload1.FileName + "\"\r\n" +
                    "Content-Type: " + contentType + "\r\n\r\n");

                requestStream.Write(header, 0, header.Length);

                byte[] fileData = FileUpload1.FileBytes;
                requestStream.Write(fileData, 0, fileData.Length);

                byte[] footer = Encoding.UTF8.GetBytes("\r\n--" + boundary + "--\r\n");
                requestStream.Write(footer, 0, footer.Length);
            }

            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (StreamReader reader = new StreamReader(response.GetResponseStream()))
            {
                string resultText = reader.ReadToEnd();
                litResult.Text = HttpUtility.HtmlEncode(resultText);
            }
        }
        catch (Exception ex)
        {
            litResult.Text = "Error al procesar: " + ex.Message;
        }

        /*
        try
        {
            string boundary = "---------------------------" + DateTime.Now.Ticks.ToString("x");
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(apiUrl);
            request.ContentType = "multipart/form-data; boundary=" + boundary;
            request.Method = "POST";

            using (Stream requestStream = request.GetRequestStream())
            {
                string header = "--" + boundary + "\r\n"
                        + string.Format("Content-Disposition: form-data; name=\"file\"; filename=\"{0}\"\r\n", FileUpload1.FileName)
                        + "Content-Type: application/pdf\r\n\r\n";

                byte[] headerBytes = Encoding.UTF8.GetBytes(header);
                requestStream.Write(headerBytes, 0, headerBytes.Length);

                byte[] fileData = FileUpload1.FileBytes;
                requestStream.Write(fileData, 0, fileData.Length);

                byte[] trailer = Encoding.UTF8.GetBytes("\r\n--" + boundary + "--\r\n");
                requestStream.Write(trailer, 0, trailer.Length);
            }

            using (WebResponse response = request.GetResponse())
            using (Stream responseStream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(responseStream))
            {
               
                string text  = reader.ReadToEnd();   
                litResult.Text = text;
            }
        }
        catch (Exception ex)
        {
            litResult.Text = "Error: " + ex.Message;
        }*/
    }



    /// <summary>
    /// Manejador de evento de clic de un control de la interfaz.
    /// </summary>
    /// <param name="sender">Parámetro del método.</param>
    /// <param name="e">Parámetro del método.</param>
    protected void Button1_Click(object sender, EventArgs e)
    {
        
        if (!FileUpload1.HasFile)
        {
            litResult.Text = "Por favor seleccione un archivo PDF.";
            return;
        }

        string url = "http://localhost:5000/ocr/pdf";
        string boundary = "---------------------------" + DateTime.Now.Ticks.ToString("x");

        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
        request.Method = "POST";
        request.ContentType = "multipart/form-data; boundary=" + boundary;

        using (Stream requestStream = request.GetRequestStream())
        {
            // Cabecera del archivo
            string header = "--" + boundary + "\r\n" +
                            "Content-Disposition: form-data; name=\"file\"; filename=\"" + FileUpload1.FileName + "\"\r\n" +
                            "Content-Type: application/pdf\r\n\r\n";
            byte[] headerBytes = Encoding.UTF8.GetBytes(header);
            requestStream.Write(headerBytes, 0, headerBytes.Length);

            // Contenido del archivo
            byte[] fileBytes = FileUpload1.FileBytes;
            requestStream.Write(fileBytes, 0, fileBytes.Length);

            // Cierre del formulario
            byte[] trailer = Encoding.UTF8.GetBytes("\r\n--" + boundary + "--\r\n");
            requestStream.Write(trailer, 0, trailer.Length);
        }

        try
        {
            using (WebResponse response = request.GetResponse())
            using (StreamReader reader = new StreamReader(response.GetResponseStream()))
            {
                string resultado = reader.ReadToEnd();
                litResult.Text = "<pre>" + resultado + "</pre>";
            }
        }
        catch (WebException ex)
        {
            litResult.Text = "Error: " + ex.Message;
        }
    }

    /// <summary>
    /// Orquesta el procesamiento OCR y el parseo del documento.
    /// </summary>
    /// <param name="archivo">Parámetro del método.</param>
    /// <param name="txtFind">Parámetro del método.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ValidaExtraccionOCRDocPDF(FileUpload archivo,string txtFind)
    {
        byte[] fileBytes;
        string contentType;
        string fileName;

        using (var ms = new MemoryStream())
        {
            archivo.PostedFile.InputStream.CopyTo(ms);
            fileBytes = ms.ToArray();
        }

        contentType = archivo.PostedFile.ContentType;
        fileName = Path.GetFileName(archivo.FileName);

        string apiUrl = ConfigurationManager.AppSettings["ApiOcrBaseUrl"];
        string apiUrlLogin = ConfigurationManager.AppSettings["ApiOcrBaseUrlLogin"];

        var session = new HttpSessionStateWrapper(Session);
        OcrApiClient ocrClient = new OcrApiClient(apiUrl, apiUrlLogin, session);

        // 1️.Llamada al primer endpoint
        if (ocrClient.ProcesarArchivoFreePago(fileBytes, fileName, contentType))
        {
            string resultado = ocrClient.ObtenerRespuesta();

            // 2️. Validar texto
            if (!ocrClient.ContainsPartialByChunks(resultado, txtFind, 7, true))
            {
                // 3️ Llamada al segundo endpoint con el mismo archivo
                string apiBase2 = ConfigurationManager.AppSettings["ApiOcrBaseUrlSpace"];
                ocrClient = new OcrApiClient(apiBase2, apiUrlLogin, session);

                if (ocrClient.ProcesarArchivoFreePago(fileBytes, fileName, contentType))
                {
                    string resultado2 = ocrClient.ObtenerRespuesta();
                    return ocrClient.ContainsPartialByChunks(resultado2, txtFind, 8, true);
                }
            }
            else
                return true;
        }
        return false;
    }

    /// <summary>
    /// Manejador de evento de clic de un control de la interfaz.
    /// </summary>
    /// <param name="sender">Parámetro del método.</param>
    /// <param name="e">Parámetro del método.</param>
    protected void btnOcrPago_Click(object sender, EventArgs e)
    {
        bool bEstado;
        bEstado = ValidaExtraccionOCRDocPDF(FileUpload1, "1032452416");
        //byte[] fileBytes;
        //string contentType;
        //string fileName;

        //using (var ms = new MemoryStream())
        //{
        //    FileUpload1.PostedFile.InputStream.CopyTo(ms);
        //    fileBytes = ms.ToArray();
        //}

        //contentType = FileUpload1.PostedFile.ContentType;
        //fileName = Path.GetFileName(FileUpload1.FileName);

        //string apiUrl = ConfigurationManager.AppSettings["ApiOcrBaseUrl"];        
        //string apiUrlLogin = ConfigurationManager.AppSettings["ApiOcrBaseUrlLogin"];

        //var session = new HttpSessionStateWrapper(Session);
        //OcrApiClient ocrClient = new OcrApiClient(apiUrl, apiUrlLogin, session);

        //// 1️.Llamada al primer endpoint
        //if (ocrClient.ProcesarArchivoFreePago(fileBytes, fileName, contentType))
        //{
        //    string resultado = ocrClient.ObtenerRespuesta();

        //    // 2️. Validar texto
        //    if (!ocrClient.ContainsPartialByChunks(resultado, "123", 7, true))
        //    {
        //        // 3️⃣ Llamada al segundo endpoint con el mismo archivo
        //        string apiBase2 = ConfigurationManager.AppSettings["ApiOcrBaseUrlSpace"];
        //        ocrClient = new OcrApiClient(apiBase2, apiUrlLogin, session);

        //        if (ocrClient.ProcesarArchivoFreePago(fileBytes, fileName, contentType))
        //        {
        //            string resultado2 = ocrClient.ObtenerRespuesta();
        //            // manejar respuesta final aquí
        //        }
        //    }
        //}
        #region pruebas
        /* OcrApiClient ocrClient = new OcrApiClient(apiUrl, apiUrlLogin, 
                 new HttpSessionStateWrapper(Session));
         if (ocrClient.ProcesarArchivoFreePago(FileUpload1.PostedFile))
         {
             if (!ocrClient.ContainsPartialByChunks(ocrClient.ObtenerRespuesta(), "123",
                                        minRun: 7, digitsOnly: true))
             {
                 //Paga
                 apiUrl = ConfigurationManager.AppSettings["ApiOcrBaseUrlSpace"];
                 ocrClient = new OcrApiClient(apiUrl, apiUrlLogin,
                     new HttpSessionStateWrapper(Session));
                 if (ocrClient.ProcesarArchivoFreePago(FileUpload1.PostedFile))
                 {

                 }
             }


         }*/
        #endregion
    }
}