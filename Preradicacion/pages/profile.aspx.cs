/*
 * Archivo: profile.aspx.cs
 * === NOTA DE AUDITORÍA ===
 * Este archivo fue documentado (comentarios) para facilitar su lectura y revisión.
 * No se modificó la lógica funcional; únicamente se agregaron descripciones y anotaciones.
 * Fecha de documentación: 2026-02-11
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>

/// Página/Control WebForms: <b>master_Default</b>. Contiene la lógica de eventos y orquestación de procesos de la interfaz.

/// </summary>

public partial class master_Default : System.Web.UI.Page
{
    csUsuario cUsuario = new csUsuario();

    /// <summary>

    /// Evento de carga de la página (WebForms). Inicializa datos, valida sesión y configura controles.

    /// </summary>

    /// <param name="sender">Parámetro del evento/método.</param>

    /// <param name="e">Parámetro del evento/método.</param>

    protected void Page_Load(object sender, EventArgs e)
    {
        cUsuario = (csUsuario)Session["Usuario"];
        if (!IsPostBack)
        {
            if (cUsuario != null)
            {
                lblUser.Text = cUsuario.NombreCompleto;
                txtNombre.Text = cUsuario.NombreCompleto;
                txtEmail.Text = cUsuario.Email;
                txtCelular.Text = cUsuario.Celular;
                lblCargo.Text = cUsuario.Cargo;
            }                       
        }
    }
}