using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class master_Default : System.Web.UI.Page
{
    csLogic cLogica = new csLogic();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Session["DetalleGC"] = null;
        }
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        MessageAlert1.Ocultar();
        if (cLogica.InformeDirectorComercial(drpTipoSolicitud.SelectedValue,txtRadicacionIni.Text, txtRadicacionFin.Text))
        {
            if (cLogica.DtDatos.Rows.Count > 0)
            {
                grDetalleAfiliaciones.DataSource = cLogica.DtDatos;
                grDetalleAfiliaciones.DataBind();
                lblCantidad.Text = cLogica.DtDatos.Rows.Count.ToString();
                Session["DetalleGC"] = cLogica.DtDatos;
            }
            else
            {
                grDetalleAfiliaciones.DataSource = null;
                grDetalleAfiliaciones.DataBind();
                lblCantidad.Text = "0";
                Session["DetalleGC"] = null;
            }
        }
        else
        {
            MessageAlert1.MensajeAlert(cLogica.Mensaje);
        }
    }

    protected void btnDescargar_Click(object sender, EventArgs e)
    {
        if (Session["DetalleGC"] != null)
        {
            if (((DataTable)Session["DetalleGC"]).Rows.Count > 0)
            {
                string sRuta = Server.MapPath("~//tmp//");
                string sfilename = "DetalleGC_" + System.Guid.NewGuid().ToString().Replace("-", "").Substring(1, 4) + ".csv";
                string sResultado = cLogica.CreateCSVFile(((DataTable)Session["DetalleGC"]), sfilename, sRuta, true);
                Response.Clear();
                Response.ContentType = "application/csv";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + sfilename);
                Response.WriteFile(sResultado);
                Response.Flush();
                Response.End();
            }
        }
        else
            MessageAlert1.MensajeAlert("No existen datos para descargar.");
    }

    protected void grDetalleAfiliaciones_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grDetalleAfiliaciones.DataSource = (DataTable)Session["DetalleGC"];
        grDetalleAfiliaciones.PageIndex = e.NewPageIndex;
        grDetalleAfiliaciones.DataBind();
    }
}