/*
 * Archivo: Grafico.aspx.cs
 * === NOTA DE AUDITORÍA ===
 * Este archivo fue documentado (comentarios) para facilitar su lectura y revisión.
 * No se modificó la lógica funcional; únicamente se agregaron descripciones y anotaciones.
 * Fecha de documentación: 2026-02-11
 */

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>

/// Página/Control WebForms: <b>master_Default</b>. Contiene la lógica de eventos y orquestación de procesos de la interfaz.

/// </summary>

public partial class master_Default : System.Web.UI.Page
{
    /// <summary>
    /// Evento de carga de la página (WebForms). Inicializa datos, valida sesión y configura controles.
    /// </summary>
    /// <param name="sender">Parámetro del evento/método.</param>
    /// <param name="e">Parámetro del evento/método.</param>
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Session["Valor"] = "8852278";
        }
    }

    /// <summary>

    /// Método de soporte para la página. Contiene lógica de negocio y/o orquestación de servicios.

    /// </summary>

    protected string ObtenerDatos()
    {
        DataTable dt = new DataTable();

        dt.Columns.Add(new DataColumn("Zonal", typeof(string)));
        dt.Columns.Add(new DataColumn("Cantidad", typeof(int)));      

        dt.Rows.Add(new Object[] { "Zonal Santander", 188 });
        dt.Rows.Add(new Object[] { "Zonal Boyaca", 139 });
        dt.Rows.Add(new Object[] { "Zonal Cordoba", 129 });
        dt.Rows.Add(new Object[] { "Zonal Bogota", 121 });
        dt.Rows.Add(new Object[] { "Zonal Valle del Cauca", 120 });

        dt.Rows.Add(new Object[] { "Zonal Norte de Santander", 110 });
        dt.Rows.Add(new Object[] { "Zonal Atlantico", 104 });
        dt.Rows.Add(new Object[] { "Zonal Tolima", 102 });
        dt.Rows.Add(new Object[] { "Zonal Magdalena", 79 });
        dt.Rows.Add(new Object[] { "Zonal Antioquia", 77 });

        //dt.Rows.Add(new Object[] { "Zonal Cundinamarca", 72 });
        //dt.Rows.Add(new Object[] { "Zonal Bolivar", 67 });
        //dt.Rows.Add(new Object[] { "Zonal Huila", 61 });
        //dt.Rows.Add(new Object[] { "Zonal Cesar", 59 });
        //dt.Rows.Add(new Object[] { "Zonal Risaralda", 56 });

        //dt.Rows.Add(new Object[] { "Zonal Sucre", 56 });
        //dt.Rows.Add(new Object[] { "Zonal Meta", 55 });
        //dt.Rows.Add(new Object[] { "Zonal Arauca", 49 });
        //dt.Rows.Add(new Object[] { "Zonal Quindio", 44 });
        //dt.Rows.Add(new Object[] { "Zonal Cauca", 43 });

        string sDatos = string.Empty;
        sDatos = "[['Zonal', 'Cantidad'],";
        foreach (DataRow r in dt.Rows)
        {
            sDatos = sDatos + "[";
            sDatos = sDatos + "'" + r[0] + "'" + "," + r[1];
            sDatos = sDatos + "],";
        }
        sDatos = sDatos + "]";
        return sDatos;
    }
}