/*
 * Archivo: AfilEmpresaGf.aspx.cs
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
    csLogic cLogica = new csLogic();
    protected ListItem lst = new ListItem("Seleccionar", "-1");

    /// <summary>

    /// Evento de carga de la página (WebForms). Inicializa datos, valida sesión y configura controles.

    /// </summary>

    /// <param name="sender">Parámetro del evento/método.</param>

    /// <param name="e">Parámetro del evento/método.</param>

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            if (cLogica.ConsultaTiposDocumentos())
            {
                drpTipoDocumentoFiltro.DataSource = cLogica.Ds.Tables[0];
                drpTipoDocumentoFiltro.DataTextField = "Codigo";
                drpTipoDocumentoFiltro.DataValueField = "IdTipo";
                drpTipoDocumentoFiltro.DataBind();
                drpTipoDocumentoFiltro.Items.Add(lst);
                drpTipoDocumentoFiltro.SelectedIndex = drpTipoDocumentoFiltro.Items.IndexOf(drpTipoDocumentoFiltro.Items.FindByValue("-1"));
            }
        }
    }

    /// <summary>

    /// Manejador del evento Click. Ejecuta la acción solicitada por el usuario.

    /// </summary>

    /// <param name="sender">Parámetro del evento/método.</param>

    /// <param name="e">Parámetro del evento/método.</param>

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        MessageAlert1.Ocultar();
        if (cLogica.AfilxempresaGF(drpTipoDocumentoFiltro.SelectedItem.Text, txtNoDocumento.Text.Trim()))
        {
            if (cLogica.DtDatos.Rows.Count>0)
            {
                grGF.DataSource = cLogica.DtDatos;
                grGF.DataBind();
            }
            else
            {
                MessageAlert1.MensajeAlert("No existen datos.");
            }
        }
    }
}