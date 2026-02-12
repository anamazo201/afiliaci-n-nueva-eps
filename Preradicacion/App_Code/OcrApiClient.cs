using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;


#region OcrApiClient
/// <summary>
/// Descripción breve de OcrApiClient
/// </summary>
public class OcrApiClient
{
    private readonly string apiBaseUrl;
    //private readonly string apiBaseUrlLogin;
    private HttpSessionStateBase _session; // o HttpContext.Current.Session si estás en code-behind
    private string _rtaApi;
    private string _apiBaseUrlLogin;
    
    public OcrApiClient(string apiBaseUrl,string apiBaseUrlLogin, 
            HttpSessionStateBase session)
    {
        this.apiBaseUrl = apiBaseUrl;
        _session = session;
        _apiBaseUrlLogin = apiBaseUrlLogin;

    }

    /// <summary>

    /// Existe documento ocr.

    /// </summary>

    /// <param name="sOcr">Parámetro sOcr.</param>

    /// <param name="NoDocumento">Parámetro NoDocumento.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool ExisteDocumentoOcr(string sOcr, string NoDocumento)
    {
        sOcr = sOcr.Replace(",", "").Replace(".", "");
        if (sOcr.Contains(NoDocumento))
        {

            return true;
        }
        return false;
    }

    /// <summary>

    /// Contains partial by chunks.

    /// </summary>

    /// <param name="haystack">Parámetro haystack.</param>

    /// <param name="needle">Parámetro needle.</param>

    /// <param name="minRun">Parámetro minRun.</param>

