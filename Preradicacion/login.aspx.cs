/*
 * Archivo: login.aspx.cs
 * Propósito: Lógica del inicio de sesión (autenticación y control de acceso).
 * Nota de auditoría: Este archivo fue documentado con comentarios descriptivos (sin alterar la lógica).
 * Fecha de documentación: 2026-02-11
 */

#region AUDITORIA - Documentación
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;
using System.IO;
using System.Configuration;
using Newtonsoft.Json.Linq;

/// <summary>
/// Code-behind de la página login. Implementa lógica de UI y flujo del proceso.
/// </summary>
public partial class login : System.Web.UI.Page
{
    csUsuario cUsuario = new csUsuario();
    protected ListItem lst = new ListItem("Seleccionar", "-1");

    /// <summary>
    /// Manejador de ciclo de vida de la página WebForms.
    /// </summary>
    /// <param name="sender">Parámetro del método.</param>
    /// <param name="e">Parámetro del método.</param>
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
           

            //string Valor = "/Tipificacion/17052024/17900049/17900049_0.pdf";
            //String[] sArroba = Valor.ToString().Split(new Char[] { '/' });


            //System.IO.File.Copy(@"C:\\Proyectos\\Preradicacion\\AnexoComodin.pdf", "C:\\luisini.pdf");
            ///
            //if (cUsuario.Login("Z002", "Colombia123", "3"))
            //{
            //    Session["Usuario"] = cUsuario;
            //    if (cUsuario.IdRol == "1")//Asesor
            //    {
            //        Response.Redirect("pages/dashboard.aspx");
            //    }
            //    else if (cUsuario.IdRol == "2")//Mesa
            //    {
            //        Response.Redirect("pages/table.aspx");
            //    }
            //    else if (cUsuario.IdRol == "3" || cUsuario.IdRol == "4")//Digitador
            //    {
            //        Response.Redirect("pages/Captura/dashboard.aspx");
            //    }

            //}

            if (cUsuario.ConsultaRol())
            {
                drpRol.DataSource = cUsuario.DtDatos;
                drpRol.DataTextField = "Nombre";
                drpRol.DataValueField = "IdRol";
                drpRol.DataBind();
                drpRol.Items.Add(lst);
                drpRol.SelectedIndex = drpRol.Items.IndexOf(drpRol.Items.FindByValue("-1"));
            }
            Session["Usuario"] = null;
        }
    }

    /// <summary>
    /// Ejecuta la lógica de autenticación/validación de credenciales.
    /// </summary>
    /// <param name="sender">Parámetro del método.</param>
    /// <param name="e">Parámetro del método.</param>
    protected void btnLogin_Click(object sender, EventArgs e)
    {
        //if (IsReCaptchValid())
        //{
        string IdAsesorAFE = System.Configuration.ConfigurationManager.AppSettings["PilotoAFE"].ToString();

        alert.Visible = false;
        if (cUsuario.Login(txtNoDocumento.Text.Trim(), txtContraseña.Text.Trim(), drpRol.SelectedValue))
        {
            Session["Usuario"] = cUsuario;

            if (cUsuario.CambioClave == 1)
            {
                if (cUsuario.IdRol == "1")//Asesor
                {
                    //if (IdAsesorAFE.Contains(cUsuario.IdAsesor))
                    //var lista = IdAsesorAFE.Split(',').Select(x => x.Trim()).ToList();
                    //if (lista.Contains(cUsuario.IdAsesor))                   
                    //    Response.Redirect("pages/AFE/start.aspx");                   
                    //else
                    Response.Redirect("pages/dashboard.aspx");

                }
                else if (cUsuario.IdRol == "2")//Mesa
                {
                    Response.Redirect("pages/table.aspx");
                }
                else if (cUsuario.IdRol == "3")//Digitador
                {
                    Response.Redirect("pages/Captura/dashboard.aspx");
                }
                else if (cUsuario.IdRol == "4")//Validador
                {
                    Response.Redirect("pages/Captura/dashboard.aspx");
                }
                else if (cUsuario.IdRol == "5")//Gerente
                {
                    Response.Redirect("pages/Gte/Dashboard.aspx");
                }
                else if (cUsuario.IdRol == "7")//Coordinador
                {
                    Response.Redirect("pages/Coordi/dashboard.aspx");
                }
                else if (cUsuario.IdRol == "8")//Tipificador
                {
                    Response.Redirect("pages/Typing/Ask.aspx");
                }
                else if (cUsuario.IdRol == "62")//Administrador
                {
                    Response.Redirect("pages/Admin/user.aspx");
                }
            }
            else if (cUsuario.CambioClave == -1)
            {
                alert.Visible = true;
                lblMensaje.Text = "Señor usuario, por seguridad debe generar nueva contraseña.";
            }
            else
            {
                Response.Redirect("change.aspx");
            }
        }
        else
        {
            alert.Visible = true;
            lblMensaje.Text = cUsuario.Mensaje;
        }
        //}
        //else
        //{
        //    alert.Visible = true;
        //    lblMensaje.Text = "Validación captcha incorrecta.";
        //}
        
    }

    //Método para validar Captcha
    /// <summary>
    /// Realiza validaciones de negocio y/o de datos de entrada.
    /// </summary>
    /// <returns>Resultado de la operación.</returns>
    public bool IsReCaptchValid()
    {
        var result = false;
        var captchaResponse = Request.Form["g-recaptcha-response"];
        var secretKey = ConfigurationManager.AppSettings["SecretKey"];
        var apiUrl = "https://www.google.com/recaptcha/api/siteverify?secret={0}&response={1}";
        var requestUri = string.Format(apiUrl, secretKey, captchaResponse);
        var request = (HttpWebRequest)WebRequest.Create(requestUri);

        using (WebResponse response = request.GetResponse())
        {
            using (StreamReader stream = new StreamReader(response.GetResponseStream()))
            {
                JObject jResponse = JObject.Parse(stream.ReadToEnd());
                var isSuccess = jResponse.Value<bool>("success");
                result = (isSuccess) ? true : false;
            }
        }
        return result;
    }
}
#endregion // AUDITORIA - Documentación
