/*
 * Archivo: Dashboard.aspx.cs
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
using System.Data;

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
        if (!IsPostBack)
        {
            //ObtenerDatos();
            if (Session["Usuario"] != null)
            {
                cUsuario = (csUsuario)Session["Usuario"];
                lblUsuario.Text = cUsuario.NombreCompleto;

                if (cUsuario.Regimen == "1")
                {
                    lblRegimen.Text = "Subsidiado";
                    btnReingreso.Enabled = btnCrearEmpresa.Enabled = false;
                }
                    
                else if (cUsuario.Regimen == "2")
                {
                    lblRegimen.Text = "Contributivo";
                    //btnMovilidad.Enabled = false;
                    btnMovilidad.Enabled = btnReingreso.Enabled = btnAfiliacion.Enabled = btnInclusion.Enabled = false;
                }

                if (cUsuario.CodigoAsesor == "Z001")
                    btnReinscripcion.Visible = true;
                else
                    btnReinscripcion.Visible = false;
            }
                
        }
    }

    /// <summary>

    /// Manejador del evento Click. Ejecuta la acción solicitada por el usuario.

    /// </summary>

    /// <param name="sender">Parámetro del evento/método.</param>

    /// <param name="e">Parámetro del evento/método.</param>

    protected void btnAfiliacion_Click(object sender, EventArgs e)
    {
        Response.Redirect("AfilInclu.aspx?TipoSolicitud=2");
    }

    /// <summary>

    /// Manejador del evento Click. Ejecuta la acción solicitada por el usuario.

    /// </summary>

    /// <param name="sender">Parámetro del evento/método.</param>

    /// <param name="e">Parámetro del evento/método.</param>

    protected void btnInclusion_Click(object sender, EventArgs e)
    {
        Response.Redirect("AfilInclu.aspx?TipoSolicitud=3");
    }

    /// <summary>

    /// Manejador del evento Click. Ejecuta la acción solicitada por el usuario.

    /// </summary>

    /// <param name="sender">Parámetro del evento/método.</param>

    /// <param name="e">Parámetro del evento/método.</param>

    protected void btnReingreso_Click(object sender, EventArgs e)
    {
        Response.Redirect("reingreso.aspx?TipoSolicitud=5");
    }

    /// <summary>

    /// Manejador del evento Click. Ejecuta la acción solicitada por el usuario.

    /// </summary>

    /// <param name="sender">Parámetro del evento/método.</param>

    /// <param name="e">Parámetro del evento/método.</param>

    protected void btnCrearEmpresa_Click(object sender, EventArgs e)
    {
        Response.Redirect("createcompany.aspx?TipoSolicitud=6");
    }

    /// <summary>

    /// Manejador del evento Click. Ejecuta la acción solicitada por el usuario.

    /// </summary>

    /// <param name="sender">Parámetro del evento/método.</param>

    /// <param name="e">Parámetro del evento/método.</param>

    protected void btnSAT_Click(object sender, EventArgs e)
    {
        Response.Redirect("sat.aspx?TipoSolicitud=1");
    }

    /// <summary>

    /// Manejador del evento Click. Ejecuta la acción solicitada por el usuario.

    /// </summary>

    /// <param name="sender">Parámetro del evento/método.</param>

    /// <param name="e">Parámetro del evento/método.</param>

    protected void btnMovilidad_Click(object sender, EventArgs e)
    {
        Response.Redirect("mobility.aspx?TipoSolicitud=4");
    }

    /// <summary>

    /// Manejador del evento Click. Ejecuta la acción solicitada por el usuario.

    /// </summary>

    /// <param name="sender">Parámetro del evento/método.</param>

    /// <param name="e">Parámetro del evento/método.</param>

    protected void btnReinscripcion_Click(object sender, EventArgs e)
    {
        Response.Redirect("AfilInclu.aspx?TipoSolicitud=7");
    }

    //private void ObtenerDatos()
    //{
    //    DataTable dt = new DataTable();

    //    dt.Columns.Add(new DataColumn("Ano", typeof(string)));
    //    dt.Columns.Add(new DataColumn("Java", typeof(string)));
    //    dt.Columns.Add(new DataColumn("Python", typeof(string)));
    //    dt.Columns.Add(new DataColumn("C#", typeof(string)));
    //    dt.Columns.Add(new DataColumn("Javascript", typeof(string)));

    //    dt.Rows.Add(new Object[] { "new Date(2015, 5, 6)", 15, 2.8, 5.7, 3.6 });
    //    dt.Rows.Add(new Object[] { "new Date(2016, 1, 2)", 15, 2.8, 5.7, 3.6 });
    //    dt.Rows.Add(new Object[] { "new Date(2017, 4, 6)", 15, 2.8, 5.7, 3.6 });
    //}
}