    /// <param name="digitsOnly">Parámetro digitsOnly.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool ContainsPartialByChunks(string haystack, string needle,
            int minRun, bool digitsOnly = false)
    {
        if (string.IsNullOrEmpty(haystack) || string.IsNullOrEmpty(needle) || minRun <= 0)
            return false;

        if (digitsOnly)
        {
            haystack = Regex.Replace(haystack, @"\D+", ""); // deja solo dígitos
            needle = Regex.Replace(needle, @"\D+", "");
        }

        if (minRun > needle.Length) minRun = needle.Length;

        for (int start = 0; start <= needle.Length - minRun; start++)
        {
            string chunk = needle.Substring(start, minRun);
            if (haystack.IndexOf(chunk, StringComparison.Ordinal) >= 0)
                return true;
        }
        return false;
    }

    
    /// <summary>

    
    /// Obtener respuesta.

    
    /// </summary>

    
    /// <returns>Resultado de la operación.</returns>

    
    public string ObtenerRespuesta()
    {
        return _rtaApi;
    }

    /// <summary>

    /// Procesar archivo.

    /// </summary>

    /// <param name="archivo">Parámetro archivo.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool ProcesarArchivo(HttpPostedFile archivo)
    {
      
        /*string contentType = archivo.ContentType;

        string apiUrl;
        if (contentType == "application/pdf")
            apiUrl = apiBaseUrl + "/pdf";
        //else if (contentType.StartsWith("image/"))
        //    apiUrl = apiBaseUrl + "/image";
        else
        {
            _rtaApi = "Formato no soportado, por favor verifique.";
            return false;
        }

        try
        {
            // ▸ 1.  Forzar TLS 1.2 (+ opcional TLS 1.1)  ──────────────────────────
            ServicePointManager.SecurityProtocol =
                (SecurityProtocolType)3072   // TLS 1.2
              | (SecurityProtocolType)768;   // TLS 1.1  (puedes omitirlo si no lo deseas)

            string boundary = "---------------------------" + DateTime.Now.Ticks.ToString("x");
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(apiUrl);
            request.Method = "POST";
            request.ContentType = "multipart/form-data; boundary=" + boundary;
            request.KeepAlive = true;

            using (Stream requestStream = request.GetRequestStream())
            {
                string headerTemplate = "--{0}\r\nContent-Disposition: form-data; name=\"file\"; filename=\"{1}\"\r\nContent-Type: {2}\r\n\r\n";
                string headerString = string.Format(headerTemplate, boundary, Path.GetFileName(archivo.FileName), contentType);
                byte[] header = Encoding.UTF8.GetBytes(headerString);
                requestStream.Write(header, 0, header.Length);

                byte[] fileData = new byte[archivo.ContentLength];
                archivo.InputStream.Read(fileData, 0, archivo.ContentLength);
                requestStream.Write(fileData, 0, fileData.Length);

                string footerString = "\r\n--" + boundary + "--\r\n";
                byte[] footer = Encoding.UTF8.GetBytes(footerString);
                requestStream.Write(footer, 0, footer.Length);
            }

            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (StreamReader reader = new StreamReader(response.GetResponseStream()))
            {
                _rtaApi = reader.ReadToEnd();
            }
            return true;
        }
        // Captura de excepción: idealmente registrar detalle técnico y retornar mensaje controlado.
        catch (Exception ex)
        {
            _rtaApi = "Error al consumir el servicio OCR: " + ex.Message;
            //throw new Exception("Error al consumir el servicio OCR: " + ex.Message);
        }
        */
        return true;
    }

    /// <summary>

    /// Procesar archivo free pago.

    /// </summary>

    /// <param name="fileBytes">Parámetro fileBytes.</param>

    /// <param name="fileName">Parámetro fileName.</param>

    /// <param name="contentType">Parámetro contentType.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool ProcesarArchivoFreePago(byte[] fileBytes, string fileName, string contentType)
    {
        //string contentType = archivo.ContentType;
        string apiUrl;

        if (contentType == "application/pdf")
            apiUrl = apiBaseUrl;// + "/pdf";
        else
        {
            _rtaApi = "Formato no soportado, por favor verifique.";
            return false;
        }

        try
        {
            //fileName = fileName.Replace("á", "a").Replace("é", "e").Replace("í", "i")
            //        .Replace("ó", "o").Replace("ú", "u")
            //        .Replace("ñ", "n").Replace("ü", "u");

            //ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            ServicePointManager.SecurityProtocol =
               (SecurityProtocolType)3072   // TLS 1.2
             | (SecurityProtocolType)768;   // TLS 1.1  (puedes omitirlo si no lo deseas)

            string token = ObtenerTokenJwt();
            if (string.IsNullOrEmpty(token))
            {
                //_rtaApi = "No se pudo obtener el token de autenticación.";
                return false;
            }

            string boundary = "---------------------------" + DateTime.Now.Ticks.ToString("x");
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(apiUrl);
            request.Method = "POST";
            request.ContentType = "multipart/form-data; boundary=" + boundary;
            request.KeepAlive = true;
            request.Headers["Authorization"] = "Bearer " + token; // sin "bearer" duplicado

            using (Stream requestStream = request.GetRequestStream())
            {
                string headerTemplate = "--{0}\r\nContent-Disposition: form-data; name=\"file\"; filename=\"{1}\"\r\nContent-Type: {2}\r\n\r\n";
                string headerString = string.Format(headerTemplate, boundary, fileName, contentType);
                byte[] header = Encoding.UTF8.GetBytes(headerString);
                requestStream.Write(header, 0, header.Length);

                requestStream.Write(fileBytes, 0, fileBytes.Length);

                //byte[] fileData = new byte[archivo.ContentLength];
                //archivo.InputStream.Read(fileData, 0, archivo.ContentLength);
                //requestStream.Write(fileData, 0, fileData.Length);

                string footerString = "\r\n--" + boundary + "--\r\n";
                byte[] footer = Encoding.UTF8.GetBytes(footerString);
                requestStream.Write(footer, 0, footer.Length);
            }

            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (StreamReader reader = new StreamReader(response.GetResponseStream()))
            {
                _rtaApi = reader.ReadToEnd();
            }

            return true;
        }
        // Captura de excepción: idealmente registrar detalle técnico y retornar mensaje controlado.
        catch (WebException ex)
        {
            string errorBody = string.Empty;
            if (ex.Response != null)
            {
                using (var sr = new StreamReader(ex.Response.GetResponseStream()))
                {
                    errorBody = sr.ReadToEnd();
                }
            }

            _rtaApi = "Error al consumir el servicio OCR: " + ex.Message + " " + errorBody;
        }
        // Captura de excepción: idealmente registrar detalle técnico y retornar mensaje controlado.
        catch (Exception ex)
        {
            _rtaApi = "Error general al consumir el servicio OCR: " + ex.Message;
        }

        return false;
    }
    /// <summary>
    /// Obtener token jwt.
    /// </summary>
    /// <returns>Resultado de la operación.</returns>
    private string ObtenerTokenJwt()
    {
        try
        {
            // Verificar si ya hay token válido en sesión
            if (_session != null)
            {
                object tokenObj = _session["JwtToken"];
                object expObj = _session["JwtExpira"];

                if (tokenObj != null && expObj != null)
                {
                    DateTime expira;
                    if (DateTime.TryParse(expObj.ToString(), out expira))
                    {
                        if (DateTime.Now < expira)
                        {
                            return tokenObj.ToString(); // usar token existente
                        }
                    }
                }
            }

            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; // TLS 1.2

            string loginUrl = _apiBaseUrlLogin; // apiBaseUrl.Replace("/api/Ocr", "/api/Auth/login");

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(loginUrl);
            request.Method = "POST";
            request.ContentType = "application/json";

            // Usa las mismas credenciales que tu appsettings.json del API
            string jsonBody = "{\"username\": \"ocr-user-cl\", \"password\": \"XTs8hfD7H\"}";

            using (var streamWriter = new StreamWriter(request.GetRequestStream()))
            {
                streamWriter.Write(jsonBody);
            }

            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (StreamReader reader = new StreamReader(response.GetResponseStream()))
            {
                string result = reader.ReadToEnd();

                // Parsear JSON: {"token":"xxxxx","expiresAt":"2025-10-27T..."}
                string token = null;
                string expiraTexto = null;

                int tStart = result.IndexOf("\"token\":\"") + 9;
                if (tStart > 8)
                {
                    int tEnd = result.IndexOf("\"", tStart);
                    token = result.Substring(tStart, tEnd - tStart);
                }

                int eStart = result.IndexOf("\"expiresAt\":\"") + 13;
                if (eStart > 12)
                {
                    int eEnd = result.IndexOf("\"", eStart);
                    expiraTexto = result.Substring(eStart, eEnd - eStart);
                }

                if (!string.IsNullOrEmpty(token))
                {
                    DateTime expira = DateTime.UtcNow.AddMinutes(59); // por si no se puede parsear el campo
                    DateTime tmp;
                    if (!string.IsNullOrEmpty(expiraTexto) && DateTime.TryParse(expiraTexto, out tmp))
                        expira = tmp;

                    if (_session != null)
                    {
                        _session["JwtToken"] = token;
                        _session["JwtExpira"] = expira;
                    }

                    return token;
                }
            }
        }
        // Captura de excepción: idealmente registrar detalle técnico y retornar mensaje controlado.
        catch (Exception ex)
        {
            _rtaApi = "Error al obtener token JWT: " + ex.Message;
            return null;
        }
        return null;
    }

}
#endregion
