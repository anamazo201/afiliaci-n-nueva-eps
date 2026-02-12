/*
 * Archivo: imgfirma2.aspx.cs
 * Propósito: Captura/consulta alternativa de imagen de firma (endpoint/página).
 * Nota de auditoría: Este archivo fue documentado con comentarios descriptivos (sin alterar la lógica).
 * Fecha de documentación: 2026-02-11
 */

#region AUDITORIA - Documentación
﻿using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// Code-behind de la página imgfirma. Implementa lógica de UI y flujo del proceso.
/// </summary>
public partial class imgfirma : System.Web.UI.Page
{
    /// <summary>
    /// Manejador de ciclo de vida de la página WebForms.
    /// </summary>
    /// <param name="sender">Parámetro del método.</param>
    /// <param name="e">Parámetro del método.</param>
    protected void Page_Load(object sender, EventArgs e)
    {
        
    }

    [WebMethod]
    /// <summary>
    /// Gestiona la captura/consulta/almacenamiento de la firma.
    /// </summary>
    /// <param name="imageData">Parámetro del método.</param>
    /// <returns>Resultado de la operación.</returns>
    public static string GuardarFirma(string imageData)
    {
        try
        {
            string filePath = HttpContext.Current.Server.MapPath("~/Firmas/");
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);

            string base64 = imageData.Split(',')[1]; // Extrae el contenido Base64
            byte[] bytes = Convert.FromBase64String(base64);
            string fileName = "Firma_" + DateTime.Now.Ticks + ".png";
            string fullPath = Path.Combine(filePath, fileName);

            File.WriteAllBytes(fullPath, bytes);
            return fileName; // Devuelve solo el nombre del archivo
        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;
        }
    }
}
#endregion // AUDITORIA - Documentación
